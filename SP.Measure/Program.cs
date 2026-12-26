using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using SmartPackager;
using SP.Benchmarks;
using SP.Measurement;
using static SP.Measurement.Timing;
#if !LEGACY
using static SmartPackager.Generated.SP_MeasurePacks;
[assembly: PackRoot(typeof(int), "Number")]
[assembly: PackRoot(typeof(Vec3B), "Vector")]
[assembly: PackRoot(typeof(PlayerData), "Player")]
[assembly: PackRoot(typeof(WorldChunk), "Chunk")]
[assembly: PackRoot(typeof(byte[]), "Array")]
[assembly: PackRoot(typeof(BorrowedBytes), "View")]
#endif

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
if (args is ["--cpu", var cpu])
{
    if (OperatingSystem.IsWindows() || OperatingSystem.IsLinux())
    {
        int index = int.Parse(cpu);
        if ((uint)index >= IntPtr.Size * 8) throw new ArgumentOutOfRangeException(nameof(cpu));
        using var process = Process.GetCurrentProcess();
        nint mask = (nint)1 << index;
        if ((process.ProcessorAffinity & mask) == 0) throw new InvalidOperationException("CPU not available");
        process.ProcessorAffinity = mask;
    }
    else throw new PlatformNotSupportedException();
}
else if (args.Length != 0) throw new ArgumentException("Expected --cpu <logical index>");

var vector = new Vec3B { X = 10, Y = 0, Z = -5 };
var player = new PlayerData { Id = 1, Name = "Player_One", Position = vector,
    Health = 100, Inventory = Enumerable.Range(100, 50).ToArray() };
var random = new Random(42);
var heights = new int[16, 16];
for (int x = 0; x < 16; ++x)
for (int y = 0; y < 16; ++y) heights[x,y] = random.Next(0, 255);
var chunk = new WorldChunk { X = 5, Z = -3, Biome = "forest", HeightMap = heights,
    LightMap = Enumerable.Range(0, 256).Select(i => i / 256f).ToArray() };

Header();
long allocated = GC.GetAllocatedBytesForCurrentThread();
long init = Stopwatch.GetTimestamp();
#if LEGACY
var Number = Packager.Create<int>();
var Vector = Packager.Create<Vec3B>();
var Player = Packager.Create<PlayerData>();
var Chunk = Packager.Create<WorldChunk>();
#else
GC.KeepAlive(Number);
GC.KeepAlive(Vector);
GC.KeepAlive(Player);
GC.KeepAlive(Chunk);
#endif
Initialization(Stopwatch.GetTimestamp() - init, GC.GetAllocatedBytesForCurrentThread() - allocated);

Sample("Harness", "empty-action", 0, [MethodImpl(MethodImplOptions.NoInlining)] static () => { });
Batch("Harness", "empty-direct", 0, static count =>
{
    for (int i = 0; i < count; ++i) Empty();
});
Run(42, Number);
Run(vector, Vector);
Run(player, Player);
Run(chunk, Chunk);
#if !LEGACY
var payload = new byte[65536];
var view = View.Pack(new BorrowedBytes(payload));
var owned = SmartPackager.Generated.SP_MeasurePacks.Array.Pack(payload);
int read = 0;
Sample("Block", "borrowed", view.Length, () => read = View.Unpack(view).Span.Length);
if (read != payload.Length) throw new InvalidDataException();
Sample("Block", "owned", owned.Length, () => read = SmartPackager.Generated.SP_MeasurePacks.Array.Unpack(owned).Length);
if (read != payload.Length) throw new InvalidDataException();
Direct.Run(42, vector, player, chunk);
#endif
Components.VectorParts(vector);
Components.ChunkParts(chunk);
#if !LEGACY
Typed.Run(42, vector, player, chunk);
Direct.CheckBounds(vector, chunk);
#endif

[MethodImpl(MethodImplOptions.NoInlining)]
static void Empty() { }

#if LEGACY
static void Run<T>(T value, Packager.M<T> codec)
{
    byte[] data = codec.PackUP(value);
#else
static void Run<T>(T value, WireCodec<T> codec)
{
    byte[] data = codec.Pack(value);
#endif
    T result = default!;
    int length = 0;
    byte[] buffer = new byte[data.Length];
    byte[] destination = null!;
    void Measure(string operation, Action action) => Sample(typeof(T).Name, operation, data.Length, action);
#if LEGACY
    Measure("size", () => length = codec.CalcNeedSize(value));
    Measure("pack-buffer", () => codec.PackUP(buffer, 0, value));
    Measure("pack-new", () => destination = codec.PackUP(value));
    Measure("read", () => codec.UnPack(data, 0, out result));
    var roundTrip = codec.PackUP(result);
#else
    Measure("size", () => length = codec.Size(value));
    Measure("pack-buffer", () => codec.Pack(value, buffer));
    Measure("pack-new", () => destination = codec.Pack(value));
    Measure("read", () => result = codec.Unpack(data));
    var roundTrip = codec.Pack(result);
#endif
    if (length != data.Length || !data.AsSpan().SequenceEqual(buffer) ||
        !data.AsSpan().SequenceEqual(destination) || !data.AsSpan().SequenceEqual(roundTrip))
        throw new InvalidDataException($"Round-trip mismatch for {typeof(T).Name}");
}
