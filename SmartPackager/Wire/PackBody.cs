namespace SmartPackager;

/// <summary>
/// Declare a static codec for the contents of a concrete class. The generator
/// handles nulls, reference identity and nesting. Implement Measure(ref MeasureContext, T),
/// Write(ref WireWriter, T) and either void Read(ref WireReader, T) to fill an instance
/// or T Read(ref WireReader) to construct one. All three methods may take the same
/// trailing WireCodec&lt;TChild&gt; parameters. With a fixedSize in bytes (excluding
/// the reference tag), omit Measure. Increment version when the body format changes.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class PackBodyAttribute<T>(int version = 1, int fixedSize = -1, PayloadLifetime lifetime = PayloadLifetime.Unknown) : Attribute
    where T : class
{
    public int Version { get; } = version;
    /// <summary>Bytes for a new instance's contents, or -1 for a measured body.</summary>
    public int FixedSize { get; } = fixedSize;
    public PayloadLifetime Lifetime { get; } = lifetime;
}
