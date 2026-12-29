using System.ComponentModel;

namespace SmartPackager;

/// <summary>Unsigned LEB128. Signed values use their two's-complement bits.</summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public sealed class PackVarIntAttribute : Attribute { }

/// <summary>Map signed values near zero to small unsigned LEB128 values.</summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public sealed class PackZigZagAttribute : Attribute { }

/// <summary>Encode value - minimum in the fewest whole bytes. Both endpoints are inclusive.</summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public sealed class PackRangeAttribute(long minimum, long maximum) : Attribute
{
    public long Minimum { get; } = minimum;
    public long Maximum { get; } = maximum;
}

/// <summary>Eight booleans per byte for bool[] fields. Low bit first.</summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public sealed class PackBitsAttribute : Attribute { }

[EditorBrowsable(EditorBrowsableState.Never)]
public static class WireNumbers
{
    public static ulong ZigZag(long value) => unchecked((ulong)((value << 1) ^ (value >> 63)));
    public static long Signed(ulong value) => unchecked((long)(value >> 1) ^ -(long)(value & 1));

    public static int Size(ulong value)
    {
        int bytes = 1;
        while (value >= 128) { ++bytes; value >>= 7; }
        return bytes;
    }

    public static void Write(ref WireWriter writer, ulong value)
    {
        while (value >= 128)
        {
            writer.Take(1)[0] = unchecked((byte)(value | 128));
            value >>= 7;
        }
        writer.Take(1)[0] = (byte)value;
    }

    public static ulong Read(ref WireReader reader, int width)
    {
        if (width is not (32 or 64)) throw new ArgumentOutOfRangeException(nameof(width));
        ulong result = 0;
        for (int shift = 0; shift < width; shift += 7)
        {
            byte group = reader.Take(1)[0];
            int remaining = width - shift;
            if (remaining < 7 && group >= 1 << remaining)
                throw new InvalidDataException("VarInt overflow.");
            result |= (ulong)(group & 127) << shift;
            if (group < 128)
            {
                if (group == 0 && shift != 0) throw new InvalidDataException("Non-canonical VarInt.");
                return result;
            }
        }
        throw new InvalidDataException("Invalid VarInt.");
    }

    public static void WriteRange(ref WireWriter writer, long value, long minimum, long maximum, int width)
    {
        if (value < minimum || value > maximum) throw new InvalidDataException("Value outside PackRange.");
        ulong offset = unchecked((ulong)(value - minimum));
        var bytes = writer.Take(width);
        for (int i = 0; i < width; ++i) { bytes[i] = unchecked((byte)offset); offset >>= 8; }
    }

    public static long ReadRange(ref WireReader reader, long minimum, long maximum, int width)
    {
        var bytes = reader.Take(width);
        ulong offset = 0;
        for (int i = width - 1; i >= 0; --i) offset = offset << 8 | bytes[i];
        if (offset > unchecked((ulong)(maximum - minimum)))
            throw new InvalidDataException("Invalid PackRange offset.");
        return unchecked(minimum + (long)offset);
    }

    public static void WriteBits(ref WireWriter writer, bool[] values)
    {
        var data = writer.Take((values.Length + 7) >> 3);
        data.Clear();
        for (int i = 0; i < values.Length; ++i)
            if (values[i]) data[i >> 3] |= (byte)(1 << (i & 7));
    }

    public static bool[] ReadBits(ref WireReader reader, int count)
    {
        reader.ReserveCollection<bool>(count, 0);
        var data = reader.Take((count + 7) >> 3);
        if ((count & 7) != 0 && data[^1] >> (count & 7) != 0)
            throw new InvalidDataException("Non-zero boolean padding.");
        var values = new bool[count];
        for (int i = 0; i < count; ++i) values[i] = (data[i >> 3] & (1 << (i & 7))) != 0;
        return values;
    }
}
