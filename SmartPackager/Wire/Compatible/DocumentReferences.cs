using System.Diagnostics.CodeAnalysis;

namespace SmartPackager.Compatible;

public enum ReferenceResolutionError
{
    None,
    InvalidId,
    Missing,
    Skipped,
    TypeMismatch
}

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
    public bool TryResolve<TValue>(int id, [NotNullWhen(true)] out TValue? value) where TValue : class =>
        TryResolve(id, out value, out _);

    /// <summary>A positive number outside this revision is missing. An indexed definition
    /// that the target schema did not materialize is skipped.</summary>
    public bool TryResolve<TValue>(int id, [NotNullWhen(true)] out TValue? value,
        out ReferenceResolutionError error) where TValue : class
    {
        value = null;
        if (id < 1) error = ReferenceResolutionError.InvalidId;
        else if (id > references.Count) error = ReferenceResolutionError.Missing;
        else if (references[id - 1].Value is not { } instance) error = ReferenceResolutionError.Skipped;
        else if (instance is not TValue typed) error = ReferenceResolutionError.TypeMismatch;
        else
        {
            value = typed;
            error = ReferenceResolutionError.None;
            return true;
        }
        return false;
    }

    public TValue Resolve<TValue>(int id) where TValue : class
    {
        if (id < 1 || id > references.Count) throw new ArgumentOutOfRangeException(nameof(id));
        var value = references[id - 1].Value ?? throw new KeyNotFoundException("Skipped object.");
        return value as TValue ?? throw new InvalidCastException("Reference type mismatch.");
    }
}
