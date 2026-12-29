using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using static System.Globalization.CultureInfo;

namespace SmartPackager.Schema;

internal sealed partial class Node
{
    // Null means that a default instance can be registered before reading members.
    internal int[]? Constructor;
    internal bool BypassConstructor;
    internal string Allocate => BypassConstructor
        ? $"({Type})global::System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof({Type}))"
        : $"new {Type}()";
    internal bool Tuple;
    internal readonly SortedDictionary<ushort, Node> Alternatives = new();
}

internal sealed partial class SchemaModel
{
    private bool Union(Node n, INamedTypeSymbol named, Location? location, string path, int depth)
    {
        var entries = named.GetAttributes().Where(a => a.AttributeClass?.ToDisplayString() ==
            "SmartPackager.PackUnionAttribute").ToArray();
        if (entries.Length == 0) return false;
        n.Shape = Shape.Union;
        foreach (var a in entries)
        {
            if (a.ConstructorArguments.Length != 2 || a.ConstructorArguments[0].Value is not ushort tag ||
                tag == 0 || n.Alternatives.ContainsKey(tag) ||
                a.ConstructorArguments[1].Value is not INamedTypeSymbol { TypeKind: TypeKind.Class } type ||
                type.IsUnboundGenericType || type.IsAbstract || Same(type, named) ||
                !compilation.ClassifyCommonConversion(type, named).IsImplicit ||
                !compilation.ClassifyCommonConversion(type, named).IsReference ||
                n.Alternatives.Values.Any(x => Same(x.Symbol, type)))
            {
                Error(location, path, "PackUnion requires distinct nonzero tags and distinct concrete subtypes");
                continue;
            }
            n.Alternatives.Add(tag, Add(type, location, path + "." + type.Name, depth + 1));
        }
        n.Format = "union:u16:0{" + string.Join("|", n.Alternatives.Select(pair =>
            pair.Key.ToString(InvariantCulture) + "=" + pair.Value.Type)) + "}";
        return true;
    }

    private static ITypeSymbol? MemberType(ISymbol? m) => m switch
    {
        IFieldSymbol f => f.Type,
        IPropertySymbol p => p.Type,
        _ => null
    };

    private static bool Matches(ISymbol member, IParameterSymbol parameter) =>
        parameter.RefKind == RefKind.None && Same(MemberType(member), parameter.Type) &&
        string.Equals(member.Name, parameter.Name, StringComparison.OrdinalIgnoreCase);

    // Even an omitted handle can depend on initialization or release logic.
    // These are detectable resource types, not a proof about arbitrary user code.
    private static bool ResourceType(ITypeSymbol type)
    {
        if (type is IArrayTypeSymbol array) return ResourceType(array.ElementType);
        if (type is INamedTypeSymbol n && (n.TypeArguments.Any(ResourceType) ||
            n.ContainingType != null && ResourceType(n.ContainingType))) return true;
        bool Disposable(ITypeSymbol t) => t.SpecialType == SpecialType.System_IDisposable ||
            t.Name == "IAsyncDisposable" && Cs(t) == "global::System.IAsyncDisposable";
        return type.TypeKind is TypeKind.Pointer or TypeKind.FunctionPointer ||
            type.SpecialType is SpecialType.System_IntPtr or SpecialType.System_UIntPtr ||
            Disposable(type) || type.AllInterfaces.Any(Disposable);
    }

