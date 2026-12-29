using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SmartPackager;
using SP.Benchmarks;
using static SmartPackager.Generated.SP_Measure_PlayerPacks;
using static SP.Measurement.Timing;

[assembly: PackRoot(typeof(PlayerData), "Player")]
[assembly: PackRoot(typeof(string), "Name")]
[assembly: PackRoot(typeof(int[]), "Slots")]

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var values = Enumerable.Range(100, 50).ToArray();
const string name = "Player_One";
PlayerData Create(string? text, int[]? items) => new()
{
    Id = 1, Name = text, Health = 100, Position = new() { X = 10, Z = -5 }, Inventory = items
};
var player = Create(name, values);
#if !PREVIOUS_GENERATOR
if (args is ["--mixed"])
{
    Header();
    // Fresh process, before any explicit codec access. Include first-call JIT
    // compilation in the measured interval by crossing a non-inlined boundary.
    _ = System.Diagnostics.Stopwatch.GetTimestamp();
    long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
    long started = System.Diagnostics.Stopwatch.GetTimestamp();
    var first = RoundTrip(player);
    long elapsed = System.Diagnostics.Stopwatch.GetTimestamp() - started;
    long allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
    if (first.Id != player.Id || first.Health != player.Health || first.Name != name ||
        !first.Inventory.AsSpan().SequenceEqual(values) || !first.Position.Equals(player.Position))
        throw new InvalidDataException("First round trip");
    double ns = elapsed * (1_000_000_000d / System.Diagnostics.Stopwatch.Frequency);
    Console.WriteLine($"PlayerData,first-roundtrip-api,240,{ns:F3},{allocatedBytes},1,{ns:F3},{ns:F3}");
    Mixed(includeApi: true);
    return;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static PlayerData RoundTrip(PlayerData value)
    {
        var packed = Packager.Pack(value);
        if (packed.Length != 240) throw new InvalidDataException("Player size");
        return Packager.Unpack<PlayerData>(packed);
    }
}
#endif
var codec = Player;
byte[] payload = codec.Pack(player);
if (payload.Length != 240) throw new InvalidDataException();
Header();
Sample("Harness", "empty", 0, [MethodImpl(MethodImplOptions.NoInlining)] static () => { });
int n = 0;
Sample("PlayerData", "size", payload.Length, () => n = codec.Size(player));
if (n != payload.Length) throw new InvalidDataException();
// Same typed call site for the different field combinations.
WriteCase("full", player);
WriteCase("no-name", Create(null, values));
WriteCase("no-inventory", Create(name, null));
WriteCase("both-null", Create(null, null));
WriteCase("utf8", Create("Игрок", values)); // same ten encoded bytes
var target = new byte[payload.Length];
Sample("PlayerData", "measure-write", payload.Length, () => n = Frame(player, target));
Check(target, payload, n);
byte[] allocated = null!;
Sample("PlayerData", "pack-new", payload.Length, () => allocated = codec.Pack(player));
Check(allocated, payload, allocated.Length);
PlayerData decoded = null!;
Sample("PlayerData", "read", payload.Length, () => decoded = codec.Unpack(payload));
Check(codec.Pack(decoded), payload, payload.Length);

var text = Name;
string playerName = player.Name!;
var utf = text.Pack(playerName);
if (!Encoding.UTF8.GetBytes(playerName).AsSpan().SequenceEqual(utf.AsSpan(4))) throw new InvalidDataException();
var textBuffer = new byte[utf.Length];
Sample("Name", "size", utf.Length, () => n = text.Size(playerName));
if (n != utf.Length) throw new InvalidDataException();
Sample("Name", "write", utf.Length, () => n = text.Pack(playerName, textBuffer));
Check(textBuffer, utf, n);
string result = "";
Sample("Name", "read", utf.Length, () => result = text.Unpack(utf));
if (result != playerName) throw new InvalidDataException();

