using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using static System.Globalization.CultureInfo;

namespace SmartPackager.Schema;

// Linked into both analyzers. There is no dependency on another generator's output
// in the current compilation, or on load order inside the compiler host.
internal enum Shape { Primitive, String, Bytes, Array, List, Nullable, Object, Custom, Export }
internal enum Lifetime { Unknown, Independent, Borrowed, Transferred }

internal sealed class Node(ITypeSymbol symbol, int id)
{
    internal ITypeSymbol Symbol = symbol;
    internal string Type => SchemaModel.Cs(Symbol);
    internal string Id => id.ToString(InvariantCulture);
    internal Shape Shape;
    internal int Size = -1;
    internal string Format = "";
    internal Lifetime Lifetime = Lifetime.Independent;
    internal string? Codec;
    internal Node? Item;
    internal int Rank;
    internal List<Member> Members = new();
    internal IEnumerable<Node> Children => Item != null ? new[] { Item } : Members.Select(m => m.Type);
    internal bool IsReference => Symbol.IsReferenceType;
    private int? minimum;
    internal int MinimumSize
    {
        get
        {
            if (Size >= 0) return Size;
            if (minimum is { } known) return known;
            minimum = 0;
            long bytes = Shape switch
            {
                Shape.String or Shape.Bytes => 4,
                Shape.Nullable or Shape.List or Shape.Array => 1,
                Shape.Object when IsReference => 1,
                Shape.Object => Members.Sum(m => (long)m.Type.MinimumSize),
                _ => 0 // An explicit variable-length representation can encode an empty value.
            };
            minimum = (int)Math.Min(int.MaxValue, bytes);
            return minimum.Value;
        }
    }
    // Only the built-in scalar representations and their value-type aggregates
    // can be addressed directly as a sequence of fixed-width fields. A custom
    // codec is opaque even if its declared length happens to match a scalar.
    private bool? block;
    internal bool IsBlock => block ??= Shape == Shape.Primitive ||
        Shape == Shape.Object && !IsReference && Size >= 0 && Children.All(n => n.IsBlock);

    private bool? identity;
    internal bool NeedsIdentity
    {
        get
        {
            if (identity is { } known) return known;
            identity = true; // break a recursive edge conservatively
            identity = Shape is Shape.Array or Shape.List or Shape.Export or Shape.Custom ||
                Shape == Shape.Object && IsReference || Children.Any(n => n.NeedsIdentity);
            return identity.Value;
        }
    }

    internal bool NeedsMeasureContext => Size < 0 && Shape is not (Shape.String or Shape.Bytes);
    internal bool EmitTree { get; private set; }
    internal bool EmitContext { get; private set; }

    // Public roots always support composition. An RPC-only graph needs just
    // the variants its messages can actually reach. Fixed fields are written
    // into the enclosing block, except after a nullable presence byte.
    internal void RequireOperations(bool tree)
    {
        if (Shape is Shape.String or Shape.Bytes) return;
        if (tree && NeedsIdentity)
        {
            if (EmitTree) return;
            EmitTree = true;
        }
        else
        {
            if (EmitContext) return;
            EmitContext = true;
        }
        foreach (var child in Children)
            if (Shape == Shape.Nullable || !child.IsBlock) child.RequireOperations(tree);
    }

    private string MethodId(bool tree) => tree && EmitTree ? "Tree" + Id : Id;
    internal string Measure(string value, bool tree = false, string prefix = "") => Shape switch
    {
        Shape.String => $"MeasureContext.StringSize({value})",
        Shape.Bytes => $"checked(4 + {value}.Span.Length)",
        _ when Size >= 0 => Size.ToString(InvariantCulture),
        _ => $"{prefix}Size{MethodId(tree)}(ref c, {value})"
    };

