using System.Buffers.Binary;
using System.ComponentModel;

namespace SmartPackager;

/// <summary>Wire representations shared by standalone and RPC generators.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WireScalar
{
    public static void WriteDecimal(Span<byte> dest, decimal value)
    {
        Span<int> parts = stackalloc int[4];
        decimal.GetBits(value, parts);
        for (int i = 0; i < 4; i++)
            BinaryPrimitives.WriteInt32LittleEndian(dest[(4 * i)..], parts[i]);
    }

    public static decimal ReadDecimal(ReadOnlySpan<byte> source)
    {
        Span<int> parts = stackalloc int[4];
        for (int i = 0; i < 4; i++)
            parts[i] = BinaryPrimitives.ReadInt32LittleEndian(source[(4 * i)..]);
        try { return new decimal(parts); }
        catch (ArgumentException e) { throw new InvalidDataException("Invalid decimal flags.", e); }
    }

    public static void WriteOffset(Span<byte> dest, DateTimeOffset value)
    {
        BinaryPrimitives.WriteInt64LittleEndian(dest, value.Ticks);
        BinaryPrimitives.WriteInt16LittleEndian(dest[8..], (short)(value.Offset.Ticks / TimeSpan.TicksPerMinute));
    }

    public static DateTimeOffset ReadOffset(ReadOnlySpan<byte> source)
    {
        int minutes = BinaryPrimitives.ReadInt16LittleEndian(source[8..]);
        try { return new(BinaryPrimitives.ReadInt64LittleEndian(source), TimeSpan.FromMinutes(minutes)); }
        catch (ArgumentException e) { throw new InvalidDataException("Invalid timestamp or offset.", e); }
    }

    public static string? UriText(Uri? value)
    {
        if (value is null) return null;
        if (value.GetType() != typeof(Uri)) throw new InvalidDataException("Expected a Uri.");
        // Preserve the interpretation of a string that could be either relative or absolute.
        return (value.IsAbsoluteUri ? "A" : "R") + value.OriginalString;
    }

    public static Uri? ReadUri(string? text)
    {
        if (text is null) return null;
        if (text.Length == 0 || text[0] is not ('R' or 'A') ||
            !Uri.TryCreate(text[1..], text[0] == 'A' ? UriKind.Absolute : UriKind.Relative, out var value))
            throw new InvalidDataException("Invalid URI.");
        return value;
    }

    public static Version? ReadVersion(string? text)
    {
        if (text is null) return null;
        if (!Version.TryParse(text, out var value) || text != value.ToString())
            throw new InvalidDataException("Invalid version.");
        return value;
    }
}
