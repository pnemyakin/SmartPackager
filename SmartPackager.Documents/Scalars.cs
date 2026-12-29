using System.Globalization;
using SmartPackager.Compatible;
using static System.Buffers.Binary.BinaryPrimitives;

namespace SmartPackager.Documents;

// Only recognize the generator's exact built-in identities. Names from the file
// never trigger CLR type lookup, converters or application codecs.
internal static class Scalars
{
    private static (string Name, int Width) Identity<T>()
    {
        if (typeof(T) == typeof(byte)) return ("byte", 1);
        if (typeof(T) == typeof(sbyte)) return ("sbyte", 1);
        if (typeof(T) == typeof(short)) return ("short", 2);
        if (typeof(T) == typeof(ushort)) return ("ushort", 2);
        if (typeof(T) == typeof(int)) return ("int", 4);
        if (typeof(T) == typeof(uint)) return ("uint", 4);
        if (typeof(T) == typeof(long)) return ("long", 8);
        if (typeof(T) == typeof(ulong)) return ("ulong", 8);
        if (typeof(T) == typeof(float)) return ("float", 4);
        if (typeof(T) == typeof(double)) return ("double", 8);
        if (typeof(T) == typeof(bool)) return ("bool:bool:1", 1);
        if (typeof(T) == typeof(char)) return ("char:char:2", 2);
        if (typeof(T) == typeof(decimal)) return ("decimal:decimal:16", 16);
        if (typeof(T) == typeof(Guid)) return ("global::System.Guid:global::System.Guid:16", 16);
        if (typeof(T) == typeof(DateTimeOffset)) return ("global::System.DateTimeOffset:global::System.DateTimeOffset:10", 10);
        if (typeof(T) == typeof(DateOnly)) return ("global::System.DateOnly:global::System.DateOnly:4", 4);
        if (typeof(T) == typeof(DateTime)) return ("global::System.DateTime:global::System.DateTime:8", 8);
        if (typeof(T) == typeof(TimeSpan)) return ("global::System.TimeSpan:global::System.TimeSpan:8", 8);
        if (typeof(T) == typeof(TimeOnly)) return ("global::System.TimeOnly:global::System.TimeOnly:8", 8);
        if (typeof(T) == typeof(Half)) return ("global::System.Half:global::System.Half:2", 2);
        if (typeof(T) == typeof(Int128)) return ("global::System.Int128:global::System.Int128:16", 16);
        if (typeof(T) == typeof(UInt128)) return ("global::System.UInt128:global::System.UInt128:16", 16);
        if (typeof(T) == typeof(string)) return ("utf8:i32:-1", -1);
        if (typeof(T) == typeof(Uri)) return ("global::System.Uri:utf8:v1", -1);
        if (typeof(T) == typeof(Version)) return ("global::System.Version:utf8:v1", -1);
        throw new NotSupportedException($"Unsupported document scalar {typeof(T)}. Use raw access.");
    }

    private static class Defaults
    {
        internal static readonly byte[] Zeros = new byte[16];
        internal static readonly HashSet<(string, int)> Fixed =
        [
            Identity<byte>(), Identity<sbyte>(), Identity<short>(), Identity<ushort>(), Identity<int>(),
            Identity<uint>(), Identity<long>(), Identity<ulong>(), Identity<float>(), Identity<double>(),
            Identity<bool>(), Identity<char>(), Identity<decimal>(), Identity<Guid>(), Identity<DateTimeOffset>(),
            Identity<DateOnly>(), Identity<DateTime>(), Identity<TimeSpan>(), Identity<TimeOnly>(), Identity<Half>(),
            Identity<Int128>(), Identity<UInt128>()
        ];
    }

    internal static bool IsText(DocType type) => type.Kind == DocKind.Atom && type.Width == -1 &&
        type.Name is "utf8:i32:-1" or "global::System.Uri:utf8:v1" or "global::System.Version:utf8:v1";

    internal static ReadOnlySpan<byte> Default(DocType type)
    {
        if (IsText(type)) return [255, 255, 255, 255];
        if (type.Kind == DocKind.Atom && (Defaults.Fixed.Contains((type.Name, type.Width)) ||
            Range<int>(type, out _, out _) || Range<long>(type, out _, out _)))
            return Defaults.Zeros.AsSpan(0, type.Width);
        throw new InvalidOperationException($"Supply the payload of {type.Name} with SetRaw before committing.");
    }

    private static void Check<T>(DocType type)
    {
        if (type.Kind != DocKind.Atom || (type.Name, type.Width) != Identity<T>())
            throw new InvalidCastException($"Cannot access {type.Name} as {typeof(T)}.");
    }

    private static bool Range<T>(DocType type, out long min, out long max)
    {
        min = max = 0;
        if (type.Kind != DocKind.Atom || type.Name.Length > 80 ||
            !type.Name.StartsWith("PackRange:v1:", StringComparison.Ordinal)) return false;
        string[] parts = type.Name.Split(':');
        if (parts.Length != 6 || (parts[2] != "int" || typeof(T) != typeof(int)) &&
            (parts[2] != "long" || typeof(T) != typeof(long))) return false;
        if (!long.TryParse(parts[3], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out min) ||
            !long.TryParse(parts[4], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out max) ||
            min > max || typeof(T) == typeof(int) && (min < int.MinValue || max > int.MaxValue) ||
            type.Width != 1 + System.Numerics.BitOperations.Log2(unchecked((ulong)(max - min))) / 8 ||
            parts[5] != type.Width.ToString(CultureInfo.InvariantCulture))
            throw new InvalidDataException("Invalid PackRange descriptor.");
        return true;
    }

