using System.ComponentModel;

namespace SmartPackager.Compatible;

[EditorBrowsable(EditorBrowsableState.Never)]
public delegate T DocumentRead<T>(ref DocumentReader reader, int source);

/// <summary>Self-describing save documents. Independent of ordinary network packets.</summary>
public sealed class CompatibleCodec<T>
{
    public const int DefaultMaxDocumentBytes = 256 << 20;
    private readonly DocType[] types;
    private readonly byte[] schema;
    private readonly long fieldCount;
    private readonly Action<DocumentWriter, T> write;
    private readonly DocumentRead<T> read;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public CompatibleCodec(DocType[] types, Action<DocumentWriter, T> write, DocumentRead<T> read)
    {
        this.types = types;
        this.write = write;
        this.read = read;
        fieldCount = types.Sum(t => (long)t.Fields.Length);
        schema = DocumentSchema.Encode(types);
    }

    private static DocumentLimits Limits(int bytes) => bytes == DefaultMaxDocumentBytes
        ? DocumentLimits.Default : new() { MaxDocumentBytes = bytes };

    private DocumentWriter Encode(T value, DocumentLimits limits, bool deterministic, Stream? output = null)
    {
        limits.Check(0);
        if (schema.Length > limits.MaxSchemaBytes || types.Length > limits.MaxTypes || fieldCount > limits.MaxFields)
            throw new InvalidDataException("Document schema too large.");
        var writer = new DocumentWriter(schema, limits.MaxDocumentBytes, deterministic, output);
        write(writer, value);
        return writer;
    }

    public byte[] Pack(T value, int maxDocumentBytes = DefaultMaxDocumentBytes) =>
        Encode(value, Limits(maxDocumentBytes), false).Finish();

    public byte[] Pack(T value, CompatibleOptions options) =>
        Encode(value, options.Limits, options.Deterministic).Finish();

    /// <summary>Writes from the current position. Leaves the stream open and does not truncate it.</summary>
    public void Write(T value, Stream destination, CompatibleOptions? options = null) =>
        WriteWithReferences(value, destination, options);

    internal Dictionary<object, int> WriteWithReferences(T value, Stream destination, CompatibleOptions? options)
    {
        ArgumentNullException.ThrowIfNull(destination);
        options ??= CompatibleOptions.Default;
        var writer = Encode(value, options.Limits, options.Deterministic, destination);
        writer.Flush();
        return writer.References;
    }

    public PackedDocument PackWithReferences(T value, CompatibleOptions? options = null)
    {
        options ??= CompatibleOptions.Default;
        var writer = Encode(value, options.Limits, options.Deterministic);
        return new(writer.Finish(), writer.References);
    }

    /// <summary>Checks structure and migration rules without materializing any application values.
    /// Atom contents, constructors, comparison and conversion are checked during Unpack.</summary>
    public CompatibilityReport CheckCompatibility(ReadOnlySpan<byte> data, int maxDocumentBytes = DefaultMaxDocumentBytes) =>
        CheckCompatibility(data, Limits(maxDocumentBytes));

    public CompatibilityReport CheckCompatibility(ReadOnlySpan<byte> data, DocumentLimits limits)
    {
        _ = new DocumentReader(data, types, 0, out var report, limits);
        return report;
    }

    public T Unpack(ReadOnlySpan<byte> data, long maxCollectionBytes = WireReader.DefaultCollectionBytes,
        int maxDocumentBytes = DefaultMaxDocumentBytes) =>
        Unpack(data, Limits(maxDocumentBytes), maxCollectionBytes);

    public T Unpack(ReadOnlySpan<byte> data, DocumentLimits limits, long maxCollectionBytes = WireReader.DefaultCollectionBytes) =>
        Decode(data, limits, maxCollectionBytes, out _);

    public UnpackedDocument<T> UnpackWithReferences(ReadOnlySpan<byte> data, DocumentLimits? limits = null,
        long maxCollectionBytes = WireReader.DefaultCollectionBytes)
    {
        T root = Decode(data, limits ?? DocumentLimits.Default, maxCollectionBytes, out var references);
        return new(root, references);
    }

    private T Decode(ReadOnlySpan<byte> data, DocumentLimits limits, long maxCollectionBytes,
        out List<DocumentReader.Entry> references)
    {
        var reader = new DocumentReader(data, types, maxCollectionBytes, out var report, limits);
        if (!report.CanUnpack) throw new IncompatibleDataException(report);
        var result = read(ref reader, 0);
        reader.Finish();
        references = reader.References;
        return result;
    }
}
