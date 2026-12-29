using System.Buffers.Binary;

namespace SmartPackager.Compatible;

internal static class ScalarMigration
{
    internal static bool Widens(DocType from, DocType to) =>
        from.Width == Width(from.Name) && to.Width == Width(to.Name) && (from.Name, to.Name) switch
        {
            ("sbyte", "short" or "int" or "long") => true,
            ("byte", "short" or "int" or "long" or "ushort" or "uint" or "ulong") => true,
            ("short", "int" or "long") or ("ushort", "int" or "uint" or "long" or "ulong") => true,
            ("int", "long") or ("uint", "long" or "ulong") or ("float", "double") => true,
            _ => false
        };

    private static int Width(string name) => name switch
    {
        "sbyte" or "byte" => 1,
        "short" or "ushort" => 2,
        "int" or "uint" or "float" => 4,
        "long" or "ulong" or "double" => 8,
        _ => -2
    };

    internal static byte[] Widen(ReadOnlySpan<byte> value, string from, string to)
    {
        int width = Width(to);
        if (width <= 0 || value.Length != Width(from)) throw new InvalidDataException("Invalid conversion.");
        byte[] bytes = new byte[width];
        if (from == "float")
            BinaryPrimitives.WriteDoubleLittleEndian(bytes, BinaryPrimitives.ReadSingleLittleEndian(value));
        else
        {
            if ((from is "sbyte" or "short" or "int") && (value[^1] & 128) != 0) bytes.AsSpan().Fill(255);
            value.CopyTo(bytes);
        }
        return bytes;
    }
}
