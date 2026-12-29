namespace SmartPackager.Compatible;

/// <summary>Reference numbers belong to these exact bytes. Persist selected IDs with your own keys.</summary>
public sealed class PackedDocument
{
    private readonly Dictionary<object, int> references;
    internal PackedDocument(byte[] bytes, Dictionary<object, int> references) =>
        (Bytes, this.references) = (bytes, references);

    public byte[] Bytes { get; }
    public int GetReferenceId(object instance) => references.TryGetValue(instance, out var id)
        ? id : throw new KeyNotFoundException("Instance has no reference in this document.");
}

/// <summary>Only objects materialized by the target schema can be resolved.</summary>
public sealed class UnpackedDocument<T>
{
    private readonly List<DocumentReader.Entry> references;
    internal UnpackedDocument(T root, List<DocumentReader.Entry> references) =>
        (Root, this.references) = (root, references);

    public T Root { get; }
    public TValue Resolve<TValue>(int id) where TValue : class
    {
        if (id < 1 || id > references.Count) throw new ArgumentOutOfRangeException(nameof(id));
        var value = references[id - 1].Value ?? throw new KeyNotFoundException("Skipped object.");
        return value as TValue ?? throw new InvalidCastException("Reference type mismatch.");
    }
}
