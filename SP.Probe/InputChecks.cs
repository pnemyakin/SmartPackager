using System.Buffers.Binary;
using System.Numerics;
using SmartPackager;
using SmartPackager.Automatic;
using static SmartPackager.Generated.SP_ProbePacks;

[assembly: PackRoot(typeof(ProbeValidation.State), "ValidationState", Compatible = true)]

namespace ProbeValidation;

// Deliberately separate from the byte fixtures. Run once on each host.
internal sealed class InputChecks
{
    private readonly Random random = new(0x4187);
    private int rejected;

    private static void Check(bool success, string message)
    {
        if (!success) throw new InvalidDataException(message);
    }

    private void Reject<T>(byte[] src, int length)
    {
        try { Packager.Unpack<T>(src.AsSpan(0, length)); }
        catch (InvalidDataException) { rejected++; return; }
        throw new Exception($"Accepted length {length} for {typeof(T).Name}");
    }

    private byte[] RoundTrip<T>(T value, bool checkLengths)
    {
        var bytes = Packager.Pack(value);
        int start = random.Next(1, 10);
        byte[] buffer = Enumerable.Repeat((byte)0xce, bytes.Length + start + 8).ToArray();
        int n = Packager.Pack(value, buffer.AsSpan(start));
        Check(bytes.Length == n && Packager.Create<T>().Size(value) == n, "Size mismatch");
        Check(buffer.AsSpan(start, n).SequenceEqual(bytes), "Buffer mismatch");
        Check(!buffer.AsSpan(0, start).ContainsAnyExcept((byte)0xce) &&
            !buffer.AsSpan(start + n).ContainsAnyExcept((byte)0xce), "Write outside message");
        var copy = Packager.Unpack<T>(buffer.AsSpan(start, n));
        Check(Packager.Pack(copy).AsSpan().SequenceEqual(bytes), "Re-encoded bytes changed");
        if (checkLengths)
        {
            for (int i = 0; i < bytes.Length; i++) Reject<T>(bytes, i);
            Reject<T>([.. bytes, 0], bytes.Length + 1);
        }
        return bytes;
    }

    private int NextInt() => unchecked((int)random.NextInt64(1L << 32));
    private float NextSingle() => BitConverter.Int32BitsToSingle(NextInt());
    private Vector3 Position() => new(NextSingle(), NextSingle(), NextSingle());
    private static int Bits(float value) => BitConverter.SingleToInt32Bits(value);
    private static bool Exact(Vector3 a, Vector3 b) =>
        Bits(a.X) == Bits(b.X) && Bits(a.Y) == Bits(b.Y) && Bits(a.Z) == Bits(b.Z);

    private void Graph(int i)
    {
        var one = new State("game")
        {
            Health = random.Next(0, 101),
            Nick = new((i % 6) switch
            {
                0 => null, 1 => "", 2 => "\0", 3 => "Уровень 🎲\0 Δ", 4 => "e\u0301",
                _ => new string('A', random.Next(1, 25))
            }),
            Position = Position(),
            Items = Enumerable.Range(0, i % 5).Select(_ => new Item(random.Next(65536))).ToArray(),
            Flags = Enumerable.Range(0, i % 7).Select(x => new Flag(x % 2 == 0)).ToList(),
            Grid = new int[i % 3, (i + 2) % 5]
        };
        for (int row = 0; row < one.Grid.GetLength(0); row++)
            for (int col = 0; col < one.Grid.GetLength(1); col++) one.Grid[row, col] = NextInt();
        var two = i % 2 == 0 ? one : new State("second")
        {
            Health = 10, Items = one.Items, Grid = one.Grid, Flags = one.Flags, Nick = new("二")
        };
        if (i % 3 != 0) one.Next = two;
        if (!ReferenceEquals(one, two)) two.Next = one;
        var graph = new Envelope(one, two, [one, null, two], (one.Items, one.Flags));
        int calls = State.Calls;
        var copy = Packager.Unpack<Envelope>(RoundTrip(graph, true));
        Check(ReferenceEquals(copy.A, copy.B) == (i % 2 == 0), "Pair identity");
        Check(ReferenceEquals(copy.A, copy.Nodes[0]) && ReferenceEquals(copy.B, copy.Nodes[2]) &&
            copy.Nodes[1] == null, "Array identity");
        Check(ReferenceEquals(copy.A.Next, i % 3 == 0 ? null : copy.B) &&
            (ReferenceEquals(copy.A, copy.B) || ReferenceEquals(copy.B.Next, copy.A)), "Cycle");
        Check(ReferenceEquals(copy.A.Items, copy.B.Items) && ReferenceEquals(copy.A.Items, copy.Payload.Item1) &&
            ReferenceEquals(copy.B.Flags, copy.Payload.Item2), "Nested identity");
        Check(ReferenceEquals(copy.A.Grid, copy.B.Grid) && copy.A.Grid.GetLength(0) == one.Grid.GetLength(0) &&
            copy.A.Grid.GetLength(1) == one.Grid.GetLength(1), "Grid size");
        Check(copy.A.Nick == one.Nick && copy.A.Items.SequenceEqual(one.Items) && copy.A.Flags.SequenceEqual(one.Flags),
            "Adapted values");
        Check(copy.A.Local == 0 && copy.B.Local == 0 && Exact(copy.A.Position, one.Position) &&
            copy.A.Health == one.Health, "Skipped fields and scalar data");
        var named = ValidationState.Unpack(ValidationState.Pack(one));
        Check(named.Local == 0 && Exact(named.Position, one.Position) && named.Nick == one.Nick, "Named root");
        var doc = ValidationState.Compatible;
        var saved = doc.Unpack(doc.Pack(one));
        Check(saved.Local == 0 && Exact(saved.Position, one.Position) && saved.Nick == one.Nick &&
            saved.Items.SequenceEqual(one.Items), "Compatible root");
        Check(State.Calls == calls, "Unexpected constructor call");
    }

