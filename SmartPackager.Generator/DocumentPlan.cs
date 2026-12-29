using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SmartPackager.Schema;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using static System.Globalization.CultureInfo;
using static SmartPackager.Schema.SchemaModel;

namespace SmartPackager.Generator;

public sealed partial class PackGenerator
{
    private static Dictionary<string, DocumentPlan> Documents(Compilation compilation, SchemaModel model,
        SortedDictionary<string, Node> roots, SortedDictionary<string, Node[]> groups)
    {
        var documents = new Dictionary<string, DocumentPlan>(StringComparer.Ordinal);
        foreach (var a in compilation.Assembly.GetAttributes())
        {
            if (!a.NamedArguments.Any(p => p.Key == "Compatible" && p.Value.Value is true)) continue;
            bool group = a.AttributeClass?.ToDisplayString() == "SmartPackager.PackGroupAttribute";
            if (!group && a.AttributeClass?.ToDisplayString() != "SmartPackager.PackRootAttribute") continue;
            var location = a.ApplicationSyntaxReference?.GetSyntax().GetLocation();
            var name = (string)a.ConstructorArguments[group ? 0 : 1].Value!;
            Node root;
            if (group)
            {
                if (groups[name].Any(n => n.Symbol.IsRefLikeType))
                {
                    model.Error(location, name, "Compatible groups require independent values");
                    continue;
                }
                root = model.Add(compilation.CreateTupleTypeSymbol(groups[name].Select(n => n.Symbol).ToImmutableArray()), location, name);
            }
            else root = roots[name];
            if (model.Failed) break;
            documents.Add(name, new DocumentPlan(compilation, model, name, root, group, location));
        }
        return documents;
    }
}

internal sealed partial class DocumentPlan
{
    private readonly Compilation compilation;
    private readonly SchemaModel model;
    private readonly string name;
    private readonly Node root;
    private readonly bool group;
    private readonly Location? location;
    private readonly Dictionary<Node, int> indices = new();
    private readonly List<Node> nodes = new();
    private readonly Dictionary<Member, List<(Node From, string Codec)>> conversions = new();
    private readonly Dictionary<Member, string> defaults = new();
    private readonly StringBuilder code = new();
    private const string Prefix = "SmartPackager.Compatible.";

    internal DocumentPlan(Compilation compilation, SchemaModel model, string name, Node root, bool group, Location? location)
    {
        this.compilation = compilation;
        this.model = model;
        this.name = name;
        this.root = root;
        this.group = group;
        this.location = location;
        Collect(root);
        if (nodes.Count > 8192 || nodes.Sum(n => (long)n.Children.Count()) > 65536)
            Error(root.Symbol, "Document schema too large");
    }

    private void Error(ISymbol s, string message) =>
        model.Error(s.Locations.FirstOrDefault(l => l.IsInSource) ?? location, name + "." + s.Name, message);

    private static IEnumerable<AttributeData> Attributes(ISymbol s, string attribute) =>
        s.GetAttributes().Where(a => a.AttributeClass?.ToDisplayString() == Prefix + attribute + "Attribute");
    private static bool Critical(ISymbol symbol) => Has(symbol, Prefix + "CriticalForCompatibilityAttribute");
    private static string CriticalMessage(ISymbol symbol)
    {
        foreach (var attribute in Attributes(symbol, "CriticalForCompatibility"))
            foreach (var pair in attribute.NamedArguments)
                if (pair.Key == "Message" && pair.Value.Value is string text && !string.IsNullOrWhiteSpace(text))
                    return " { CriticalMessage = " + Literal(text) + " }";
        return "";
    }

