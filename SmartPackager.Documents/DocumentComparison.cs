using SmartPackager.Compatible;

namespace SmartPackager.Documents;

public enum DifferenceKind { Schema, Type, Added, Removed, Reference, Case, Collection, Value }

public sealed record DocumentDifference(string Path, DifferenceKind Kind, PackNode? Before, PackNode? After);

public sealed partial class PackDocument
{
    /// <summary>Compare stored structure in wire order. Aliases compare by ID and are never followed.
    /// Differences refer to the open snapshots and can be enumerated lazily.</summary>
    public IEnumerable<DocumentDifference> Compare(PackDocument other)
    {
        Validate();
        other.Validate();
        bool sameSchema = EqualRange(0, Body, other, 0, other.Body);
        if (!sameSchema) yield return new("$", DifferenceKind.Schema, Root, other.Root);
        foreach (var difference in Visit(Root, other.Root, "$")) yield return difference;

        IEnumerable<DocumentDifference> Visit(PackNode a, PackNode b, string path)
        {
            if (sameSchema && a.TypeIndex == b.TypeIndex && EqualRange(a.Start, a.End, other, b.Start, b.End))
                yield break;
            if (a.Kind != b.Kind || a.Type.Name != b.Type.Name || a.Descriptor.Width != b.Descriptor.Width)
            {
                yield return new(path, DifferenceKind.Type, a, b);
                yield break;
            }
            int marker = a.Marker;
            if (marker != b.Marker)
            {
                yield return new(path, a.Descriptor.Reference ? DifferenceKind.Reference : DifferenceKind.Case, a, b);
                yield break;
            }
            if (marker == 0 || a.IsReference) yield break;
            switch (a.Kind)
            {
                case DocKind.Atom:
                case DocKind.ReferenceAtom:
                    if (!EqualRange(a.Start, a.End, other, b.Start, b.End))
                        yield return new(path, DifferenceKind.Value, a, b);
                    break;
                case DocKind.Nullable:
                case DocKind.Union:
                    foreach (var d in Visit(a.Unwrap(marker), b.Unwrap(marker), path)) yield return d;
                    break;
                case DocKind.Class:
                case DocKind.Struct:
                    var right = b.Fields.ToDictionary();
                    foreach (var (name, field) in a.Fields)
                    {
                        if (right.Remove(name, out var match))
                        {
                            foreach (var d in Visit(field, match, path + "." + name)) yield return d;
                        }
                        else yield return new(path + "." + name, DifferenceKind.Removed, field, null);
                    }
                    foreach (var (name, field) in right)
                        yield return new(path + "." + name, DifferenceKind.Added, null, field);
                    break;
                default:
                    var (leftStart, leftCount) = a.Collection();
                    var (rightStart, rightCount) = b.Collection();
                    if (!EqualRange(a.Start, leftStart, other, b.Start, rightStart))
                        yield return new(path, DifferenceKind.Collection, a, b);
                    int index = 0;
                    if (sameSchema && !a.Descriptor.Map &&
                        Types[a.Descriptor.Fields[0].Type] is { Kind: DocKind.Atom, Width: >= 0 } atom)
                    {
                        if (atom.Width == 0) break;
                        int count = Math.Min(leftCount, rightCount);
                        while (index < count)
                        {
                            int offset = index * atom.Width;
                            int remaining = (count - index) * atom.Width;
                            index += CommonBytes(leftStart + offset, other, rightStart + offset, remaining) / atom.Width;
                            if (index == count) break;
                            yield return new($"{path}[{index}]", DifferenceKind.Value, a[index], b[index]);
                            index++;
                        }
                        break;
                    }
                    foreach (var (x, y) in a.Items().Zip(b.Items()))
                    {
                        if (a.Descriptor.Map)
                            foreach (var d in Visit(x.Key, y.Key, $"{path}[{index}].Key")) yield return d;
                        if (!sameSchema || !EqualRange(x.Value.Start, x.Value.End, other, y.Value.Start, y.Value.End))
                            foreach (var d in Visit(x.Value, y.Value, $"{path}[{index}]")) yield return d;
                        index++;
                    }
                    break;
            }
        }
    }

    private int CommonBytes(int start, PackDocument other, int otherStart, int length)
    {
        using var a = Acquire();
        using var b = other.Acquire();
        return a.Bytes.Slice(start, length).CommonPrefixLength(b.Bytes.Slice(otherStart, length));
    }

    private bool EqualRange(int start, int end, PackDocument other, int otherStart, int otherEnd)
    {
        if (end - start != otherEnd - otherStart) return false;
        using var a = Acquire();
        using var b = other.Acquire();
        return a.Bytes[start..end].SequenceEqual(b.Bytes[otherStart..otherEnd]);
    }
}
