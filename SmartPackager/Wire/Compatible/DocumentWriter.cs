using System.Buffers.Binary;
using System.ComponentModel;

namespace SmartPackager.Compatible;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class DocumentWriter
{
    private readonly MemoryStream buffer = new();
    private readonly Dictionary<object, int> references = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<object> pending = new(ReferenceEqualityComparer.Instance);
    internal Dictionary<object, int> References => references;
    private readonly Stream? output;
    private readonly long origin;
    private readonly bool deterministic;
    private int flushed;
    private readonly int limit;
    private int depth, elements;

    internal DocumentWriter(byte[] schema, int limit, bool deterministic, Stream? output)
    {
        this.limit = limit;
        this.deterministic = deterministic;
        this.output = output;
        if (output != null)
        {
            if (!output.CanSeek || !output.CanWrite) throw new ArgumentException("Expected a writable seekable stream.", nameof(output));
            origin = output.Position;
        }
        "SPC4"u8.CopyTo(Space(4));
        Int(schema.Length);
        schema.CopyTo(Space(schema.Length));
    }

    internal byte[] Finish() => buffer.ToArray();
    internal void Flush()
    {
        output!.Write(buffer.GetBuffer().AsSpan(0, (int)buffer.Length));
        flushed += (int)buffer.Length;
        buffer.SetLength(0);
    }

    public Span<byte> Space(int count)
    {
        if (count < 0 || count > limit - flushed - buffer.Length) throw new InvalidDataException("Document size limit exceeded.");
        if (output != null && buffer.Length + count > 65536 && buffer.Length > 0) Flush();
        int position = (int)buffer.Length;
        buffer.SetLength(position + count);
        return buffer.GetBuffer().AsSpan(position, count);
    }

    public void Int(int value) => BinaryPrimitives.WriteInt32LittleEndian(Space(4), value);
    public void Tag(int value) => Space(1)[0] = checked((byte)value);
    public void Case(ushort tag) => BinaryPrimitives.WriteUInt16LittleEndian(Space(2), tag);
    public int Field()
    {
        int start = flushed + (int)buffer.Length;
        Int(0);
        return start;
    }
    public void FinishField(int start)
    {
        int length = flushed + (int)buffer.Length - start - 4;
        if (start >= flushed)
        {
            BinaryPrimitives.WriteInt32LittleEndian(buffer.GetBuffer().AsSpan(start - flushed), length);
            return;
        }
        Span<byte> prefix = stackalloc byte[4];
        BinaryPrimitives.WriteInt32LittleEndian(prefix, length);
        output!.Position = origin + start;
        output.Write(prefix);
        output.Position = origin + flushed;
    }

    public IEnumerable<KeyValuePair<K, V>> MapItems<K, V>(IEnumerable<KeyValuePair<K, V>> items) =>
        deterministic ? items.OrderBy(pair => pair.Key, StableOrder<K>()) : items;

    public IEnumerable<T> SetItems<T>(IEnumerable<T> items) =>
        deterministic ? items.Order(StableOrder<T>()) : items;

    private static IComparer<T> StableOrder<T>()
    {
        var t = typeof(T);
        if (t == typeof(string)) return (IComparer<T>)(object)StringComparer.Ordinal;
        if (t.IsPrimitive || t.IsEnum || t == typeof(decimal) || t == typeof(Guid) ||
            t == typeof(DateOnly) || t == typeof(TimeOnly) || t == typeof(DateTime) ||
            t == typeof(DateTimeOffset) || t == typeof(TimeSpan) || t == typeof(Half) ||
            t == typeof(Int128) || t == typeof(UInt128)) return Comparer<T>.Default;
        throw new NotSupportedException($"No deterministic key order for {t}.");
    }

    public void Enter()
    {
        if (++depth > MeasureContext.MaxDepth) throw new InvalidDataException("Excessive document depth.");
    }

    public void Exit() => depth--;

    public bool Begin<T>(T? value, bool constructed) where T : class
    {
        if (value is null) { Int(0); return false; }
        if (value.GetType() != typeof(T)) throw new InvalidDataException("Unexpected document subtype.");
        if (references.TryGetValue(value, out int prior))
        {
            if (pending.Contains(value)) throw new InvalidDataException("Cycle through an unfinished constructor.");
            Int(prior);
            return false;
        }
        if (references.Count == MeasureContext.MaxReferences) throw new InvalidDataException("Reference limit exceeded.");
        int id = references.Count + 1;
        references.Add(value, id);
        if (constructed) pending.Add(value);
        Int(-id);
        return true;
    }

    public void Complete(object value) => pending.Remove(value);

    public void Reserve(int count)
    {
        if (count < 0 || count > MeasureContext.MaxElements - elements)
            throw new InvalidDataException("Invalid document collection length.");
        elements += count;
    }
}
