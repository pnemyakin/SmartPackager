using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Text;

namespace SmartPackager;

public ref struct WireWriter(Span<byte> buffer)
{
    private Span<byte> _buffer = buffer;
    private MeasureContext _references;
    private readonly int _length = buffer.Length;
    public readonly int Position => _length - _buffer.Length;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<byte> Take(int length)
    {
        var remaining = _buffer;
        if ((uint)length > (uint)remaining.Length) ThrowInsufficientSpace();
        var slice = remaining[..length];
        _buffer = remaining[length..];
        return slice;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowInsufficientSpace() => throw new InvalidDataException("Insufficient output space.");

    public void AssertSize(int expected)
    {
        if (Position != expected) throw new InvalidDataException("Codec size mismatch.");
    }

    public void Int32(int value) => BinaryPrimitives.WriteInt32LittleEndian(Take(4), value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void String(string? value)
    {
        if (value is null) { Int32(-1); return; }
        var header = Take(4);
        int length = value.Length <= Vector128<byte>.Count && _buffer.Length >= value.Length
            ? EncodeShort(value, _buffer) : EncodeGeneral(value, _buffer);
        _buffer = _buffer[length..];
        BinaryPrimitives.WriteInt32LittleEndian(header, length);
    }

    // Keep conversion out of each generated writer without passing the whole
    // cursor by reference. Only an ASCII prefix has a one-to-one mapping
    // between UTF-16 code units and bytes.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int EncodeShort(string value, Span<byte> destination)
    {
        int length = value.Length;
        int chars = Vector128<ushort>.Count;
        // A short ASCII prefix is already encoded when the first non-ASCII
        // code unit is found. Pass the entire remaining suffix to strict UTF-8.
        if (length < chars)
        {
            for (int i = 0; i < length; ++i)
            {
                char c = value[i];
                if (c > 0x7f) return i + EncodeUtf8(value.AsSpan(i), destination[i..]);
                destination[i] = (byte)c;
            }
            return length;
        }

        // For 8..16 code units the first and last vectors cover the whole input.
        // Validate both before narrowing. Overlap writes identical bytes.
        if (Vector128.IsHardwareAccelerated)
        {
            var source = MemoryMarshal.AsBytes(value.AsSpan());
            var first = MemoryMarshal.Read<Vector128<ushort>>(source);
            var last = MemoryMarshal.Read<Vector128<ushort>>(source[^Vector128<byte>.Count..]);
            if (((first | last) & Vector128.Create((ushort)0xff80)) == Vector128<ushort>.Zero)
            {
                var packed = Vector128.Narrow(first, last);
                MemoryMarshal.Write(destination, packed.GetLower());
                MemoryMarshal.Write(destination[(length - chars)..], packed.GetUpper());
                return length;
            }
            return EncodeUtf8(value, destination);
        }

        return EncodeGeneral(value, destination);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int EncodeGeneral(string value, Span<byte> destination)
    {
        if (Ascii.FromUtf16(value, destination, out int prefix) == System.Buffers.OperationStatus.Done)
            return prefix;
        if (!MeasureContext.Utf8.TryGetBytes(value.AsSpan(prefix), destination[prefix..], out int rest))
            ThrowInsufficientSpace();
        return prefix + rest;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int EncodeUtf8(ReadOnlySpan<char> source, Span<byte> destination)
    {
        if (!MeasureContext.Utf8.TryGetBytes(source, destination, out int count))
            ThrowInsufficientSpace();
        return count;
    }

    public void Bytes(scoped ReadOnlySpan<byte> bytes)
    {
        Int32(bytes.Length);
        bytes.CopyTo(Take(bytes.Length));
    }

    public void Reserve(int count) => _references.Reserve(count);

    public bool Begin(object? value)
    {
        int index = _references.Enter(value);
        Take(1)[0] = index < 0 ? (byte)0 : index == 0 ? (byte)1 : (byte)2;
        if (index > 0) Int32(index);
        return index == 0;
    }
    public bool BeginConstructed(object? value)
    {
        if (!Begin(value)) return false;
        _references.MarkPending(value!);
        return true;
    }

    public void EndConstructed(object value) => _references.EndConstructed(value);
    public void End() => _references.End();
}