    internal string Write(string value, bool tree = false, string prefix = "") => Shape switch
    {
        Shape.String => $"w.String({value});",
        Shape.Bytes => $"w.Bytes({value}.Span);",
        _ => $"{prefix}Write{MethodId(tree)}(ref w, {value});"
    };

    internal string Read(bool tree = false, string prefix = "") => Shape switch
    {
        Shape.String => "r.String()",
        Shape.Bytes => $"new {Type}(r.Bytes())",
        _ => $"{prefix}Read{MethodId(tree)}(ref r)"
    };
}

internal sealed class Member(ISymbol symbol, Node type, bool hidden, int id)
{
    internal ISymbol Symbol = symbol;
    internal Node Type = type;
    internal bool Private = hidden;
    internal string Accessor => "Field" + id.ToString(InvariantCulture);
    internal string Access(string instance)
    {
        if (!Private)
            return (Symbol.ContainingType.IsValueType ? instance : "((" + SchemaModel.Cs(Symbol.ContainingType) + ")" + instance + ")") +
                ".@" + Symbol.Name;
        var owner = Symbol.ContainingType;
        var args = owner.Arity == 0 ? "" : "<" + string.Join(", ", owner.TypeArguments.Select(SchemaModel.Cs)) + ">";
        return Accessor + args + ".Get(" + (owner.IsValueType ? "ref " : "") + instance + ")";
    }
}

internal sealed class SchemaModel(Compilation compilation, Action<Diagnostic> report, ITypeSymbol? additionalView = null)
{
    private static readonly DiagnosticDescriptor Invalid = new("SP4001", "Unsupported wire schema",
        "{0}: {1}", "SmartPackager", DiagnosticSeverity.Error, true);
    private readonly Dictionary<ITypeSymbol, Node> graph = new(SymbolEqualityComparer.Default);
    private readonly List<AttributeData> codecs = compilation.Assembly.GetAttributes()
        .Where(a => a.AttributeClass?.ToDisplayString() == "SmartPackager.PackCodecAttribute").ToList();
    private int memberId;
    internal bool Failed { get; private set; }
    internal IEnumerable<Node> Nodes => graph.Values.OrderBy(n => int.Parse(n.Id, InvariantCulture));

    internal static string Cs(ITypeSymbol symbol) => symbol.WithNullableAnnotation(NullableAnnotation.None)
        .ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
    internal static string Literal(string value) => SymbolDisplay.FormatLiteral(value, true);
    internal static bool Has(ISymbol symbol, string name) =>
        symbol.GetAttributes().Any(a => a.AttributeClass?.ToDisplayString() == name);
    private static bool Same(ISymbol? a, ISymbol? b) => SymbolEqualityComparer.Default.Equals(a, b);

    internal void Error(Location? location, string path, string reason)
    {
        Failed = true;
        report(Diagnostic.Create(Invalid, location, path, reason));
    }

    internal static bool Public(ITypeSymbol type) => type switch
    {
        IArrayTypeSymbol array => Public(array.ElementType),
        INamedTypeSymbol t => t.DeclaredAccessibility == Accessibility.Public &&
            (t.ContainingType == null || Public(t.ContainingType)) && t.TypeArguments.All(Public),
        _ => false
    };

    // A recursive symbol repeats and is cached. An expanding generic such as
    // Tree<T>.Child of type Tree<List<T>> never repeats. Bound it before formatting
    // the symbol or walking its accessibility recursively in the compiler.
    private static bool Bounded(ITypeSymbol t, ref int remaining)
    {
        if (--remaining < 0) return false;
        if (t is IArrayTypeSymbol array) return Bounded(array.ElementType, ref remaining);
        if (t is INamedTypeSymbol named)
        {
            if (named.ContainingType != null && !Bounded(named.ContainingType, ref remaining)) return false;
            foreach (var argument in named.TypeArguments)
                if (!Bounded(argument, ref remaining)) return false;
        }
        return true;
    }

