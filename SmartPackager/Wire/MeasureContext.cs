using System.Text;

namespace SmartPackager;

/// <summary>One identity map per operation. Common small graphs stay allocation free.</summary>
public struct MeasureContext
{
    internal static readonly UTF8Encoding Utf8 = new(false, true);
    private object? _first, _second, _third;
    private Dictionary<object, int>? _rest;
    private int _elements;
    private short _depth;
    private byte _pending;
    public const int MaxDepth = 128;
    public const int MaxReferences = 1 << 20;
    public const int MaxElements = 1 << 24;

    public static int StringSize(string? value) =>
        value is null ? 4 : checked(4 + (Ascii.IsValid(value) ? value.Length : Utf8.GetByteCount(value)));

    // The first three slots are inline. A pending bit (or a negative dictionary
    // entry for later slots) prevents a factory from consuming an unfinished object.
    // No second table is needed, and only completed positive indices reach the wire.
    private int Existing(int slot)
    {
        if ((_pending & (1 << slot)) != 0)
            throw new InvalidDataException("A constructor cannot consume an unfinished instance.");
        return slot;
    }

    // -1 null, 0 first occurrence, positive values are one-based back references.
    internal int Enter(object? value)
    {
        if (value is null) return -1;
        if (ReferenceEquals(value, _first)) return Existing(1);
        if (ReferenceEquals(value, _second)) return Existing(2);
        if (ReferenceEquals(value, _third)) return Existing(3);
        if (_first is null) _first = value;
        else if (_second is null) _second = value;
        else if (_third is null) _third = value;
        else
        {
            _rest ??= new(ReferenceEqualityComparer.Instance);
            if (_rest.TryGetValue(value, out int index))
            {
                if (index < 0) throw new InvalidDataException("A constructor cannot consume an unfinished instance.");
                return index;
            }
            if (_rest.Count >= MaxReferences - 3) throw new InvalidDataException("Reference limit exceeded.");
            _rest.Add(value, _rest.Count + 4);
        }
        if (++_depth > MaxDepth) throw new InvalidDataException("Object nesting limit exceeded.");
        return 0;
    }

    public bool Begin(object? value, out int size)
    {
        int index = Enter(value);
        size = index > 0 ? 5 : 1;
        return index == 0;
    }

    public void End() => _depth--;

    private readonly int InlineSlot(object value) =>
        ReferenceEquals(value, _first) ? 1 : ReferenceEquals(value, _second) ? 2 : ReferenceEquals(value, _third) ? 3 : 0;

    // Called immediately after Enter has appended the new instance.
    internal void MarkPending(object value)
    {
        int slot = InlineSlot(value);
        if (slot != 0) _pending |= (byte)(1 << slot);
        else _rest![value] = -(_rest.Count + 3);
    }

    public bool BeginConstructed(object? value, out int size)
    {
        if (!Begin(value, out size)) return false;
        MarkPending(value!);
        return true;
    }

    public void EndConstructed(object value)
    {
        int slot = InlineSlot(value);
        if (slot != 0 && (_pending & (1 << slot)) != 0) _pending ^= (byte)(1 << slot);
        else if (_rest != null && _rest.TryGetValue(value, out int index) && index < 0) _rest[value] = -index;
        else throw new InvalidDataException("Invalid constructor scope.");
        End();
    }

    public void Reserve(int count)
    {
        if ((uint)count > MaxElements - _elements)
            throw new InvalidDataException("Too many collection elements in one message.");
        _elements += count;
    }

    public static void CheckLength(int count)
    {
        if ((uint)count > MaxElements) throw new InvalidDataException("Invalid collection length.");
    }
}