    private static void ConcurrentUse()
    {
        WireCodec<Message>? first = null;
        Parallel.For(0, 2048, new ParallelOptions { MaxDegreeOfParallelism = 6 }, i =>
        {
            var codec = Packager.Create<Message>();
            var prior = Interlocked.CompareExchange(ref first, codec, null);
            Check(prior == null || ReferenceEquals(prior, codec), "Duplicate cached codec");
            var input = new Message(i, new Item(i), new Flag(i % 2 == 0), i.ToString());
            Check(Packager.Unpack<Message>(Packager.Pack(input)) == input, "Cross-message interference");
        });
    }

    internal void Run(string[] coordinates)
    {
        foreach (string file in coordinates)
        {
            var bytes = File.ReadAllBytes(file);
            var expected = new Vector3(1, -2, 3);
            Check(Packager.Unpack<Vector3>(bytes) == expected &&
                Packager.Pack(expected).AsSpan().SequenceEqual(bytes), "Unity coordinates");
        }
        ConcurrentUse();
        for (int i = 0; i < 4096; i++)
        {
            var point = i switch
            {
                0 => new Vector3(-0.0f, float.NaN, float.PositiveInfinity),
                1 => new Vector3(float.NegativeInfinity, float.Epsilon, float.MinValue),
                _ => Position()
            };
            var data = RoundTrip(point, i < 16);
            Check(data.Length == 12 && BinaryPrimitives.ReadInt32LittleEndian(data) == Bits(point.X) &&
                BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(4)) == Bits(point.Y) &&
                BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(8)) == Bits(point.Z), "Vector bits");
        }
        for (int i = 0; i < 256; i++)
        {
            if (i <= 100) Check(Packager.Unpack<Health>([(byte)i]).Value == i, "Range");
            else Reject<Health>([(byte)i], 1);
            if (i <= 1) Check(Packager.Unpack<Flag>([(byte)i]).Value == (i == 1), "Boolean");
            else Reject<Flag>([(byte)i], 1);
        }
        for (int i = 0; i < 128; i++) Graph(i);
        Console.WriteLine($"PASS 2048 parallel calls, 4096 vectors, {coordinates.Length} Unity files, 128 graphs, {rejected} rejected inputs");
    }
}

internal readonly record struct Item(int Id);
internal readonly record struct Flag(bool Value);
internal readonly record struct Label(string? Value);
internal sealed record Message(int Id, Item Slot, Flag Ready, string Text);
internal struct Health { [PackRange(0, 100)] public int Value; }

[PackAs<Item, ushort>]
internal static class ItemAdapter
{
    public static ushort ToWire(Item v) => checked((ushort)v.Id);
    public static Item FromWire(ushort id) => new(id);
}

[PackAs<Flag, bool>]
internal static class FlagAdapter
{
    public static bool ToWire(Flag v) => v.Value;
    public static Flag FromWire(bool v) => new(v);
}

[PackAs<Label, string>]
internal static class LabelAdapter
{
    public static string? ToWire(Label v) => v.Value;
    public static Label FromWire(string? v) => new(v);
}

[PackWithoutConstructor]
internal sealed class State
{
    public static int Calls;
    [NotPack] public int Local = 99;
    public Vector3 Position;
    [PackRange(0, 100)] public int Health;
    public State? Next;
    public Label Nick;
    public Item[] Items = [];
    public List<Flag> Flags = [];
    public int[,] Grid = new int[0, 0];
    public State(string context) { Local = context.Length; Calls++; }
}

internal sealed record Envelope(State A, State B, State?[] Nodes, (Item[], List<Flag>) Payload);