    private bool Operation(INamedTypeSymbol codec, string name, string context, ITypeSymbol? input, ITypeSymbol result)
    {
        var ctx = compilation.GetTypeByMetadataName("SmartPackager." + context);
        return codec.GetMembers(name).OfType<IMethodSymbol>().Any(m =>
            m.MethodKind == MethodKind.Ordinary && m.IsStatic && !m.IsGenericMethod && !m.IsAbstract &&
            !m.ReturnsByRef && !m.ReturnsByRefReadonly && Same(m.ReturnType, result) &&
            compilation.IsSymbolAccessibleWithin(m, compilation.Assembly) &&
            m.Parameters.Length == (input == null ? 1 : 2) &&
            m.Parameters[0].RefKind == RefKind.Ref && Same(m.Parameters[0].Type, ctx) &&
            (input == null || m.Parameters[1].RefKind == RefKind.None && Same(m.Parameters[1].Type, input)));
    }

    internal Node Add(ITypeSymbol type, Location? location, string path, int depth = 0)
    {
        int complexity = 512;
        if (depth > 96 || path.Length > 4096 || graph.Count > 8192 || !Bounded(type, ref complexity))
        {
            Error(location, path, "Expanding generic graph or schema too large");
            return new Node(type, -1);
        }
        if (graph.TryGetValue(type, out var existing)) return existing;
        var n = new Node(type, graph.Count);
        graph.Add(type, n); // before following a recursive edge
        Node Reject(string reason) { Error(location, path, reason); return n; }
        if (type is INamedTypeSymbol { IsUnboundGenericType: true } || type.Kind == SymbolKind.TypeParameter ||
            type.TypeKind is TypeKind.Pointer or TypeKind.FunctionPointer or TypeKind.Dynamic or TypeKind.Error ||
            type.IsAnonymousType || type.SpecialType == SpecialType.System_Void ||
            !compilation.IsSymbolAccessibleWithin(type, compilation.Assembly))
            return Reject($"Cannot generate a closed accessible codec for {n.Type}");

        var custom = codecs.Where(a => a.ConstructorArguments.Length == 5 && Same(a.ConstructorArguments[0].Value as ITypeSymbol, type)).ToArray();
        if (custom.Length > 1) return Reject($"Conflicting codecs for {n.Type}");
        if (custom.Length == 1)
        {
            var a = custom[0].ConstructorArguments;
            if (!(a[1].Value is INamedTypeSymbol codec) || codec.IsUnboundGenericType ||
                !compilation.IsSymbolAccessibleWithin(codec, compilation.Assembly))
                return Reject("The custom codec must be closed and accessible");
            n.Shape = Shape.Custom;
            n.Codec = Cs(codec);
            n.Size = (int)a[3].Value!;
            n.Lifetime = (Lifetime)(int)a[4].Value!;
            if (n.Size < -1 || (int)a[2].Value! < 1 || n.Lifetime < Lifetime.Unknown || n.Lifetime > Lifetime.Transferred)
                return Reject("Invalid custom version, lifetime or size");
            if (n.Lifetime == Lifetime.Borrowed && !type.IsRefLikeType)
                return Reject("Borrowed codecs require a stack-only type");
            if (!Operation(codec, "Write", "WireWriter", type, compilation.GetSpecialType(SpecialType.System_Void)) ||
                !Operation(codec, "Read", "WireReader", null, type) ||
                n.Size < 0 && !Operation(codec, "Measure", "MeasureContext", type, compilation.GetSpecialType(SpecialType.System_Int32)))
                return Reject("A custom codec needs accessible static Write(ref WireWriter, T), Read(ref WireReader) and, for variable sizes, Measure(ref MeasureContext, T)");
            n.Format = FormattableString.Invariant($"custom:{n.Type}:{n.Codec}:{a[2].Value}:{n.Size}");
            return n;
        }

        // A public root published by the type's own DLL is authoritative, including
        // accessors for fields that do not appear in the consumer's metadata view.
        if (type.ContainingAssembly is { } owner && !Same(owner, compilation.Assembly))
        {
            var export = owner.GetAttributes().FirstOrDefault(a => a.AttributeClass?.ToDisplayString() ==
                "SmartPackager.PackExportAttribute" && a.ConstructorArguments.Length == 6 && Same(a.ConstructorArguments[0].Value as ITypeSymbol, type));
            if (export != null)
            {
                var a = export.ConstructorArguments;
                if (a.Length != 6 || a[1].Value is not INamedTypeSymbol module ||
                    a[2].Value is not string name || !SyntaxFacts.IsValidIdentifier(name) ||
                    a[3].Value is not string format || !format.StartsWith(Header(n), StringComparison.Ordinal) ||
                    format.Length == Header(n).Length ||
                    !compilation.IsSymbolAccessibleWithin(module, compilation.Assembly) ||
                    a[4].Value is not int size || size < -1 || a[5].Value is not int lifetime ||
                    lifetime < 0 || lifetime > (int)Lifetime.Transferred)
                    return Reject("Invalid published PackExport");
                n.Shape = Shape.Export;
                n.Codec = Cs((ITypeSymbol)a[1].Value!) + "." + (string)a[2].Value!;
                n.Format = format;
                n.Size = (int)a[4].Value!;
                n.Lifetime = (Lifetime)(int)a[5].Value!;
                return n;
            }
        }

        var wire = (type as INamedTypeSymbol)?.EnumUnderlyingType ?? type;
        n.Size = wire.SpecialType switch
        {
            SpecialType.System_Boolean or SpecialType.System_Byte or SpecialType.System_SByte => 1,
            SpecialType.System_Char or SpecialType.System_Int16 or SpecialType.System_UInt16 => 2,
            SpecialType.System_Int32 or SpecialType.System_UInt32 or SpecialType.System_Single => 4,
            SpecialType.System_Int64 or SpecialType.System_UInt64 or SpecialType.System_Double
                or SpecialType.System_DateTime => 8,
            _ => n.Type switch { "global::System.TimeSpan" => 8, "global::System.Guid" => 16, _ => -1 }
        };
        if (n.Size >= 0)
        {
            n.Shape = Shape.Primitive;
            n.Format = n.Type + ":" + Cs(wire) + ":" + n.Size.ToString(InvariantCulture);
            return n;
        }
        if (type.SpecialType == SpecialType.System_String)
        {
            n.Shape = Shape.String;
            n.Format = "utf8:i32:-1";
            return n;
        }
        if (n.Type == "global::SmartPackager.BorrowedBytes" || Same(type, additionalView))
        {
            n.Shape = Shape.Bytes;
            n.Format = "bytes:i32";
            n.Lifetime = Lifetime.Borrowed;
            return n;
        }
        if (type is IArrayTypeSymbol array)
        {
            n.Shape = Shape.Array;
            n.Rank = array.Rank;
            n.Item = Add(array.ElementType, location, path + "[]", depth + 1);
            n.Format = "array:" + n.Rank.ToString(InvariantCulture);
            return n;
        }
        if (!(type is INamedTypeSymbol named)) return Reject("Unsupported type");
        if (named.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T ||
            named.OriginalDefinition.ToDisplayString() == "System.Collections.Generic.List<T>")
        {
            n.Shape = named.IsValueType ? Shape.Nullable : Shape.List;
            n.Format = named.IsValueType ? "nullable:u8" : "list";
            n.Item = Add(named.TypeArguments[0], location, path + "[]", depth + 1);
            return n;
        }
        if (named.TypeKind is not (TypeKind.Class or TypeKind.Struct) || named.IsAbstract ||
            named.SpecialType != SpecialType.None || named.ContainingNamespace.ToDisplayString().StartsWith("System.", StringComparison.Ordinal))
            return Reject($"Unsupported {n.Type}. Supply a PackCodec");
        if (named.IsReferenceType && !named.InstanceConstructors.Any(c => c.Parameters.Length == 0 &&
            compilation.IsSymbolAccessibleWithin(c, compilation.Assembly)))
            return Reject($"{n.Type} needs an accessible parameterless constructor or a PackCodec");

        n.Shape = Shape.Object;
        n.Format = (named.IsReferenceType ? "class:" : "struct:") + n.Type;
        var chain = new Stack<INamedTypeSymbol>();
        for (var t = named; t != null && t.SpecialType == SpecialType.None; t = t.BaseType) chain.Push(t);
        bool includePrivate = Has(named, "SmartPackager.Automatic.SearchPrivateFieldsAttribute");
        var overrides = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
        foreach (var t in chain)
        {
            bool all = includePrivate || Has(t, "SmartPackager.Automatic.SearchPrivateFieldsAttribute");
            if (all && !Same(t.ContainingAssembly, compilation.Assembly))
                return Reject($"Declare a public PackRoot in {t.ContainingAssembly.Name} to export private fields, or supply a PackCodec");
            foreach (var m in t.GetMembers().OrderBy(m => m.Name, StringComparer.Ordinal))
            {
                if ((m is IFieldSymbol { IsRequired: true } || m is IPropertySymbol { IsRequired: true }) &&
                    !named.InstanceConstructors.Any(c => c.Parameters.Length == 0 &&
                        Has(c, "System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute")))
                    return Reject($"Required member {m.Name} needs a constructor marked SetsRequiredMembers or a PackCodec");
                if (m.IsStatic || m.IsImplicitlyDeclared || Has(m, "SmartPackager.Automatic.NotPackAttribute") ||
                    Has(m, "System.NonSerializedAttribute")) continue;
                var loc = m.Locations.FirstOrDefault(l => l.IsInSource) ?? location;
                var memberPath = path + "." + m.Name;
                bool hidden = false;
                ITypeSymbol fieldType;
                if (m is IFieldSymbol f && (all || f.DeclaredAccessibility == Accessibility.Public))
                {
                    if (f.IsReadOnly || f.IsFixedSizeBuffer || f.RefKind != RefKind.None)
                    { Error(loc, memberPath, "Selected field must be writable and not a ref or fixed buffer"); continue; }
                    fieldType = f.Type;
                    hidden = !compilation.IsSymbolAccessibleWithin(f, compilation.Assembly);
                    if (hidden && (t.ContainingType?.IsGenericType == true ||
                        t.TypeParameters.Any(p => p.ConstraintTypes.Length > 0)))
                    { Error(loc, memberPath, "Provide a codec for this constrained or nested generic accessor"); continue; }
                }
                else if (m is IPropertySymbol p && p.GetMethod?.DeclaredAccessibility == Accessibility.Public &&
                    p.SetMethod != null)
                {
                    if (p.OverriddenProperty != null && overrides.Contains(p.OverriddenProperty))
                    { overrides.Add(p); continue; }
                    overrides.Add(p);
                    if (p.IsIndexer || p.SetMethod.IsInitOnly || !compilation.IsSymbolAccessibleWithin(p.SetMethod, compilation.Assembly))
                    { Error(loc, memberPath, "Selected property requires an accessible setter, NotPack or PackCodec"); continue; }
                    fieldType = p.Type;
                }
                else continue;
                n.Members.Add(new Member(m, Add(fieldType, loc, memberPath, depth + 1), hidden, memberId++));
            }
        }
        if (n.Members.Count == 0) return Reject($"No selected members in {n.Type}");
        long length = n.Members.Where(m => m.Type.Size >= 0).Sum(m => (long)m.Type.Size);
        if (length > int.MaxValue) return Reject("Fixed size exceeds Int32.MaxValue");
        if (named.IsValueType && n.Members.All(m => m.Type.Size >= 0)) n.Size = (int)length;
        return n;
    }

