using Item = System.Collections.Generic.KeyValuePair<SmartPackager.Documents.PackNode, SmartPackager.Documents.PackNode>;

namespace SmartPackager.Documents;

// Keep consecutive runs in the original snapshot. A move in a million-element
// array splits at most three runs and retains the original slot of the item.
internal sealed class EditedCollection
{
    internal readonly record struct Run(int Offset, int Count, Item Added = default);
    private readonly PackNode source;
    private readonly List<Run> runs = [];
    internal IReadOnlyList<Run> Runs => runs;
    internal int Count { get; private set; }

    internal EditedCollection(PackNode source)
    {
        this.source = source;
        var (offset, count) = source.Collection();
        if (count != 0) runs.Add(new(offset, count));
        Count = count;
    }

    private (int Run, int Index) Locate(int index)
    {
        if (index == Count) return (runs.Count, 0);
        for (int i = 0; i < runs.Count; i++)
        {
            if (index < runs[i].Count) return (i, index);
            index -= runs[i].Count;
        }
        throw new ArgumentOutOfRangeException(nameof(index));
    }

    internal Item At(int index)
    {
        var (position, within) = Locate(index);
        var run = runs[position];
        if (run.Offset < 0) return run.Added;
        int offset = source.Advance(run.Offset, within);
        return source.NextItem(ref offset);
    }

    internal IEnumerable<Item> Items()
    {
        foreach (var run in runs)
        {
            int offset = run.Offset;
            if (offset < 0) yield return run.Added;
            else for (int i = 0; i < run.Count; i++) yield return source.NextItem(ref offset);
        }
    }

    private int Split(int index)
    {
        var (position, within) = Locate(index);
        if (within == 0) return position;
        var run = runs[position];
        int offset = source.Advance(run.Offset, within);
        runs[position] = new(run.Offset, within);
        runs.Insert(position + 1, new(offset, run.Count - within));
        return position + 1;
    }

    internal void Insert(int index, Item entry)
    {
        runs.Insert(Split(index), new(-1, 1, entry));
        Count++;
    }

    internal void RemoveAt(int index)
    {
        int position = Split(index);
        var run = runs[position];
        if (run.Count == 1) runs.RemoveAt(position);
        else runs[position] = new(source.Advance(run.Offset, 1), run.Count - 1);
        Count--;
    }

    internal void Move(int from, int to)
    {
        var item = At(from);
        RemoveAt(from);
        Insert(to, item);
    }
}
