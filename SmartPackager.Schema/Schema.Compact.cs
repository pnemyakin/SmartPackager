using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using static System.Globalization.CultureInfo;

namespace SmartPackager.Schema;

internal sealed partial class Node
{
    internal Node? Uncompressed;
    internal string? Packing;
    internal string? RangeArguments;
    internal string WireType => Packing == null ? Type : Type + "#" + Format;
}

internal sealed partial class SchemaModel
{
    private readonly Dictionary<string, Node> variants = new(StringComparer.Ordinal);

    private Node MemberFormat(ISymbol member, Node plain, Location? location, string path)
    {
        var attributes = member.GetAttributes().Where(a => a.AttributeClass?.ToDisplayString() is
            "SmartPackager.PackVarIntAttribute" or "SmartPackager.PackZigZagAttribute" or
            "SmartPackager.PackRangeAttribute" or "SmartPackager.PackBitsAttribute").ToArray();
        if (attributes.Length == 0) return plain;
        Node Fail(string message) { Error(location, path, message); return plain; }
        if (attributes.Length != 1) return Fail("Choose one compact representation per member");
        var a = attributes[0];
        string mode = a.AttributeClass!.Name.Replace("Attribute", "");
        bool array = plain.Shape == Shape.Array && plain.Rank == 1;
        var item = array ? plain.Item! : plain;
        if (item.Shape != Shape.Primitive)
            return Fail("Compact fields require built-in scalars or one-dimensional arrays");
        string format = mode + ":v1:" + plain.Type;
        int width = -1;
        string? range = null;
        switch (mode)
        {
            case "PackBits":
                if (!array || item.Type != "bool") return Fail("PackBits requires bool[]");
                break;
            case "PackVarInt":
                if (item.Type is not ("int" or "uint" or "long" or "ulong"))
                    return Fail("PackVarInt requires a 32-bit or 64-bit integer or array");
                break;
            case "PackZigZag":
                if (item.Type is not ("int" or "long")) return Fail("PackZigZag requires int, long or an array of either");
                break;
            case "PackRange":
                if (array || item.Type is not ("int" or "long") || a.ConstructorArguments.Length != 2 ||
                    a.ConstructorArguments[0].Value is not long minimum ||
                    a.ConstructorArguments[1].Value is not long maximum || maximum < minimum ||
                    item.Type == "int" && (minimum < int.MinValue || maximum > int.MaxValue))
                    return Fail("PackRange requires an ordered interval within an int or long");
                width = 1;
                for (ulong last = unchecked((ulong)(maximum - minimum)); last > 255; last >>= 8) width++;
                format += FormattableString.Invariant($":{minimum}:{maximum}:{width}");
                range = FormattableString.Invariant($"{minimum}L, {maximum}L, {width}");
                break;
        }
        if (variants.TryGetValue(format, out var prior)) return prior;
        if (variants.Count + graph.Count >= 8192) return Fail("Too many compact variants");
        var variant = new Node(plain.Symbol, graph.Count + variants.Count)
        {
            Shape = Shape.Compact, Format = format, Packing = mode, Uncompressed = plain,
            RangeArguments = range, Size = width
        };
        variants.Add(format, variant);
        return variant;
    }
}