var content = new byte[utf.Length - 4];
System.Buffers.OperationStatus status = default;
Sample("Name", "ascii", content.Length, () => status = Ascii.FromUtf16(playerName, content, out n));
if (status != System.Buffers.OperationStatus.Done || n != content.Length || !content.AsSpan().SequenceEqual(utf.AsSpan(4)))
    throw new InvalidDataException();
var strict = new UTF8Encoding(false, true);
Array.Clear(content);
Sample("Name", "utf8", content.Length, () => n = strict.GetBytes(playerName.AsSpan(), content));
if (n != content.Length || !content.AsSpan().SequenceEqual(utf.AsSpan(4))) throw new InvalidDataException();

var items = Slots;
var source = items.Pack(values);
var bytes = new byte[source.Length];
Sample("Inventory", "write", bytes.Length, () => n = items.Pack(values, bytes));
Check(bytes, source, n);
int[] ints = null!;
Sample("Inventory", "read", source.Length, () => ints = items.Unpack(source));
if (!ints.AsSpan().SequenceEqual(values)) throw new InvalidDataException();
var raw = new byte[values.Length * sizeof(int)];
Sample("Inventory", "copy", raw.Length, () => MemoryMarshal.AsBytes(values.AsSpan()).CopyTo(raw));
if (!raw.AsSpan().SequenceEqual(source.AsSpan(5))) throw new InvalidDataException();

Mixed();

// Keep these controls separate from the original workload. Exercise both sides
// of the short-string boundary as well as a non-ASCII prefix and suffix.
if (args is ["--names"])
{
    WriteCase("name-empty", Create("", values));
    WriteCase("name-3", Create("kit", values));
    WriteCase("name-7", Create("Player7", values));
    WriteCase("name-8", Create("Player_8", values));
    WriteCase("name-16", Create("Player_012345678", values));
    WriteCase("name-17", Create("Player_0123456789", values));
    WriteCase("name-96", Create(new string('X', 96), values));
    WriteCase("name-unicode", Create("Иван Петров", values));
    WriteCase("name-suffix", Create("Player_0123🙂", values));
    WriteCase("name-long-utf8", Create(new string('П', 64), values));
}

static void WriteCase(string op, PlayerData input)
{
    var c = Player;
    var expected = c.Pack(input);
    var actual = new byte[expected.Length];
    int written = 0;
    Sample("PlayerData", op, actual.Length, () => written = c.Pack(input, actual));
    Check(actual, expected, written);
    var back = c.Unpack(actual);
    if (back.Name != input.Name || (back.Inventory is null) != (input.Inventory is null) ||
        !back.Inventory.AsSpan().SequenceEqual(input.Inventory) || back.Position.Z != -5 || back.Id != 1)
        throw new InvalidDataException();
}

// Model an exact-size RPC body. Root 0 is PlayerData in both generators.
[MethodImpl(MethodImplOptions.NoInlining)]
static int Frame(PlayerData input, byte[] output)
{
    MeasureContext c = default;
#if PREVIOUS_GENERATOR
    int count = Size0(ref c, input);
#else
    int count = SizeTree0(ref c, input);
#endif
    var w = new WireWriter(output.AsSpan(0, count));
#if PREVIOUS_GENERATOR
    Write0(ref w, input);
#else
    WriteTree0(ref w, input);
#endif
    w.AssertSize(count);
    return count;
}

static void Check(byte[] result, byte[] source, int written)
{
    if (written != source.Length || !result.AsSpan().SequenceEqual(source)) throw new InvalidDataException();
}