    private int? treeLimit;
    private int TreeLimit()
    {
        if (treeLimit is { } limit) return limit;
        var context = compilation.GetTypeByMetadataName("SmartPackager.MeasureContext");
        int Bound(string name) => context?.GetMembers(name).OfType<IFieldSymbol>()
            .FirstOrDefault()?.ConstantValue is int value ? value : 0;
        int max = Math.Min(Bound("MaxDepth"), Bound("MaxReferences"));
        treeLimit = max;
        return max;
    }

    // The entire message is the unit of analysis (all RPC arguments together).
    // Only exact declared runtime types are accepted by the wire operations.
    // If each identity-bearing type occurs at most once, no object can be a
    // back reference. Any opaque operation, recursion or collection of such
    // elements requires the shared identity map. Never use this result to
    // serialize into a caller-supplied context with an unknown prefix.
    internal bool PlanTree(IEnumerable<Node> roots)
    {
        var seen = new HashSet<Node>();
        bool Visit(Node n)
        {
            if (!n.NeedsIdentity) return true;
            if (n.Shape is Shape.Custom or Shape.Export || !seen.Add(n) ||
                seen.Count > TreeLimit()) return false;
            // Roslyn symbols can differ only in tuple names or dynamic vs
            // object inside generic arguments. Such references still denote
            // the same CLR type and can alias in the message.
            if (n.IsReference && n.Symbol is (IArrayTypeSymbol or INamedTypeSymbol { IsGenericType: true }) &&
                seen.Any(other => other != n && other.Shape == n.Shape &&
                    compilation.ClassifyCommonConversion(n.Symbol, other.Symbol).IsIdentity)) return false;
            if (n.Shape is Shape.List or Shape.Array) return !n.Item!.NeedsIdentity;
            return n.Children.All(Visit);
        }
        var variable = roots.Where(n => !n.IsBlock).ToArray();
        bool tree = variable.All(Visit) && seen.Count != 0;
        foreach (var n in variable) n.RequireOperations(tree);
        return tree;
    }

