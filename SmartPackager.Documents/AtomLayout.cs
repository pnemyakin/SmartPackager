namespace SmartPackager.Documents;

/// <summary>One named byte range supplied by the codec author, relative to the atom payload.</summary>
public sealed record AtomPart(string Name, int Offset, int Length);

/// <summary>Optional data-only description. Match the exact SPC4 format name, including any
/// codec version. Does not load or execute the named application codec.</summary>
public sealed class AtomLayout
{
    private readonly Dictionary<string, AtomPart> parts = new(StringComparer.Ordinal);
    public string Format { get; }
    public IReadOnlyCollection<AtomPart> Parts => parts.Values;

    public AtomLayout(string format, params AtomPart[] fields)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(format);
        Format = format;
        foreach (var field in fields)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(field.Name);
            ArgumentOutOfRangeException.ThrowIfNegative(field.Offset);
            ArgumentOutOfRangeException.ThrowIfNegative(field.Length);
            parts.Add(field.Name, field);
        }
    }

    public byte[] Read(PackNode node, string name)
    {
        var atom = node.Resolve();
        if (atom.Type.Name != Format) throw new InvalidOperationException("Atom format mismatch.");
        var part = parts[name];
        return atom.ReadRaw(part.Offset, part.Length);
    }
}