// The per-operation delegate is absent from these loops. Every input has its
// own destination and an independent byte-for-byte reference. A length of -1
// in the CSV denotes a variable payload. Check all 257 outputs after timing.
static void Mixed(bool includeApi = false)
{
    var codec = Player;
    var inputs = Enumerable.Range(0, 257).Select(i => new PlayerData
    {
        Id = i, Health = 100 - i % 75, Position = new() { X = i, Y = i * 0.5f, Z = -i },
        Name = i % 4 == 0 ? $"Игрок {i}" : $"Player_{i}",
        Inventory = Enumerable.Range(i, i % 91).ToArray()
    }).ToArray();
    var references = inputs.Select(Reference).ToArray();
    if (references.Sum(b => b.Length) != 54290) throw new InvalidDataException("Unexpected set size");
    var destinations = references.Select(b => new byte[b.Length]).ToArray();
    var returns = new byte[inputs.Length][];
    var lengths = new int[inputs.Length];
    var restored = new PlayerData[inputs.Length];
    Batch("Mixed", "pack-buffer", -1, count =>
    {
        int i = 0;
        for (int j = 0; j < count; ++j)
        {
            lengths[i] = codec.Pack(inputs[i], destinations[i]);
            if (++i == inputs.Length) i = 0;
        }
    });
    for (int i = 0; i < inputs.Length; ++i)
    {
        Check(destinations[i], references[i], lengths[i]);
        Array.Fill(destinations[i], (byte)0xab);
    }
    Batch("Mixed", "measure-write", -1, count =>
    {
        int i = 0;
        for (int j = 0; j < count; ++j)
        {
            lengths[i] = Frame(inputs[i], destinations[i]);
            if (++i == inputs.Length) i = 0;
        }
    });
    for (int i = 0; i < inputs.Length; ++i)
        Check(destinations[i], references[i], lengths[i]);
    Batch("Mixed", "pack-new", -1, count =>
    {
        int i = 0;
        for (int j = 0; j < count; ++j)
        {
            returns[i] = codec.Pack(inputs[i]);
            if (++i == inputs.Length) i = 0;
        }
    });
    for (int i = 0; i < inputs.Length; ++i)
        Check(returns[i], references[i], returns[i].Length);
    Batch("Mixed", "read", -1, count =>
    {
        int i = 0;
        for (int j = 0; j < count; ++j)
        {
            restored[i] = codec.Unpack(references[i]);
            if (++i == inputs.Length) i = 0;
        }
    });
    for (int i = 0; i < inputs.Length; ++i)
    {
        var packed = Reference(restored[i]);
        Check(packed, references[i], packed.Length);
    }

#if !PREVIOUS_GENERATOR
    // Keep the convenience API at closed call sites, without introducing a
    // delegate per operation. Check every slot against the independent writer.
    if (includeApi)
    {
        foreach (var destination in destinations) Array.Fill(destination, (byte)0xab);
        Array.Clear(returns);
        Array.Clear(restored);
        Batch("Mixed", "pack-buffer-api", -1, count =>
        {
            int i = 0;
            for (int j = 0; j < count; ++j)
            {
                lengths[i] = Packager.Pack(inputs[i], destinations[i]);
                if (++i == inputs.Length) i = 0;
            }
        });
        Batch("Mixed", "pack-new-api", -1, count =>
        {
            int i = 0;
            for (int j = 0; j < count; ++j)
            {
                returns[i] = Packager.Pack(inputs[i]);
                if (++i == inputs.Length) i = 0;
            }
        });
        Batch("Mixed", "read-api", -1, count =>
        {
            int i = 0;
            for (int j = 0; j < count; ++j)
            {
                restored[i] = Packager.Unpack<PlayerData>(references[i]);
                if (++i == inputs.Length) i = 0;
            }
        });
        for (int i = 0; i < inputs.Length; ++i)
        {
            Check(destinations[i], references[i], lengths[i]);
            Check(returns[i], references[i], returns[i].Length);
            var packed = Reference(restored[i]);
            Check(packed, references[i], packed.Length);
        }
    }
#endif

    static byte[] Reference(PlayerData p)
    {
        using var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer);
        writer.Write((byte)1);
        writer.Write(p.Health);
        writer.Write(p.Id);
        writer.Write((byte)1);
        writer.Write(p.Inventory!.Length);
        foreach (int slot in p.Inventory) writer.Write(slot);
        byte[] utf8 = Encoding.UTF8.GetBytes(p.Name!);
        writer.Write(utf8.Length);
        writer.Write(utf8);
        writer.Write(p.Position.X);
        writer.Write(p.Position.Y);
        writer.Write(p.Position.Z);
        return buffer.ToArray();
    }
}
