using Microsoft.CodeAnalysis;
using System.Linq;

namespace SmartPackager.Schema;

internal sealed partial class SchemaModel
{
    // Roslyn's Construct substitutes types but does not check the generic constraints.
    // Report the error at the schema member instead of emitting an invalid method call.
    private bool ConstraintsSatisfied(INamedTypeSymbol codec)
    {
        var definition = codec.OriginalDefinition;
        ITypeSymbol Close(ITypeSymbol t)
        {
            if (t is ITypeParameterSymbol parameter && Same(parameter.ContainingSymbol, definition))
                return codec.TypeArguments[parameter.Ordinal];
            if (t is IArrayTypeSymbol array) return compilation.CreateArrayTypeSymbol(Close(array.ElementType), array.Rank);
            if (t is INamedTypeSymbol { IsGenericType: true, Arity: > 0 } named)
                return named.ConstructedFrom.Construct(named.TypeArguments.Select(Close).ToArray());
            return t;
        }

        for (int i = 0; i < definition.Arity; ++i)
        {
            var p = definition.TypeParameters[i];
            var arg = codec.TypeArguments[i];
            if (p.HasUnmanagedTypeConstraint && !arg.IsUnmanagedType || p.HasReferenceTypeConstraint && !arg.IsReferenceType ||
                p.HasValueTypeConstraint && (!arg.IsValueType || arg.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T) ||
                p.HasConstructorConstraint && !arg.IsValueType &&
                (arg is not INamedTypeSymbol t || t.IsAbstract ||
                 !t.InstanceConstructors.Any(c => c.Parameters.Length == 0 && c.DeclaredAccessibility == Accessibility.Public)))
                return false;
            foreach (var constraint in p.ConstraintTypes)
            {
                var conversion = compilation.ClassifyCommonConversion(arg, Close(constraint));
                if (!conversion.IsImplicit || conversion.IsNumeric || conversion.IsUserDefined || conversion.IsNullable) return false;
            }
        }
        return true;
    }
}
