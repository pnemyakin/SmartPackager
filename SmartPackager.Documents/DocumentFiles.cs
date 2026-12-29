using SmartPackager.Compatible;

namespace SmartPackager.Documents;

public static class DocumentFiles
{
    /// <summary>Save via a temporary file in the same directory, then replace the destination.</summary>
    public static void Save<T>(this CompatibleCodec<T> codec, string path, T value, CompatibleOptions? options = null) =>
        Replace(path, stream => codec.Write(value, stream, options));

    /// <summary>Save and return only the selected reference numbers. An unreachable export
    /// fails before the destination is replaced. Keep the table with the saved revision.</summary>
    public static Dictionary<TKey, int> SaveWithReferences<T, TKey, TValue>(this CompatibleCodec<T> codec,
        string path, T value, IReadOnlyDictionary<TKey, TValue> exports, CompatibleOptions? options = null)
        where TKey : notnull where TValue : class
    {
        ArgumentNullException.ThrowIfNull(exports);
        Dictionary<TKey, int>? ids = null;
        Replace(path, stream => ids = codec.WriteWithReferences(stream, value, exports, options));
        return ids!;
    }

    /// <summary>Write a payload at the current position. The caller owns the stream
    /// and must discard the output if an export was unreachable.</summary>
    public static Dictionary<TKey, int> WriteWithReferences<T, TKey, TValue>(this CompatibleCodec<T> codec,
        Stream destination, T value, IReadOnlyDictionary<TKey, TValue> exports, CompatibleOptions? options = null)
        where TKey : notnull where TValue : class
    {
        ArgumentNullException.ThrowIfNull(exports);
        var references = codec.WriteWithReferences(value, destination, options);
        var ids = new Dictionary<TKey, int>(exports.Count, (exports as Dictionary<TKey, TValue>)?.Comparer);
        foreach (var (key, instance) in exports)
        {
            if (instance == null || !references.TryGetValue(instance, out int id))
                throw new KeyNotFoundException("Exported instance has no reference in this document.");
            ids.Add(key, id);
        }
        return ids;
    }

    public static T Load<T>(this CompatibleCodec<T> codec, string path, DocumentLimits? limits = null,
        long maxCollectionBytes = WireReader.DefaultCollectionBytes)
    {
        limits ??= DocumentLimits.Default;
        using var source = new DocumentSource(path, limits);
        using var data = source.Acquire();
        return codec.Unpack(data.Bytes, limits, maxCollectionBytes);
    }

    public static UnpackedDocument<T> LoadWithReferences<T>(this CompatibleCodec<T> codec,
        string path, DocumentLimits? limits = null, long maxCollectionBytes = WireReader.DefaultCollectionBytes)
    {
        limits ??= DocumentLimits.Default;
        using var source = new DocumentSource(path, limits);
        using var data = source.Acquire();
        return codec.UnpackWithReferences(data.Bytes, limits, maxCollectionBytes);
    }

    public static T Load<T>(this CompatibleCodec<T> codec, string path, long offset, long length,
        DocumentLimits? limits = null, long maxCollectionBytes = WireReader.DefaultCollectionBytes)
    {
        limits ??= DocumentLimits.Default;
        using var source = new DocumentSource(path, limits, offset, length);
        using var data = source.Acquire();
        return codec.Unpack(data.Bytes, limits, maxCollectionBytes);
    }

    public static UnpackedDocument<T> LoadWithReferences<T>(this CompatibleCodec<T> codec,
        string path, long offset, long length, DocumentLimits? limits = null,
        long maxCollectionBytes = WireReader.DefaultCollectionBytes)
    {
        limits ??= DocumentLimits.Default;
        using var source = new DocumentSource(path, limits, offset, length);
        using var data = source.Acquire();
        return codec.UnpackWithReferences(data.Bytes, limits, maxCollectionBytes);
    }

    internal static void Replace(string path, Action<Stream> write)
    {
        string target = Path.GetFullPath(path);
        string temporary = Path.Combine(Path.GetDirectoryName(target)!, Path.GetRandomFileName());
        var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        try
        {
            using (file)
            {
                write(file);
                file.Flush(true);
            }
            File.Move(temporary, target, true);
        }
        catch
        {
            File.Delete(temporary);
            throw;
        }
    }
}
