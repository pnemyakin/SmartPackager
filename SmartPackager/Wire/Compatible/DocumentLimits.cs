namespace SmartPackager.Compatible;

/// <summary>SPC4 envelope and schema budgets. Independent of Fast and collection storage.</summary>
public sealed record DocumentLimits
{
    internal static readonly DocumentLimits Default = new();
    public int MaxDocumentBytes { get; init; } = 256 << 20;
    public int MaxSchemaBytes { get; init; } = 4 << 20;
    public int MaxTypes { get; init; } = 8192;
    public int MaxFields { get; init; } = 65536;

    internal void Check(long length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(MaxDocumentBytes);
        ArgumentOutOfRangeException.ThrowIfNegative(MaxSchemaBytes);
        ArgumentOutOfRangeException.ThrowIfNegative(MaxTypes);
        ArgumentOutOfRangeException.ThrowIfNegative(MaxFields);
        if (length > MaxDocumentBytes) throw new InvalidDataException("Document size limit exceeded.");
    }
}

public sealed record CompatibleOptions
{
    internal static readonly CompatibleOptions Default = new();
    public DocumentLimits Limits { get; init; } = DocumentLimits.Default;
    /// <summary>Order map keys and set items before assigning reference numbers.</summary>
    public bool Deterministic { get; init; }
}
