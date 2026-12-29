using System.Buffers;
using SmartPackager.Compatible;

namespace SmartPackager.Documents;

/// <summary>Optional cache entry for one definition. The owner must bind it to the exact file revision.</summary>
public readonly record struct PackObjectLocation(int ReferenceId, int TypeIndex, int Offset, int Length, int DocumentLength);

public sealed class PackSchema
{
    internal PackSchema(DocType[] types) =>
        Types = Array.AsReadOnly(types.Select(t => new SavedType(t.Name, t.Version, t.Kind.ToString(),
            Array.AsReadOnly(t.Fields.Select(f => new SavedField(f.Id, f.Name, f.Type, f.Critical)).ToArray()),
            t.Critical)).ToArray());

    public IReadOnlyList<SavedType> Types { get; }
}

/// <summary>A read-only SPC4 snapshot. Open reads the header and schema only.
/// Call Validate to check the entire structure. Instances are not thread safe.</summary>
public sealed partial class PackDocument : IDisposable
{
    private readonly DocumentSource source;
    private List<DocumentReader.Entry>? references;
    internal readonly DocType[] Types;
    internal readonly int Body;
    internal readonly DocumentLimits Limits;
    public PackSchema Schema { get; }
    public PackNode Root { get; }
    public int Length { get; }

    private PackDocument(DocumentSource source, DocumentLimits limits)
    {
        this.source = source;
        Limits = limits;
        try
        {
            using var data = source.Acquire();
            var reader = new WireReader(data.Bytes);
            Types = DocumentSchema.ReadHeader(ref reader, limits);
            Schema = new(Types);
            Body = reader.Position;
            Length = data.Bytes.Length;
            Root = new(this, null, 0, Body, Length);
        }
        catch
        {
            source.Dispose();
            throw;
        }
    }

    /// <summary>Borrows immutable bytes until disposal. Do not reuse the buffer while open.</summary>
    public static PackDocument Open(ReadOnlyMemory<byte> bytes, DocumentLimits? limits = null)
    {
        limits ??= DocumentLimits.Default;
        return new(new DocumentSource(bytes, limits), limits);
    }

    public static PackDocument Open(string path, DocumentLimits? limits = null)
    {
        limits ??= DocumentLimits.Default;
        return new(new DocumentSource(path, limits), limits);
    }

    /// <summary>Map one complete SPC4 payload. All locations are relative to its start.</summary>
    public static PackDocument Open(string path, long offset, long length, DocumentLimits? limits = null)
    {
        limits ??= DocumentLimits.Default;
        return new(new DocumentSource(path, limits, offset, length), limits);
    }

    internal bool IsRegion => source.IsRegion;
    internal DocumentSource.Lease Acquire() => source.Acquire();

    public void Validate()
    {
        using var data = Acquire();
        references ??= new DocumentReader(data.Bytes[Body..], Types).References;
    }

    public int ReferenceCount
    {
        get { Validate(); return references!.Count; }
    }

    internal int EndOf(ReadOnlySpan<byte> data, int type, int start) =>
        Body + new DocumentReader(data[Body..], Types, references!).EndOf(type, start - Body);

    public PackNode GetObject(int id) => GetObject(id, null);

    public PackObjectLocation GetLocation(int id)
    {
        var node = GetObject(id);
        return new(id, node.TypeIndex, node.Start, node.EncodedLength, Length);
    }

    /// <summary>Fast read-only lookup in a caller-versioned cache. Local checks can reject
    /// obvious stale locations but cannot establish that two revisions are identical.</summary>
    public PackNode GetObject(PackObjectLocation location)
    {
        using var data = Acquire();
        var (id, type, offset, length, size) = location;
        if (id is < 1 or > MeasureContext.MaxReferences || size != Length ||
            (uint)type >= (uint)Types.Length || !Types[type].Reference ||
            offset < Body || length < 4 || offset > Length - length ||
            new WireReader(data.Bytes[offset..]).Int32() != -id ||
            references != null && (id > references.Count || GetLocation(id) != location))
            throw new InvalidDataException("Stale or invalid object location.");
        return new(this, null, type, offset, offset + length);
    }

    internal PackNode GetObject(int id, DocumentEdit? edit)
    {
        Validate();
        if (id < 1 || id > references!.Count) throw new ArgumentOutOfRangeException(nameof(id));
        var entry = references[id - 1];
        return new(this, edit, entry.Type, Body + entry.Start - 4, Body + entry.End, edit == null ? 0 : id);
    }

    public DocumentEdit BeginEdit()
    {
        Validate();
        return new(this);
    }

    public void Write(Stream destination)
    {
        using var snapshot = BeginEdit();
        snapshot.Commit(destination);
    }

    public void Write(IBufferWriter<byte> destination)
    {
        using var snapshot = BeginEdit();
        snapshot.Commit(destination);
    }

    public int Write(Span<byte> destination)
    {
        using var snapshot = BeginEdit();
        return snapshot.Commit(destination);
    }

    public void Dispose() => source.Dispose();
}