    internal void Complete()
    {
        // Re-evaluate across cycles until the most conservative lifetime propagates.
        bool changed;
        do
        {
            changed = false;
            foreach (var n in graph.Values)
            foreach (var child in n.Children)
            {
                if (child.Lifetime == Lifetime.Independent || child.Lifetime == n.Lifetime) continue;
                var lifetime = n.Lifetime == Lifetime.Independent ? child.Lifetime : Lifetime.Unknown;
                if (lifetime != n.Lifetime) { n.Lifetime = lifetime; changed = true; }
            }
        } while (changed);
    }

    private static string Header(Node n) => "SP4/LE/UTF8/ref012 " + n.Type + "\n";

    internal static string Describe(Node root)
    {
        if (root.Shape == Shape.Export) return root.Format;

        // A flat table avoids dependence on which other fields appeared before an
        // imported subgraph. Every edge names its target, including recursive edges.
        var visited = new HashSet<Node>();
        var records = new SortedSet<string>(StringComparer.Ordinal);
        void Visit(Node n)
        {
            if (!visited.Add(n)) return;
            if (n.Shape == Shape.Export)
            {
                foreach (string record in n.Format.Substring(Header(n).Length).Split('\n'))
                    records.Add(record);
                return;
            }
            string recordText = n.Type + "=" + n.Format;
            if (n.Item != null) recordText += "(" + n.Item.Type + ")";
            if (n.Members.Count > 0)
                recordText += "{" + string.Join("|", n.Members.Select(m => Cs(m.Symbol.ContainingType) + "." +
                    m.Symbol.Name + "=" + m.Type.Type)) + "}";
            records.Add(recordText);
            foreach (var child in n.Children) Visit(child);
        }
        Visit(root);
        return Header(root) + string.Join("\n", records);
    }
}
