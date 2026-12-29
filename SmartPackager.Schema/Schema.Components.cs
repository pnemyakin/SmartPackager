using Microsoft.CodeAnalysis;
using System;
using System.Linq;

namespace SmartPackager.Schema;

internal sealed partial class SchemaModel
{
    // Use the ordinary member emitter. Skip only known alternate views of
    // the same storage and fail if the remaining writable shape changes.
    private sealed class Components(SymbolKind kind, string type, string[] names, params string[] aliases)
    {
        internal bool IsAlias(ISymbol member) => member is IPropertySymbol &&
            aliases.Contains(member.Name, StringComparer.Ordinal);

        internal bool Matches(Node node) =>
            node.Members.Select(m => m.Symbol.Name).SequenceEqual(names, StringComparer.Ordinal) &&
            node.Members.All(m => m.Symbol.Kind == kind && Cs(m.Type.Symbol) == type);
    }

    private Components? KnownComponents(INamedTypeSymbol t)
    {
        if (t.TypeKind != TypeKind.Struct || t.ContainingType != null || t.IsGenericType) return null;
        if (t.Name is "Vector2" or "Vector3" or "Vector4" or "Quaternion" &&
            Same(t, compilation.GetTypeByMetadataName("System.Numerics." + t.Name)))
        {
            return new Components(SymbolKind.Field, "float", t.Name switch
            {
                "Vector2" => new[] { "X", "Y" },
                "Vector3" => new[] { "X", "Y", "Z" },
                _ => new[] { "W", "X", "Y", "Z" }
            });
        }
        if (t.ContainingAssembly.Name != "UnityEngine.CoreModule" ||
            t.ContainingNamespace.ToDisplayString() != "UnityEngine") return null;
        return t.Name switch
        {
            "Quaternion" => new Components(SymbolKind.Field, "float", new[] { "w", "x", "y", "z" }, "eulerAngles"),
            "Bounds" => new Components(SymbolKind.Property, "global::UnityEngine.Vector3",
                new[] { "center", "extents" }, "min", "max", "size"),
            "BoundsInt" => new Components(SymbolKind.Property, "global::UnityEngine.Vector3Int",
                new[] { "position", "size" }, "min", "max", "x", "y", "z", "xMin", "xMax", "yMin", "yMax", "zMin", "zMax"),
            "Rect" or "RectInt" => new Components(SymbolKind.Property, t.Name == "Rect" ? "float" : "int",
                new[] { "height", "width", "x", "y" }, "center", "min", "max", "position", "size", "xMin", "xMax", "yMin", "yMax"),
            _ => null
        };
    }
}
