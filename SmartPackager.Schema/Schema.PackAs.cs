using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace SmartPackager.Schema;

internal sealed partial class SchemaModel
{
    private readonly Dictionary<ITypeSymbol, (INamedTypeSymbol Adapter, ITypeSymbol Wire, int Version)> mappings =
        new(SymbolEqualityComparer.Default);

    // Both generators read the same source declarations. A consumer of an
    // exported root uses its published representation, without re-discovery.
    internal static IncrementalValueProvider<ImmutableArray<(INamedTypeSymbol Type, AttributeData Marker)>> Adapters(
        IncrementalGeneratorInitializationContext context) =>
        FindAdapters(context, "SmartPackager.PackAsAttribute`2")
            .Combine(FindAdapters(context, "SmartPackager.PackBodyAttribute`1"))
            .Select(static (pair, _) => pair.Left.AddRange(pair.Right));

    private static IncrementalValueProvider<ImmutableArray<(INamedTypeSymbol Type, AttributeData Marker)>> FindAdapters(
        IncrementalGeneratorInitializationContext context, string metadataName) =>
        context.SyntaxProvider.ForAttributeWithMetadataName(metadataName,
            static (node, _) => node is TypeDeclarationSyntax,
            static (ctx, _) => ((INamedTypeSymbol)ctx.TargetSymbol, ctx.Attributes[0])).Collect();

    internal void RegisterAdapter(INamedTypeSymbol adapter, AttributeData marker)
    {
        if (marker.AttributeClass?.MetadataName == "PackBodyAttribute`1")
        {
            RegisterBody(adapter, marker);
            return;
        }
        if (marker.AttributeClass?.TypeArguments.Length != 2) return;
        var source = marker.AttributeClass.TypeArguments[0];
        var wire = marker.AttributeClass.TypeArguments[1];
        var location = marker.ApplicationSyntaxReference?.GetSyntax().GetLocation();
        void Fail(string message) => Error(location, Cs(adapter), message);
        if (!adapter.IsStatic || adapter.IsGenericType || FileLocal(adapter) ||
            !compilation.IsSymbolAccessibleWithin(adapter, compilation.Assembly) ||
            !source.IsValueType || source.IsRefLikeType || Same(source, wire) ||
            marker.ConstructorArguments.Length != 1 || marker.ConstructorArguments[0].Value is not int version || version < 1)
        {
            Fail("PackAs requires an accessible static class, a value type, a distinct wire type and a positive version");
            return;
        }
        if (ScalarSize(wire) < 0 && wire.SpecialType != SpecialType.System_String)
        {
            Fail("PackAs requires a built-in fixed scalar or string as its wire type");
            return;
        }
        bool Method(string name, ITypeSymbol from, ITypeSymbol to) =>
            adapter.GetMembers(name).OfType<IMethodSymbol>().Any(f => f.MethodKind == MethodKind.Ordinary &&
                f.IsStatic && !f.IsGenericMethod && !f.IsAbstract && !f.IsVararg &&
                f.Parameters.Length == 1 && f.Parameters[0].RefKind == RefKind.None &&
                !f.ReturnsByRef && !f.ReturnsByRefReadonly && Same(f.ReturnType, to) &&
                Same(f.Parameters[0].Type, from) && compilation.IsSymbolAccessibleWithin(f, compilation.Assembly));
        if (!Method("ToWire", source, wire) || !Method("FromWire", wire, source))
        {
            Fail($"Expected static {Cs(wire)} ToWire({Cs(source)}) and static {Cs(source)} FromWire({Cs(wire)})");
            return;
        }
        if (mappings.ContainsKey(source))
        {
            Fail($"Multiple PackAs adapters for {Cs(source)}");
            return;
        }
        mappings.Add(source, (adapter, wire, version));
    }
}
