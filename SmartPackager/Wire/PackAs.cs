namespace SmartPackager;

/// <summary>Convert a value to an existing wire scalar, with the reverse conversion on read.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class PackAsAttribute<T, TWire>(int version = 1) : Attribute
{
    public int Version { get; } = version;
}
