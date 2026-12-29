using System.Buffers;
using System.IO.Pipelines;
using SmartPackager;
using SmartPackager.Compatible;
using SP.Benchmarks;
using static SmartPackager.Generated.SP_ProbePacks;

[assembly: PackRoot(typeof(SavedGame), "SaveGame", Compatible = true)]
[assembly: PackRoot(typeof(CurrentGame), "NowGame", Compatible = true)]
[assembly: PackRoot(typeof(Chest), "Bag")]
[assembly: PackRoot(typeof(Formats), "NumbersAndTime")]
[assembly: PackRoot(typeof(Updates), "Compact")]
[assembly: PackGroup("Snapshot", typeof(int), typeof(string), typeof(int[]), typeof(int[]), Compatible = true)]
[assembly: PackCodec(typeof(Pointer<>), typeof(PointerCodec<>), 2, -1, PayloadLifetime.Independent)]

[PackContract("game")]
public sealed class SavedGame
{
    [PackField(1)] public int Level;
    public string? Name;
    public Dictionary<string, SavedGame>? Friends;
}

[PackContract("game", 2)]
public sealed class CurrentGame
{
    [PackField(1)] public long Experience;
    [FormerlyNamed("Name")] public string? Title;
    [DefaultWhenMissing(42)] public int Bonus;
    public Dictionary<string, CurrentGame>? Friends;
}

[PackUnion(7, typeof(Coin))]
[PackUnion(12, typeof(Chest))]
public interface IReward { }
public sealed record Coin(decimal Value) : IReward;
public sealed class Chest : IReward
{
    public SortedDictionary<int, List<IReward>>? Children;
    public HashSet<string>? Flags;
    public SortedSet<int>? Ids;
    public Stack<string>? History;
    public Queue<int>? Order;
    public Pointer<int> Slot;
}

public readonly record struct Pointer<T>(T Key);
public static class PointerCodec<T>
{
    public static int Measure(ref MeasureContext c, Pointer<T> value, WireCodec<T> item) => item.Measure(ref c, value.Key);
    public static void Write(ref WireWriter w, Pointer<T> value, WireCodec<T> item) => item.Write(ref w, value.Key);
    public static Pointer<T> Read(ref WireReader r, WireCodec<T> item) => new(item.Read(ref r));
}

public sealed record Formats(DateTimeOffset Stamp, DateOnly Day, TimeOnly Time, Half Value,
    decimal Amount, Int128 Signed, UInt128 Wide, Version Build, Uri Link, KeyValuePair<int, string> Pair,
    Memory<byte> Bytes, ReadOnlyMemory<int> View);

public sealed class Updates
{
    [PackVarInt] public int[]? Ids;
    [PackRange(-50, 50)] public int Temperature;
    [PackZigZag] public long Offset;
    [PackBits] public bool[]? Mask;
}

internal static class Features
{
    private static void Check(bool success)
    {
        if (!success) throw new InvalidDataException("Feature fixture failed.");
    }