    private static string[] Aliases(ISymbol s, string attribute) => Attributes(s, attribute)
        .Select(a => a.ConstructorArguments.FirstOrDefault().Value as string ?? "").ToArray();
    private static int FieldId(Member m) => Attributes(m.Symbol, "PackField").FirstOrDefault() is { } a
        ? a.ConstructorArguments.FirstOrDefault().Value as int? ?? -1 : 0;
    // Collection compression belongs to Fast. Documents retain the ordinary element
    // schema so references shared with an unannotated field keep one type index.
    private static Node Storage(Node n) => n.Uncompressed != null && n.Packing != "PackRange" ? n.Uncompressed : n;
    private static bool Atom(Node n) => n.Shape is Shape.Compact or Shape.String or Shape.Primitive or Shape.Text or Shape.Adapter or Shape.Body or Shape.Custom or Shape.Export;
    private static bool Reference(Node n) => n.IsReference && n.Shape is not (Shape.String or Shape.Text or Shape.Union);
    private static bool Numeric(Node n) => n.Shape == Shape.Primitive && n.Symbol.TypeKind != TypeKind.Enum &&
        n.Type is "sbyte" or "byte" or "short" or "ushort" or "int" or "uint" or "long" or "ulong" or "float" or "double";
    private static string AtomName(Node n) => Numeric(n) ? n.Type : n.CodecArguments != null ? Describe(n) : n.Format;
    private string Kind(Node n) => n.Shape switch
    {
        Shape.Object => n.IsReference ? "Class" : "Struct",
        Shape.Container => n.Container!,
        _ when Atom(n) => Reference(n) ? "ReferenceAtom" : "Atom",
        _ => n.Shape.ToString()
    };

    private (string, int) Identity(Node n)
    {
        if (Atom(n)) return (AtomName(n), 1);
        if (n.Tuple) return (group && n == root ? "group:" + name : "ValueTuple", 1);
        if (n.Shape is not (Shape.Object or Shape.Union)) return (Kind(n), 1);
        var a = Attributes(n.Symbol, "PackContract").FirstOrDefault();
        if (a == null) return (n.Type.Replace("global::", ""), 1);
        if (a.ConstructorArguments.Length == 2 && a.ConstructorArguments[0].Value is string id &&
            !string.IsNullOrWhiteSpace(id) && a.ConstructorArguments[1].Value is int version && version > 0) return (id, version);
        Error(n.Symbol, "PackContract requires a stable name and positive version");
        return ("invalid", 1);
    }