    // Only the defining assembly can check the complete field list, including
    // private storage. A consumer of its PackExport needs no direct allocator.
    private bool CanBypassConstructor(INamedTypeSymbol type, Location? location, string path)
    {
        if (type.TypeKind != TypeKind.Class || !type.IsSealed || type.IsStatic || type.IsGenericType ||
            type.IsRecord || type.IsComImport || type.BaseType?.SpecialType != SpecialType.System_Object ||
            type.AllInterfaces.Length != 0 || !Same(type.ContainingAssembly, compilation.Assembly))
        {
            Error(location, path, "PackWithoutConstructor requires a local sealed data class without inheritance or interfaces. Export a PackRoot from the defining assembly for external use");
            return false;
        }
        foreach (var m in type.GetMembers())
        {
            if (m.IsStatic) continue;
            if (m is IMethodSymbol ctor && Has(ctor, "SmartPackager.PackConstructorAttribute"))
            {
                Error(location, path, "PackWithoutConstructor conflicts with PackConstructor");
                return false;
            }
            int budget = 512;
            if (m is IMethodSymbol { MethodKind: MethodKind.Destructor } or IEventSymbol or IPropertySymbol ||
                m is IFieldSymbol f && (f.IsReadOnly || f.IsRequired || f.DeclaredAccessibility != Accessibility.Public ||
                    !Bounded(f.Type, ref budget) || ResourceType(f.Type)))
            {
                Error(m.Locations.FirstOrDefault(l => l.IsInSource) ?? location, path + "." + m.Name,
                    "PackWithoutConstructor requires mutable public data fields without handles, disposable resources or finalizers");
                return false;
            }
        }
        return true;
    }

    // Keep the normal mutable path when available. Constructor parameters can
    // opt a getter-only property into the wire format, unlike computed getters.
    private IMethodSymbol? SelectConstructor(INamedTypeSymbol type, Location? location, string path)
    {
        var marked = type.InstanceConstructors.Where(c => Has(c, "SmartPackager.PackConstructorAttribute")).ToArray();
        bool Accessible(IMethodSymbol c) => compilation.IsSymbolAccessibleWithin(c, compilation.Assembly);
        if (marked.Length != 0)
        {
            if (marked.Length != 1 || !Accessible(marked[0]))
            {
                Error(location, path, "Specify one accessible PackConstructor");
                return null;
            }
            return marked[0];
        }
        var members = new List<ISymbol>();
        for (var t = type; t != null && t.SpecialType == SpecialType.None; t = t.BaseType)
            members.AddRange(t.GetMembers().Where(m => !m.IsStatic && !m.IsImplicitlyDeclared &&
                m.DeclaredAccessibility == Accessibility.Public && m is not IPropertySymbol { IsIndexer: true } && MemberType(m) != null &&
                !Has(m, "SmartPackager.Automatic.NotPackAttribute") && !Has(m, "System.NonSerializedAttribute")));
        var necessary = members.Where(m => m is IFieldSymbol { IsReadOnly: true } or
            IPropertySymbol { SetMethod.IsInitOnly: true }).ToArray();
        if (necessary.Length == 0 && type.InstanceConstructors.Any(c => c.Parameters.Length == 0 && Accessible(c)) &&
            members.Any(m => m is IFieldSymbol or IPropertySymbol { SetMethod: not null }))
            return null;
        var candidates = type.InstanceConstructors.Where(c => Accessible(c) && c.Parameters.Length != 0 &&
            c.Parameters.All(p => members.Any(m => Matches(m, p))) &&
            necessary.All(m => c.Parameters.Any(p => Matches(m, p)))).ToArray();
        if (candidates.Length == 1) return candidates[0];
        if (candidates.Length > 1)
            Error(location, path, "Ambiguous constructors. Mark one with PackConstructor");
        else if (type.IsReferenceType && !type.InstanceConstructors.Any(c => c.Parameters.Length == 0 && Accessible(c)))
            Error(location, path, "Requires an accessible parameterless constructor, matching PackConstructor or PackCodec");
        return null;
    }

    private void BindConstructor(Node n, IMethodSymbol ctor, Location? location, string path)
    {
        var indices = new List<int>();
        foreach (var p in ctor.Parameters)
        {
            int index = n.Members.FindIndex(m => Matches(m.Symbol, p));
            if (index < 0 || index != n.Members.FindLastIndex(m => Matches(m.Symbol, p)) || indices.Contains(index))
            {
                Error(location, path, $"PackConstructor parameter '{p.Name}' must match exactly one selected member");
                return;
            }
            indices.Add(index);
        }
        n.Constructor = indices.ToArray();
    }
}
