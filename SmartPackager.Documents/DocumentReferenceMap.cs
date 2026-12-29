namespace SmartPackager.Documents;

/// <summary>Maps snapshot and edit-local IDs to one committed revision.
/// An unreachable object has no mapping, even if its old number was reused.</summary>
public sealed class DocumentReferenceMap
{
    private readonly Dictionary<int, int>? numbers;
    private readonly int originalCount, knownCount;

    internal DocumentReferenceMap(int originalCount, int knownCount, Dictionary<int, int>? numbers)
    {
        this.originalCount = originalCount;
        this.knownCount = knownCount;
        this.numbers = numbers;
    }

    public int ReferenceCount => numbers?.Count ?? originalCount;

    public bool TryRemap(int id, out int newId)
    {
        if (numbers != null) return numbers.TryGetValue(id, out newId);
        newId = id > 0 && id <= originalCount ? id : 0;
        return newId != 0;
    }

    public int Remap(int id)
    {
        if (id < 1 || id > knownCount) throw new ArgumentOutOfRangeException(nameof(id));
        if (!TryRemap(id, out int result))
            throw new KeyNotFoundException($"Object {id} is no longer reachable.");
        return result;
    }

    /// <summary>Translate an export table from the original revision. Unknown
    /// IDs cannot accidentally bind to objects created during this edit.</summary>
    public Dictionary<TKey, int> Remap<TKey>(IReadOnlyDictionary<TKey, int> exports) where TKey : notnull
    {
        ArgumentNullException.ThrowIfNull(exports);
        var result = new Dictionary<TKey, int>(exports.Count, (exports as Dictionary<TKey, int>)?.Comparer);
        foreach (var (key, id) in exports)
        {
            if (id < 1 || id > originalCount) throw new ArgumentOutOfRangeException(nameof(exports),
                $"Export refers to unknown source ID {id}.");
            result.Add(key, Remap(id));
        }
        return result;
    }
}

public sealed partial class DocumentEdit
{
    private DocumentReferenceMap References(GraphPlan? plan)
    {
        int count = document.ReferenceCount;
        return new(count, Graph?.ReferenceCount ?? count, plan?.Ids);
    }

    public byte[] CommitWithReferences(out DocumentReferenceMap references)
    {
        var plan = Prepare();
        references = References(plan);
        return CommitBytes(plan);
    }

    public DocumentReferenceMap CommitWithReferences(Stream destination)
    {
        ArgumentNullException.ThrowIfNull(destination);
        return CommitReferences(destination, null, null);
    }

    public DocumentReferenceMap CommitWithReferences(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        return CommitReferences(null, path, null);
    }

    /// <summary>Fail before writing if any source export was removed.</summary>
    public Dictionary<TKey, int> CommitWithReferences<TKey>(Stream destination,
        IReadOnlyDictionary<TKey, int> exports) where TKey : notnull
    {
        ArgumentNullException.ThrowIfNull(destination);
        Dictionary<TKey, int>? result = null;
        CommitReferences(destination, null, map => result = map.Remap(exports));
        return result!;
    }

    public Dictionary<TKey, int> CommitWithReferences<TKey>(string path,
        IReadOnlyDictionary<TKey, int> exports) where TKey : notnull
    {
        ArgumentNullException.ThrowIfNull(path);
        Dictionary<TKey, int>? result = null;
        CommitReferences(null, path, map => result = map.Remap(exports));
        return result!;
    }

    private DocumentReferenceMap CommitReferences(Stream? destination, string? path,
        Action<DocumentReferenceMap>? check)
    {
        EnsureOpen();
        if (path != null) CheckPathCommit();
        var plan = Prepare();
        var map = References(plan);
        writing = true;
        try { check?.Invoke(map); }
        finally { writing = false; }
        if (path != null) DocumentFiles.Replace(path, stream => Emit(new() { Stream = stream }, plan));
        else Emit(new() { Stream = destination }, plan);
        Dispose();
        return map;
    }
}