    internal static async Task Verify(string? path)
    {
        string[]? fromPeer = path != null && File.Exists(path) ? File.ReadAllLines(path) : null;
        List<string> fixtures = [];
        byte[] Exchange(byte[] bytes)
        {
            string hex = Convert.ToHexString(bytes);
            fixtures.Add(hex);
            if (fromPeer == null) return bytes;
            string line = fromPeer[fixtures.Count - 1];
            Check(hex == line);
            return Convert.FromHexString(line);
        }

        var old = new SavedGame { Name = "Игрок 🌍", Level = -5, Friends = new(StringComparer.OrdinalIgnoreCase) };
        old.Friends.Add("Me", old);
        var fast = SaveGame.Unpack(Exchange(SaveGame.Pack(old)));
        Check(ReferenceEquals(fast, fast.Friends!["me"]));
        var doc = Exchange(SaveGame.Compatible.Pack(old));
        Check(NowGame.Compatible.CheckCompatibility(doc).Status == CompatibilityStatus.CompatibleWithWarnings);
        var now = NowGame.Compatible.Unpack(doc);
        Check(now.Experience == -5 && now.Title == old.Name && now.Bonus == 42 && ReferenceEquals(now, now.Friends!["ME"]));
        var coin = new Coin(2.5m);
        var chest = new Chest
        {
            Flags = new(StringComparer.OrdinalIgnoreCase) { "OK" }, Ids = [4, 3], Slot = new(-18),
            Order = new([3, 5]), History = new(["a", "b"]), Children = new()
        };
        chest.Children.Add(8, [coin, chest, coin]);
        var read = Bag.Unpack(Exchange(Bag.Pack(chest)));
        var children = read.Children![8];
        Check(ReferenceEquals(read, children[1]) && ReferenceEquals(children[0], children[2]) && coin.Equals(children[0]));
        Check(read.Flags!.Contains("ok") && read.Ids!.Min == 3 && read.Order!.Peek() == 3 && read.History!.Peek() == "b" && read.Slot.Key == -18);

        var numbers = new Formats(new(2026,1,1,0,0,0,TimeSpan.FromHours(-4)), new(2000,2,29), new(22,33), (Half)1.25,
            -12.340m, Int128.MinValue, UInt128.MaxValue, new Version(1,2,3), new Uri("node/a", UriKind.Relative),
            new(42, "hello"), new byte[] { 1, 2 }, new[] { -1, 2 });
        var decoded = NumbersAndTime.Unpack(Exchange(NumbersAndTime.Pack(numbers)));
        Check(decoded.Stamp.EqualsExact(numbers.Stamp) && decoded.Day == numbers.Day && decoded.Time == numbers.Time &&
            decoded.Signed == numbers.Signed && decoded.Wide == numbers.Wide && decoded.Amount == numbers.Amount &&
            decoded.Value == numbers.Value && decoded.Build == numbers.Build && decoded.Link == numbers.Link &&
            decoded.Pair.Equals(numbers.Pair) && decoded.Bytes.Span[0] == 1 && decoded.View.Span[1] == 2);

        var encoded = Exchange(Compact.Pack(new Updates
            { Ids = [127,128,999], Offset = long.MinValue, Temperature = -45, Mask = [true, false, true] }));
        var update = Compact.Unpack(encoded);
        Check(update.Offset == long.MinValue && update.Ids![1] == 128 && update.Temperature == -45 && update.Mask![2]);

        int[] data = [1,2];
        Snapshot.Unpack(Exchange(Snapshot.Pack(7, "n", data, data)), out int key, out var text, out var a, out var b);
        Check(key == 7 && text == "n" && ReferenceEquals(a, b));
        var saved = Snapshot.Compatible.Unpack(Exchange(Snapshot.Compatible.Pack((7, "n", data, data))));
        Check(saved.Item1 == 7 && saved.Item2 == "n" && ReferenceEquals(saved.Item3, saved.Item4));
        ArrayBufferWriter<byte> writer = new();
        Compact.WriteFrame(writer, update);
        var input = new ReadOnlySequence<byte>(Exchange(writer.WrittenSpan.ToArray()));
        Check(Compact.TryReadFrame(ref input, out var fromFrame) && input.IsEmpty && fromFrame.Temperature == -45);
        var pipe = new Pipe();
        await Compact.WriteFrameAsync(pipe.Writer, update);
        Check((await Compact.ReadFrameAsync(pipe.Reader)).Offset == long.MinValue);
        await pipe.Writer.CompleteAsync();
        await pipe.Reader.CompleteAsync();

        var previous = new PlayerData { Inventory = data };
        var existing = previous;
        var payload = Player.Pack(new PlayerData { Name = "B", Inventory = [42, 4] });
        Player.UnpackInto(payload, ref existing);
        Check(ReferenceEquals(previous, existing) && ReferenceEquals(data, existing.Inventory) && data[0] == 42);
        if (fromPeer != null) Check(fixtures.SequenceEqual(fromPeer));
        else if (path != null) File.WriteAllLines(path, fixtures);
        Console.WriteLine($"PASS {fixtures.Count} feature fixtures, SPC4 migration, reuse and pipes");
    }
}
