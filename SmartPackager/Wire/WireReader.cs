using System.Buffers.Binary;
using System.Text;
using System.Runtime.CompilerServices;

namespace SmartPackager;

/// <summary>Valid collection dimensions exceed this reader's local storage allowance.</summary>
public sealed class CollectionLimitException() : Exception("Collection memory limit exceeded.");

public ref struct WireReader(ReadOnlySpan<byte> message)
{
    private ReadOnlySpan<byte> _message = message;
    private readonly int _length = message.Length;
    private object? _first, _second, _third;
    private List<object>? _rest;
    private int _depth;
    private int _elements;
    private long _collectionBytes;
    private readonly long _capacity = DefaultCollectionBytes;
    public readonly long RemainingCollectionBytes => _capacity - _collectionBytes;
    public const long DefaultCollectionBytes = 256L << 20;
    public WireReader(ReadOnlySpan<byte> message, long maxCollectionBytes) : this(message)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxCollectionBytes);
        _capacity = maxCollectionBytes;
    }
    public readonly int Position => _length - _message.Length;
    public readonly int Remaining => _message.Length;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<byte> Take(int length)
    {
        var remaining = _message;
        if ((uint)length > (uint)remaining.Length) ThrowTruncated();
        var slice = remaining[..length];
        _message = remaining[length..];
        return slice;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowTruncated() => throw new InvalidDataException("Truncated message.");

    public readonly void AssertSize(int expected)
    {
        if (Position != expected) throw new InvalidDataException("Codec size mismatch.");
    }
    public readonly void Finish() => AssertSize(_length);

    public int Int32() => BinaryPrimitives.ReadInt32LittleEndian(Take(4));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string? String()
    {
        int length = Int32();
        return length == -1 ? null : Decode(Take(length));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static string Decode(ReadOnlySpan<byte> source) =>
        (Ascii.IsValid(source) ? Encoding.ASCII : MeasureContext.Utf8).GetString(source);

    public ReadOnlySpan<byte> Bytes() => Take(Int32());

    public int Dimension()
    {
        int count = Int32();
        MeasureContext.CheckLength(count);
        return count;
    }

    public void Reserve(int count, int minimumBytes)
    {
        if (count < 0 || minimumBytes < 0 || count > MeasureContext.MaxElements - _elements ||
            (long)count * minimumBytes > Remaining)
            throw new InvalidDataException("Invalid collection length.");
        _elements += count;
    }

    // Element-count checks alone do not bound an array of large structs with a
    // small custom representation. Account for the backing store before allocating.
    public void ReserveCollection<T>(int count, int minimumBytes)
    {
        Reserve(count, minimumBytes);
        ChargeStorage<T>(count);
    }

    public void ChargeStorage<T>(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        Charge((long)Unsafe.SizeOf<T>() * count);
    }

    internal void Charge(long bytes)
    {
        if (bytes < 0 || bytes > RemainingCollectionBytes) throw new CollectionLimitException();
        _collectionBytes += bytes;
    }

    public bool Begin<T>(out T? value) where T : class
    {
        byte tag = Take(1)[0];
        value = null;
        if (tag == 0) return false;
        if (tag == 1)
        {
            if (++_depth > MeasureContext.MaxDepth)
                throw new InvalidDataException("Object nesting limit exceeded.");
            return true;
        }
        if (tag != 2) throw new InvalidDataException("Invalid reference tag.");
        int index = Int32();
        object? previous = index switch
        {
            1 => _first,
            2 => _second,
            3 => _third,
            >= 4 when _rest is not null && index - 4 < _rest.Count => _rest[index - 4],
            _ => null
        };
        if (previous == null || ReferenceEquals(previous, Unfinished) || previous.GetType() != typeof(T))
            throw new InvalidDataException("Invalid back reference.");
        value = (T)previous;
        return false;
    }

    public void Register(object value)
    {
        if (_first is null) _first = value;
        else if (_second is null) _second = value;
        else if (_third is null) _third = value;
        else
        {
            _rest ??= [];
            if (_rest.Count >= MeasureContext.MaxReferences - 3)
                throw new InvalidDataException("Reference limit exceeded.");
            _rest.Add(value);
        }
    }
    private static readonly object Unfinished = new();

    public int ReserveInstance()
    {
        Register(Unfinished);
        return _rest?.Count + 3 ?? (_third != null ? 3 : _second != null ? 2 : 1);
    }

    public void CompleteInstance(int slot, object value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (slot == 1 && ReferenceEquals(_first, Unfinished)) _first = value;
        else if (slot == 2 && ReferenceEquals(_second, Unfinished)) _second = value;
        else if (slot == 3 && ReferenceEquals(_third, Unfinished)) _third = value;
        else if (slot >= 4 && _rest != null && slot - 4 < _rest.Count && ReferenceEquals(_rest[slot - 4], Unfinished))
            _rest[slot - 4] = value;
        else throw new InvalidDataException("Invalid construction slot.");
    }

    public void End() => _depth--;
}
