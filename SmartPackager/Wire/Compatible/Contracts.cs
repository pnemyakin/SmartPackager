namespace SmartPackager.Compatible;

/// <summary>Stable logical identity and revision for an evolving document type.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, Inherited = false)]
public sealed class PackContractAttribute(string name, int version = 1) : Attribute
{
    public string Name { get; } = name;
    public int Version { get; } = version;
}

/// <summary>A positive, permanent member number. Never reuse a retired number.</summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public sealed class PackFieldAttribute(int id) : Attribute
{
    public int Id { get; } = id;
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true)]
public sealed class FormerlyNamedAttribute(string oldName) : Attribute
{
    public string OldName { get; } = oldName;
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, AllowMultiple = true)]
public sealed class TypeAliasAttribute(string oldFullName) : Attribute
{
    public string OldFullName { get; } = oldFullName;
}

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public sealed class DefaultWhenMissingAttribute(object? value) : Attribute
{
    public object? Value { get; } = value;
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field | AttributeTargets.Property)]
public sealed class CriticalForCompatibilityAttribute : Attribute
{
    /// <summary>Local diagnostic for a missing required value. Never stored in the document.</summary>
    public string? Message { get; set; }
}

/// <summary>Map one former scalar or string via a public static T Convert(TSource) method.</summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true)]
public sealed class PackConvertAttribute(Type fromType, Type converter) : Attribute
{
    public Type FromType { get; } = fromType;
    public Type Converter { get; } = converter;
}

public enum CompatibilityStatus { Compatible, CompatibleWithWarnings, Incompatible }

public enum WarningReason
{
    VersionChanged, TypeRenamed, FieldAdded, FieldRemoved, FieldRenamed, TypeConverted,
    CriticalFieldUnavailable, TypeMismatch, AmbiguousField, UnknownUnionCase, ConflictingReference
}

public sealed record CompatibilityIssue(WarningReason Reason, string Path, string Message);
public sealed record SavedField(int Id, string Name, int TypeIndex, bool Critical);
public sealed record SavedType(string Name, int Version, string Kind, IReadOnlyList<SavedField> Fields, bool Critical);

public sealed class CompatibilityReport
{
    internal CompatibilityReport(SavedType[] schema) => Schema = schema;
    public IReadOnlyList<SavedType> Schema { get; }
    internal readonly List<CompatibilityIssue> Notices = [];
    internal readonly List<CompatibilityIssue> Problems = [];
    public IReadOnlyList<CompatibilityIssue> Warnings => Notices;
    public IReadOnlyList<CompatibilityIssue> Errors => Problems;
    public bool CanUnpack => Problems.Count == 0;
    public CompatibilityStatus Status => !CanUnpack ? CompatibilityStatus.Incompatible :
        Notices.Count > 0 ? CompatibilityStatus.CompatibleWithWarnings : CompatibilityStatus.Compatible;
}

public sealed class IncompatibleDataException(CompatibilityReport report) :
    Exception(string.Join(Environment.NewLine, report.Errors.Select(e => $"{e.Path}: {e.Message}")))
{
    public CompatibilityReport Report { get; } = report;
}
