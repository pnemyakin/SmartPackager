using System.Buffers.Binary;
using System.ComponentModel;

namespace SmartPackager.Compatible;

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class DocumentWriter
{
    private readonly MemoryStream buffer = new();
    private readonly Dictionary<object, int> references = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<object> pending = new(ReferenceEqualityComparer.Instance);
    private readonly int limit;
    private int depth, elements;

    internal DocumentWriter(byte[] schema, int limit)
    {
        this.limit = limit;
        "SPC4"u8.CopyTo(Space(4));
        Int(schema.Length);
        schema.CopyTo(Space(schema.Length));
    }

    internal byte[] Finish() => buffer.ToArray();
    public Span<byte> Space(int count)
    {
        int position = (int)buffer.Length;
        if (count < 0 || count > limit - position) throw new InvalidDataException("Document size limit exceeded.");
        buffer.SetLength(position + count);
        return buffer.GetBuffer().AsSpan(position, count);
    }

    public void Int(int value) => BinaryPrimitives.WriteInt32LittleEndian(Space(4), value);
    public void Tag(int value) => Space(1)[0] = checked((byte)value);
    public void Case(ushort tag) => BinaryPrimitives.WriteUInt16LittleEndian(Space(2), tag);
    public int Field()
    {
        int start = (int)buffer.Length;
        Int(0);
        return start;
    }
    public void FinishField(int start) =>
        BinaryPrimitives.WriteInt32LittleEndian(buffer.GetBuffer().AsSpan(start), checked((int)buffer.Length - start - 4));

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
