using System.Buffers.Binary;
using System.ComponentModel;

namespace SmartPackager.Compatible;

// The first pass is structural. It never invokes a user codec, constructor, setter
// or converter. A skipped field may contain the first occurrence of an object that
// is still referenced by a retained field. Index it without materializing it.
[EditorBrowsable(EditorBrowsableState.Never)]
public ref struct DocumentReader
{
    internal sealed class Entry(int type, int start)
    {
        internal readonly int Type = type, Start = start;
        internal int End, Resume;
        internal bool Active;
        internal object? Value;
    }

    private readonly ReadOnlySpan<byte> data;
    private readonly DocType[] types;
    private readonly FieldRoute[][] routes;
    private readonly List<Entry> references;
    internal readonly List<Entry> References => references;
    private readonly Action<int, int>? fieldRange;
    private readonly bool indexed;
    private WireReader budget;
    private int position, depth, elements, steps;

    internal DocumentReader(ReadOnlySpan<byte> bytes, DocType[] target, long maxCollectionBytes,
        out CompatibilityReport report, DocumentLimits limits)
    {
        limits.Check(bytes.Length);
        var header = new WireReader(bytes);
        types = DocumentSchema.ReadHeader(ref header, limits);
        data = bytes[header.Position..];
        budget = new WireReader(data, maxCollectionBytes);
        var binding = new DocumentBinding(types, target);
        routes = binding.Routes;
        references = [];
        position = depth = elements = steps = 0;
        Scan(0);
        Finish();
        position = 0;
        report = binding.Bind();
    }

    // The document view reuses the same structural checks, without creating a binding.
    internal DocumentReader(ReadOnlySpan<byte> body, DocType[] schema, Action<int, int>? fieldRange = null)
    {
        types = schema;
        data = body;
        references = [];
        routes = [];
        this.fieldRange = fieldRange;
        Scan(0);
        Finish();
    }

    // Locate one collection element after validation. Reference definitions and
    // length-delimited fields can be skipped without walking their children.
    internal DocumentReader(ReadOnlySpan<byte> body, DocType[] schema, List<Entry> index)
    {
        types = schema;
        data = body;
        references = index;
        routes = [];
        indexed = true;
    }

    internal int EndOf(int source, int start)
    {
        position = start;
        Scan(source);
        return position;
    }

    internal readonly void Finish()
    {
        if (position != data.Length || depth != 0) throw new InvalidDataException("Document length mismatch.");
    }

    private ReadOnlySpan<byte> Take(int size)
    {
        if ((uint)size > (uint)(data.Length - position)) throw new InvalidDataException("Truncated document.");
        var result = data.Slice(position, size);
        position += size;
        return result;
    }

    public int Int() => BinaryPrimitives.ReadInt32LittleEndian(Take(4));
    public byte Tag() => Take(1)[0];
    public ushort Case() => BinaryPrimitives.ReadUInt16LittleEndian(Take(2));
    public void Enter()
    {
        if (++depth > MeasureContext.MaxDepth) throw new InvalidDataException("Excessive document depth.");
    }

    public void Exit() => depth--;

    public static int Product(int count, int dimension)
    {
        if ((uint)dimension > MeasureContext.MaxElements || (long)count * dimension > MeasureContext.MaxElements)
            throw new InvalidDataException("Invalid document dimensions.");
        return count * dimension;
    }

    private void Scan(int source)
    {
        if (++steps > 4 * MeasureContext.MaxElements) throw new InvalidDataException("Excessive document complexity.");
        Enter();
        var type = types[source];
        Entry? entry = null;
        if (type.Reference)
        {
            int id = Int();
            if (id >= 0)
            {
                if (id > references.Count || id != 0 && references[id - 1].Type != source)
                    throw new InvalidDataException("Invalid document reference.");
                Exit();
                return;
            }
            if (indexed)
            {
                if (id < -references.Count || references[-id - 1].Start != position ||
                    references[-id - 1].Type != source) throw new InvalidDataException("Invalid indexed reference.");
                position = references[-id - 1].End;
                Exit();
                return;
            }
            if (references.Count == MeasureContext.MaxReferences || id != -1 - references.Count)
                throw new InvalidDataException("Invalid reference definition.");
            references.Add(entry = new Entry(source, position));
        }
        switch (type.Kind)
        {
            case DocKind.Atom:
            case DocKind.ReferenceAtom:
                Take(type.Width < 0 ? Int() : type.Width);
                break;
            case DocKind.Nullable:
                byte tag = Tag();
                if (tag > 1) throw new InvalidDataException("Invalid presence marker.");
                if (tag != 0) Scan(type.Fields[0].Type);
                break;
            case DocKind.Union:
                ushort arm = Case();
                if (arm == 0) break;
                if (!type.Cases!.TryGetValue(arm, out int child)) throw new InvalidDataException("Unknown case.");
                Scan(child);
                break;
            case DocKind.Class:
            case DocKind.Struct:
                foreach (var f in type.Fields)
                {
                    int length = Int(), start = position;
                    if ((uint)length > (uint)(data.Length - start)) throw new InvalidDataException("Invalid field length.");
                    if (indexed) Take(length);
                    else Scan(f.Type);
                    FinishField(start + length);
                    fieldRange?.Invoke(start, position);
                }
                break;
            default:
                if (type.Indexed && Tag() > 2) throw new InvalidDataException("Unknown comparer.");
                int count = 1;
                int dimensions = type.Kind == DocKind.Array ? type.Width : 1;
                for (int i = 0; i < dimensions; ++i) count = Product(count, Int());
                if (count > MeasureContext.MaxElements - elements)
                    throw new InvalidDataException("Too many collection elements.");
                elements += count;
                if (!type.Map && types[type.Fields[0].Type] is { Kind: DocKind.Atom, Width: >= 0 } atom)
                {
                    long bytes = (long)atom.Width * count;
                    if (bytes > data.Length - position) throw new InvalidDataException("Truncated document array.");
                    Take((int)bytes);
                }
                else
                    for (int i = 0; i < count; ++i)
                        foreach (var f in type.Fields) Scan(f.Type);
                break;
        }
        if (entry != null) entry.End = position;
        Exit();
    }

    public readonly int Child(int source, int index = 0) => types[source].Fields[index].Type;
    public readonly int Alternative(int source, ushort tag) => types[source].Cases![tag];
    public readonly ReadOnlySpan<FieldRoute> Fields(int source) => routes[source];
    public int FieldEnd()
    {
        int length = Int();
        if ((uint)length > (uint)(data.Length - position)) throw new InvalidDataException("Invalid document field.");
        return position + length;
    }
    public void Skip(int end) => Take(end - position);
    public readonly void FinishField(int end)
    {
        if (position != end) throw new InvalidDataException("Field length mismatch.");
    }

    public bool Begin<T>(out T? value, out int slot) where T : class
    {
        int id = Int();
        value = null;
        slot = 0;
        if (id == 0) return false;
        slot = Math.Abs(id) - 1;
        var entry = references[slot];
        if (id < 0) position = entry.End;
        if (entry.Value != null)
        {
            value = entry.Value as T ?? throw new InvalidDataException("Reference type mismatch.");
            return false;
        }
        if (entry.Active) throw new InvalidDataException("Cycle through an unfinished constructor.");
        entry.Active = true;
        entry.Resume = position;
        position = entry.Start;
        return true;
    }

    public readonly void Register(int slot, object value) => references[slot].Value = value;
    public void End(int slot, object value)
    {
        var entry = references[slot];
        FinishField(entry.End);
        entry.Value = value ?? throw new InvalidDataException("Null reference definition.");
        entry.Active = false;
        position = entry.Resume;
    }

    public ReadOnlySpan<byte> Atom(int source, string? numeric = null)
    {
        var type = types[source];
        var bytes = Take(type.Width < 0 ? Int() : type.Width);
        if (numeric != null && numeric != type.Name)
            return ScalarMigration.Widen(bytes, type.Name, numeric);
        return bytes;
    }

    public readonly long RemainingCollectionBytes => budget.RemainingCollectionBytes;
    public void ChargeAtom(long remaining) => budget.Charge(RemainingCollectionBytes - remaining);
    public void Reserve<T>(int count) => budget.ReserveCollection<T>(count, 0);
    public void ChargeStorage<T>(int count) => budget.ChargeStorage<T>(count);
    public void ReserveIndex<T>(int count, bool sorted) => WireCollections.ReserveIndex<T>(ref budget, count, 0, sorted);
}
