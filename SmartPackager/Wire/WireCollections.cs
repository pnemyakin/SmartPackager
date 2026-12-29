using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SmartPackager;

/// <summary>Comparer tags and allocation accounting for generated dictionary and set codecs.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class WireCollections
{
    public static byte Equality<T>(IEqualityComparer<T> comparer) =>
        ReferenceEquals(comparer, EqualityComparer<T>.Default) ? (byte)0 : StringComparerTag<T>(comparer);

    public static byte Ordering<T>(IComparer<T> comparer) =>
        ReferenceEquals(comparer, Comparer<T>.Default) ? (byte)0 : StringComparerTag<T>(comparer);

    private static byte StringComparerTag<T>(object comparer)
    {
        if (typeof(T) == typeof(string))
        {
            if (ReferenceEquals(comparer, StringComparer.Ordinal)) return 1;
            if (ReferenceEquals(comparer, StringComparer.OrdinalIgnoreCase)) return 2;
        }
        throw new InvalidDataException("Unsupported comparer. Specify a PackCodec.");
    }

    public static IEqualityComparer<T> Equality<T>(byte tag) =>
        tag == 0 ? EqualityComparer<T>.Default : (IEqualityComparer<T>)(object)ReadComparer<T>(tag);

    public static IComparer<T> Ordering<T>(byte tag) =>
        tag == 0 ? Comparer<T>.Default : (IComparer<T>)(object)ReadComparer<T>(tag);

    private static StringComparer ReadComparer<T>(byte tag) =>
        typeof(T) != typeof(string) ? throw new InvalidDataException("Invalid comparer for key type.") :
        tag switch
        {
            1 => StringComparer.Ordinal,
            2 => StringComparer.OrdinalIgnoreCase,
            _ => throw new InvalidDataException("Invalid string comparer.")
        };

    // The local budget is a conservative charge, not the CLR's object layout.
    // Hash tables reserve prime-sized buckets and entries. Account for rounding,
    // hash/link fields and slack. Sorted collections own tree nodes instead.
    public static void ReserveIndex<T>(ref WireReader reader, int count, int minimumBytes, bool sorted)
    {
        reader.Reserve(count, minimumBytes);
        long element = Unsafe.SizeOf<T>();
        reader.Charge(sorted ? count * (element + 64) : count * 3L * (element + 32));
    }
}