    private void Collect(Node n)
    {
        if (indices.ContainsKey(n)) return;
        indices.Add(n, nodes.Count);
        nodes.Add(n);
        if (n.Symbol.IsRefLikeType || n.Lifetime != Lifetime.Independent)
        {
            Error(n.Symbol, "Compatible documents require independent values");
            return;
        }
        if (Atom(n)) { n.RequireOperations(false); return; }
        var typeNames = new HashSet<string>(StringComparer.Ordinal) { Identity(n).Item1 };
        foreach (string alias in Aliases(n.Symbol, "TypeAlias"))
            if (string.IsNullOrWhiteSpace(alias) || !typeNames.Add(alias)) Error(n.Symbol, "Duplicate or empty TypeAlias");
        var ids = new HashSet<int>();
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var m in n.Members)
        {
            int id = FieldId(m);
            if (Attributes(m.Symbol, "PackField").Any() && (id <= 0 || !ids.Add(id)))
                Error(m.Symbol, "PackField numbers must be positive and unique");
            foreach (string memberName in new[] { m.Symbol.Name }.Concat(Aliases(m.Symbol, "FormerlyNamed")))
                if (string.IsNullOrWhiteSpace(memberName) || !names.Add(memberName))
                    Error(m.Symbol, "Document member names and aliases must be nonempty and unique");
            var fallback = Attributes(m.Symbol, "DefaultWhenMissing").FirstOrDefault();
            if (fallback != null)
            {
                var value = fallback.ConstructorArguments.FirstOrDefault();
                if (value.IsNull ? m.Type.IsReference || m.Type.Shape == Shape.Nullable :
                    value.Type != null && compilation.ClassifyCommonConversion(value.Type, m.Type.Symbol).IsImplicit &&
                    value.Kind is TypedConstantKind.Primitive or TypedConstantKind.Enum)
                    defaults[m] = value.Kind == TypedConstantKind.Enum
                        ? $"({Cs(value.Type!)}){SymbolDisplay.FormatPrimitive(value.Value!, true, false)}"
                        : value.ToCSharpString();
                else Error(m.Symbol, "DefaultWhenMissing must be assignable to the selected member");
            }
            foreach (var a in Attributes(m.Symbol, "PackConvert"))
            {
                if (a.ConstructorArguments.Length != 2 || a.ConstructorArguments[0].Value is not ITypeSymbol old ||
                    a.ConstructorArguments[1].Value is not INamedTypeSymbol converter || converter.IsUnboundGenericType ||
                    !compilation.IsSymbolAccessibleWithin(converter, compilation.Assembly) ||
                    !converter.GetMembers("Convert").OfType<IMethodSymbol>().Any(f => f.IsStatic && !f.IsGenericMethod &&
                        !f.IsAbstract && !f.ReturnsByRef && !f.ReturnsByRefReadonly && f.Parameters.Length == 1 &&
                        f.Parameters[0].RefKind == RefKind.None && compilation.IsSymbolAccessibleWithin(f, compilation.Assembly) &&
                        SymbolEqualityComparer.Default.Equals(f.Parameters[0].Type, old) &&
                        SymbolEqualityComparer.Default.Equals(f.ReturnType, m.Type.Symbol)))
                {
                    Error(m.Symbol, "PackConvert needs an accessible static Target Convert(Source)");
                    continue;
                }
                var from = model.Add(old, location, name + "." + m.Symbol.Name);
                if (!conversions.TryGetValue(m, out var list)) conversions.Add(m, list = new());
                if (from.Shape is not (Shape.Primitive or Shape.String or Shape.Text) ||
                    from == m.Type || list.Any(c => c.From == from))
                {
                    Error(m.Symbol, "PackConvert requires a distinct former built-in scalar or string");
                    continue;
                }
                list.Add((from, Cs(converter)));
                from.RequireOperations(false);
            }
        }
        foreach (var child in n.Children) Collect(Storage(child));
    }

    private static string Strings(IEnumerable<string> names) => names.Any()
        ? "new string[] { " + string.Join(", ", names.Select(Literal)) + " }" : "null";

    private string Field(Member m)
    {
        var aliases = Strings(Aliases(m.Symbol, "FormerlyNamed"));
        string converters = conversions.TryGetValue(m, out var list) ? Strings(list.Select(c => AtomName(c.From))) : "null";
        return $"new({FieldId(m)}, {Literal(m.Symbol.Name)}, {indices[Storage(m.Type)]}, {aliases}, {(Critical(m.Symbol) ? "true" : "false")}, {converters}){CriticalMessage(m.Symbol)}";
    }

    internal void Manifest(SchemaManifest manifest)
    {
        foreach (var n in nodes)
        {
            string key = "document/" + name + "/" + n.Type;
            var (identity, version) = Identity(n);
            string aliases = Strings(Aliases(n.Symbol, "TypeAlias"));
            manifest.Add(key, $"{Kind(n)} {identity} v{version} critical={Critical(n.Symbol)} aliases={aliases}");
            foreach (var member in n.Members)
            {
                string prior = Strings(Aliases(member.Symbol, "FormerlyNamed"));
                string fallback = defaults.TryGetValue(member, out var value) ? value : "default";
                string converters = conversions.TryGetValue(member, out var list) ?
                    string.Join(", ", list.Select(c => c.From.Type + " via " + c.Codec)) : "";
                manifest.Add(key + "/" + member.Symbol.Name,
                    $"id={FieldId(member)} {member.Type.Type} critical={Critical(member.Symbol)} aliases={prior} default={fallback} convert={converters}");
            }
        }
    }

    private void Descriptor(Node n)
    {
        var (id, version) = Identity(n);
        int width = Atom(n) ? n.Size : n.Rank;
        string aliases = n.Shape is Shape.Object or Shape.Union ? Strings(Aliases(n.Symbol, "TypeAlias")) : "null";
        Line($"new(DocKind.{Kind(n)}, {Literal(id)}, {version}, {width}, new DocField[] {{");
        foreach (var m in n.Members) Line(Field(m) + ",");
        foreach (var arm in n.Alternatives) Line($"new({arm.Key}, \"case{arm.Key}\", {indices[arm.Value]}),");
        if (n.Key != null) Line($"new(0, \"Key\", {indices[n.Key]}),");
        if (n.Item != null) Line($"new(0, \"Item\", {indices[n.Item]}),");
        Line($"}}, {aliases}, {(Critical(n.Symbol) ? "true" : "false")}){CriticalMessage(n.Symbol)},");
    }
}
