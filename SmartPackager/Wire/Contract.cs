using System.ComponentModel;

namespace SmartPackager;

/// <summary>Declare a closed root for this assembly's generated module.</summary>
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class PackRootAttribute(Type type, string name) : Attribute
{
    public Type Type { get; } = type;
    public string Name { get; } = name;
    /// <summary>Also generate a separate, versioned save codec.</summary>
    public bool Compatible { get; set; }
}

/// <summary>Opt in to a specific representation. Version is part of the schema.</summary>
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class PackCodecAttribute(Type type, Type codec, int version,
    int fixedSize = -1, PayloadLifetime lifetime = PayloadLifetime.Unknown) : Attribute
{
    public Type Type { get; } = type;
    public Type Codec { get; } = codec;
    public int Version { get; } = version;
    public int FixedSize { get; } = fixedSize;
    public PayloadLifetime Lifetime { get; } = lifetime;
}

public enum PayloadLifetime { Unknown, Independent, Borrowed, Transferred }

/// <summary>Build-time contract. Consumed by Roslyn, never discovered at runtime.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class PackExportAttribute(Type type, Type module, string name, string schema,
    int fixedSize, PayloadLifetime lifetime) : Attribute
{
    public Type Type { get; } = type;
    public Type Module { get; } = module;
    public string Name { get; } = name;
    public string Schema { get; } = schema;
    public int FixedSize { get; } = fixedSize;
    public PayloadLifetime Lifetime { get; } = lifetime;
}

/// <summary>Only the validated part of the caller's span, with stack-only lifetime.</summary>
public readonly ref struct BorrowedBytes(ReadOnlySpan<byte> span)
{
    public ReadOnlySpan<byte> Span { get; } = span;
}

public abstract class WireCodec<T> where T : allows ref struct
{
    public abstract string Schema { get; }
    public abstract int FixedSize { get; }
    /// <summary>A lower bound for one encoded value, including any reference tag.</summary>
    public virtual int MinimumSize => Math.Max(0, FixedSize);
    public abstract PayloadLifetime Lifetime { get; }
    public abstract int Measure(ref MeasureContext context, T value);
    public abstract void Write(ref WireWriter writer, T value);
    public abstract T Read(scoped ref WireReader reader);

    public virtual int Size(T value)
    {
        if (FixedSize >= 0) return FixedSize;
        MeasureContext context = default;
        return Measure(ref context, value);
    }

    public virtual int Pack(T value, Span<byte> destination)
    {
        var writer = new WireWriter(destination);
        Write(ref writer, value);
        if (FixedSize >= 0) writer.AssertSize(FixedSize);
        return writer.Position;
    }

    public virtual byte[] Pack(T value)
    {
        byte[] destination = GC.AllocateUninitializedArray<byte>(Size(value));
        if (Pack(value, destination) != destination.Length)
            throw new InvalidDataException("Size changed during serialization.");
        return destination;
    }

    /// <summary>Indicates that this generated root can retain model or collection storage.</summary>
    public virtual bool SupportsReuse => false;

    /// <summary>Validate the complete message before changing the destination. Unsupported
    /// graphs use replacement. The caller must exclusively own the destination during the call.</summary>
    public virtual void UnpackInto(ReadOnlySpan<byte> message, ref T destination,
        long maxCollectionBytes = WireReader.DefaultCollectionBytes) =>
        destination = Unpack(message, maxCollectionBytes);

    public virtual T Unpack(ReadOnlySpan<byte> message) => Unpack(message, WireReader.DefaultCollectionBytes);

    public virtual T Unpack(ReadOnlySpan<byte> message, long maxCollectionBytes)
    {
        var reader = new WireReader(message, maxCollectionBytes);
        var value = Read(ref reader);
        reader.Finish();
        return value;
    }
}
