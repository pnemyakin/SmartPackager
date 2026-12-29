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
    private readonly Action<DocumentWriter, T> write;
    private readonly DocumentRead<T> read;

    [EditorBrowsable(EditorBrowsableState.Never)]
    public CompatibleCodec(DocType[] types, Action<DocumentWriter, T> write, DocumentRead<T> read)
    {
        this.types = types;
        this.write = write;
        this.read = read;
        schema = DocumentSchema.Encode(types);
    }

    public byte[] Pack(T value, int maxDocumentBytes = DefaultMaxDocumentBytes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxDocumentBytes);
        var writer = new DocumentWriter(schema, maxDocumentBytes);
        write(writer, value);
        return writer.Finish();
    }

    /// <summary>Checks structure and migration rules without materializing any application values.
    /// Atom contents, constructors, comparison and conversion are checked during Unpack.</summary>
    public CompatibilityReport CheckCompatibility(ReadOnlySpan<byte> data, int maxDocumentBytes = DefaultMaxDocumentBytes)
    {
        Limit(data, maxDocumentBytes);
        _ = new DocumentReader(data, types, 0, out var report);
        return report;
    }

    public T Unpack(ReadOnlySpan<byte> data, long maxCollectionBytes = WireReader.DefaultCollectionBytes,
        int maxDocumentBytes = DefaultMaxDocumentBytes)
    {
        Limit(data, maxDocumentBytes);
        var reader = new DocumentReader(data, types, maxCollectionBytes, out var report);
        if (!report.CanUnpack) throw new IncompatibleDataException(report);
        var result = read(ref reader, 0);
        reader.Finish();
        return result;
    }

    private static void Limit(ReadOnlySpan<byte> data, int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(limit);
        if (data.Length > limit) throw new InvalidDataException("Document size limit exceeded.");
    }
}
