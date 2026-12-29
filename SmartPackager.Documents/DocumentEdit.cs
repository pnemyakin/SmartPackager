using System.Buffers;
using System.Buffers.Binary;
using SmartPackager.Compatible;

namespace SmartPackager.Documents;

/// <summary>An isolated overlay. Dispose without Commit discards the changes.
/// A successful commit closes the edit and leaves the original snapshot unchanged.</summary>
public sealed partial class DocumentEdit : IDisposable
{
    private readonly PackDocument document;
    private readonly Dictionary<int, Change> changes = [];
    private bool closed, writing;
    internal EditGraph? Graph { get; private set; }

    internal EditGraph EditStructure()
    {
        EnsureOpen();
        using var data = document.Acquire();
        return Graph ??= new EditGraph(document, this);
    }

    /// <summary>Create an unattached reference of a type already in this schema.</summary>
    public PackNode Create(string name) => EditStructure().Create(name);

    public PackNode Create(int typeIndex) => EditStructure().Create(typeIndex);

    private readonly record struct Change(int Start, int End, byte[] Bytes, bool Variable = false)
    {
        internal long Delta => Bytes.LongLength + (Variable ? 4 : 0) - (End - Start);
    }

    public int Length
    {
        get
        {
            EnsureOpen();
            if (Graph != null)
            {
                using var data = document.Acquire();
                return new GraphPlan(this, data.Bytes).Length;
            }
            long length = document.Length + changes.Values.Sum(c => c.Delta);
            document.Limits.Check(length);
            return (int)length;
        }
    }

    internal DocumentEdit(PackDocument document)
    {
        this.document = document;
        Root = new(document, this, 0, document.Body, document.Length);
    }

    public PackNode Root { get; }

    public PackNode GetObject(int id)
    {
        EnsureOpen();
        return Lookup(id);
    }

    internal PackNode Lookup(int id) => Graph != null ? Graph.Lookup(id) : document.GetObject(id, this);

    internal void EnsureReadable() => ObjectDisposedException.ThrowIf(closed, this);

    internal void EnsureOpen()
    {
        EnsureReadable();
        if (writing) throw new InvalidOperationException("Commit in progress.");
    }

    internal bool TryRead(int start, out ReadOnlySpan<byte> value)
    {
        if (changes.TryGetValue(start, out var change))
        {
            value = change.Bytes;
            return true;
        }
        value = default;
        return false;
    }

    internal void Replace(PackNode node, DocType type, byte[] payload)
    {
        EnsureOpen();
        int start = node.Start + (type.Reference ? 4 : 0);
        changes[node.Start] = new(start, node.End, payload, type.Width < 0);
    }

    // Fields can nest and the edited definition can live anywhere, including in
    // an unvisited field reached via a back-reference. Sum deltas in physical
    // order, then repair every enclosing prefix without following graph edges.
    private (int Length, List<Change> Patches) Plan(ReadOnlySpan<byte> source)
    {
        var patches = changes.Values.OrderBy(c => c.Start).ToList();
        var offsets = new int[patches.Count];
        var sums = new long[patches.Count + 1];
        bool resize = false;
        for (int i = 0; i < patches.Count; i++)
        {
            var patch = patches[i];
            offsets[i] = patch.Start;
            long delta = patch.Delta;
            sums[i + 1] = sums[i] + delta;
            resize |= delta != 0;
        }
        long length = source.Length + sums[^1];
        document.Limits.Check(length);
        if (resize)
        {
            long Before(int offset)
            {
                int index = Array.BinarySearch(offsets, offset);
                return sums[index < 0 ? ~index : index];
            }

            void Field(int start, int end)
            {
                start += document.Body;
                end += document.Body;
                long delta = Before(end) - Before(start);
                if (delta == 0) return;
                var prefix = new byte[4];
                BinaryPrimitives.WriteInt32LittleEndian(prefix, checked((int)(end - start + delta)));
                patches.Add(new(start - 4, start, prefix));
            }

            _ = new DocumentReader(source[document.Body..], document.Types, Field);
            patches.Sort((a, b) => a.Start.CompareTo(b.Start));
        }
        return ((int)length, patches);
    }

    private ref struct Output
    {
        internal Stream? Stream;
        internal IBufferWriter<byte>? Writer;
        internal Span<byte> Buffer;

        internal void Prefix(int length)
        {
            Span<byte> bytes = stackalloc byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(bytes, length);
            Write(bytes);
        }

        internal void Write(scoped ReadOnlySpan<byte> bytes)
        {
            if (Stream == null && Writer == null)
            {
                bytes.CopyTo(Buffer);
                Buffer = Buffer[bytes.Length..];
                return;
            }
            // Stream's default span implementation can rent a buffer as large as
            // the entire request. Bound that cost even for unchanged regions.
            while (!bytes.IsEmpty)
            {
                var chunk = bytes[..Math.Min(bytes.Length, 65536)];
                if (Stream != null) Stream.Write(chunk);
                else Writer!.Write(chunk);
                bytes = bytes[chunk.Length..];
            }
        }
    }

    private int Emit(Output output, GraphPlan? graphPlan = null)
    {
        EnsureOpen();
        using var data = document.Acquire();
        if (Graph != null) graphPlan ??= new GraphPlan(this, data.Bytes);
        var (length, patches) = graphPlan == null ? Plan(data.Bytes) : (graphPlan.Length, null);
        if (output.Stream == null && output.Writer == null &&
            (output.Buffer.Length < length || data.Bytes.Overlaps(output.Buffer)))
            throw new ArgumentException("Expected a separate destination of sufficient size.");
        writing = true;
        try
        {
            if (graphPlan != null)
                return new GraphWriter(this, graphPlan, data.Bytes, output, false).Write();
            int position = 0;
            foreach (var patch in patches!)
            {
                output.Write(data.Bytes[position..patch.Start]);
                if (patch.Variable) output.Prefix(patch.Bytes.Length);
                output.Write(patch.Bytes);
                position = patch.End;
            }
            output.Write(data.Bytes[position..]);
            return length;
        }
        finally { writing = false; }
    }

    private GraphPlan? Prepare()
    {
        EnsureOpen();
        if (Graph == null) return null;
        using var data = document.Acquire();
        return new GraphPlan(this, data.Bytes);
    }

    private byte[] CommitBytes(GraphPlan? plan)
    {
        var bytes = new byte[plan?.Length ?? Length];
        Emit(new() { Buffer = bytes }, plan);
        Dispose();
        return bytes;
    }

    public byte[] Commit() => CommitBytes(Prepare());

    public int Commit(Span<byte> destination)
    {
        int length = Emit(new() { Buffer = destination });
        Dispose();
        return length;
    }

    public void Commit(Stream destination)
    {
        ArgumentNullException.ThrowIfNull(destination);
        Emit(new() { Stream = destination });
        Dispose();
    }

    public void Commit(IBufferWriter<byte> destination)
    {
        ArgumentNullException.ThrowIfNull(destination);
        Emit(new() { Writer = destination });
        Dispose();
    }

    public void Commit(string path)
    {
        EnsureOpen();
        CheckPathCommit();
        DocumentFiles.Replace(path, stream => Emit(new() { Stream = stream }));
        Dispose();
    }

    private void CheckPathCommit()
    {
        if (document.IsRegion)
            throw new InvalidOperationException("Commit a region to a stream or buffer and rebuild the container.");
    }

    public void Dispose()
    {
        if (writing) throw new InvalidOperationException("Commit in progress.");
        closed = true;
        changes.Clear();
        Graph = null;
    }
}