    internal static T Read<T>(DocType type, ReadOnlySpan<byte> b)
    {
        if (Range<T>(type, out long min, out long max))
        {
            var input = new WireReader(b);
            long value = WireNumbers.ReadRange(ref input, min, max, type.Width);
            return typeof(T) == typeof(int) ? (T)(object)(int)value : (T)(object)value;
        }
        Check<T>(type);
        if (type.Width < 0)
        {
            var reader = new WireReader(b);
            string? text = reader.String();
            reader.Finish();
            if (typeof(T) == typeof(Uri)) return (T)(object)WireScalar.ReadUri(text)!;
            if (typeof(T) == typeof(Version)) return (T)(object)WireScalar.ReadVersion(text)!;
            return (T)(object)text!;
        }
        if (typeof(T) == typeof(byte)) return (T)(object)(b[0]);
        if (typeof(T) == typeof(sbyte)) return (T)(object)(unchecked((sbyte)b[0]));
        if (typeof(T) == typeof(short)) return (T)(object)(ReadInt16LittleEndian(b));
        if (typeof(T) == typeof(ushort)) return (T)(object)(ReadUInt16LittleEndian(b));
        if (typeof(T) == typeof(int)) return (T)(object)(ReadInt32LittleEndian(b));
        if (typeof(T) == typeof(uint)) return (T)(object)(ReadUInt32LittleEndian(b));
        if (typeof(T) == typeof(long)) return (T)(object)(ReadInt64LittleEndian(b));
        if (typeof(T) == typeof(ulong)) return (T)(object)(ReadUInt64LittleEndian(b));
        if (typeof(T) == typeof(float)) return (T)(object)(ReadSingleLittleEndian(b));
        if (typeof(T) == typeof(double)) return (T)(object)(ReadDoubleLittleEndian(b));
        if (typeof(T) == typeof(bool)) return (T)(object)(b[0] switch { 0 => false, 1 => true, _ => throw new InvalidDataException("Invalid boolean.") });
        if (typeof(T) == typeof(char)) return (T)(object)((char)ReadUInt16LittleEndian(b));
        if (typeof(T) == typeof(decimal)) return (T)(object)(WireScalar.ReadDecimal(b));
        if (typeof(T) == typeof(Guid)) return (T)(object)(new Guid(b, true));
        if (typeof(T) == typeof(DateTimeOffset)) return (T)(object)(WireScalar.ReadOffset(b));
        if (typeof(T) == typeof(DateOnly)) return (T)(object)(DateOnly.FromDayNumber(ReadInt32LittleEndian(b)));
        if (typeof(T) == typeof(DateTime)) return (T)(object)(new DateTime(ReadInt64LittleEndian(b)));
        if (typeof(T) == typeof(TimeSpan)) return (T)(object)(new TimeSpan(ReadInt64LittleEndian(b)));
        if (typeof(T) == typeof(TimeOnly)) return (T)(object)(new TimeOnly(ReadInt64LittleEndian(b)));
        if (typeof(T) == typeof(Half)) return (T)(object)(ReadHalfLittleEndian(b));
        if (typeof(T) == typeof(Int128)) return (T)(object)(ReadInt128LittleEndian(b));
        if (typeof(T) == typeof(UInt128)) return (T)(object)(ReadUInt128LittleEndian(b));
        throw new NotSupportedException();
    }

    internal static byte[] Write<T>(DocType type, T value)
    {
        if (Range<T>(type, out long min, out long max))
        {
            var bytes = new byte[type.Width];
            var output = new WireWriter(bytes);
            WireNumbers.WriteRange(ref output, value is int i ? i : (long)(object)value!, min, max, type.Width);
            return bytes;
        }
        Check<T>(type);
        if (type.Width < 0)
        {
            string? text = value is Uri uri ? WireScalar.UriText(uri) : value?.ToString();
            var bytes = new byte[MeasureContext.StringSize(text)];
            var writer = new WireWriter(bytes);
            writer.String(text);
            return bytes;
        }
        var b = new byte[type.Width];
        switch (value)
        {
            case byte v: b[0] = v; break;
            case sbyte v: b[0] = unchecked((byte)v); break;
            case short v: WriteInt16LittleEndian(b, v); break;
            case ushort v: WriteUInt16LittleEndian(b, v); break;
            case int v: WriteInt32LittleEndian(b, v); break;
            case uint v: WriteUInt32LittleEndian(b, v); break;
            case long v: WriteInt64LittleEndian(b, v); break;
            case ulong v: WriteUInt64LittleEndian(b, v); break;
            case float v: WriteSingleLittleEndian(b, v); break;
            case double v: WriteDoubleLittleEndian(b, v); break;
            case bool v: b[0] = v ? (byte)1 : (byte)0; break;
            case char v: WriteUInt16LittleEndian(b, v); break;
            case decimal v: WireScalar.WriteDecimal(b, v); break;
            case Guid v: v.TryWriteBytes(b, true, out _); break;
            case DateTimeOffset v: WireScalar.WriteOffset(b, v); break;
            case DateOnly v: WriteInt32LittleEndian(b, v.DayNumber); break;
            case DateTime v: WriteInt64LittleEndian(b, v.Ticks); break;
            case TimeSpan v: WriteInt64LittleEndian(b, v.Ticks); break;
            case TimeOnly v: WriteInt64LittleEndian(b, v.Ticks); break;
            case Half v: WriteHalfLittleEndian(b, v); break;
            case Int128 v: WriteInt128LittleEndian(b, v); break;
            case UInt128 v: WriteUInt128LittleEndian(b, v); break;
            default: throw new NotSupportedException();
        }
        return b;
    }
}
