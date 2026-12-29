using System.Globalization;
using SmartPackager;
using SmartPackager.Automatic;
using SP.Benchmarks;
using SP.Contracts;
using static SmartPackager.Generated.SP_ProbePacks;

[assembly: PackRoot(typeof(int), "Number")]
[assembly: PackRoot(typeof(Vec3B), "Vector")]
[assembly: PackRoot(typeof(Vec3B[]), "Vectors")]
[assembly: PackRoot(typeof(List<Vec3B>), "VectorList")]
[assembly: PackRoot(typeof(int[]), "Inventory")]
[assembly: PackRoot(typeof(PlayerData), "Player")]
[assembly: PackRoot(typeof(WorldChunk), "Chunk")]
[assembly: PackRoot(typeof(Node), "Graph")]
[assembly: PackRoot(typeof(External), "Other")]
[assembly: PackRoot(typeof(Box<int>), "Boxed")]
[assembly: PackRoot(typeof(Hidden), "Private")]
[assembly: PackRoot(typeof(int?[]), "Optionals")]
[assembly: PackRoot(typeof(string), "Text")]
[assembly: PackRoot(typeof(Block), "View")]
[assembly: PackRoot(typeof(byte[]), "Owned")]
[assembly: PackRoot(typeof(Color), "Custom")]
[assembly: PackRoot(typeof(int[][]), "Jagged")]
[assembly: PackRoot(typeof(int[,]), "Rectangle")]
[assembly: PackRoot(typeof(Composite), "CompositeValue")]
[assembly: PackRoot(typeof(Risky), "CustomOwner")]
[assembly: PackCodec(typeof(Risky), typeof(RiskyCodec), 2)]
[assembly: PackRoot(typeof(Guid), "Id")]
[assembly: PackCodec(typeof(Color), typeof(ColorCodec), 1, 1, PayloadLifetime.Independent)]

if (args is ["--check-inputs", .. var coordinates])
{
    new ProbeValidation.InputChecks().Run(coordinates);
    return;
}

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(args.ElementAtOrDefault(0) ?? "en-US");
var fixtures = new List<string>();
var fromPeer = args.Length > 1 && File.Exists(args[1]) ? File.ReadAllLines(args[1]) : null;
static void Check(bool success)
{
    if (!success) throw new InvalidDataException("Fixture verification failed.");
}

T RoundTrip<T>(WireCodec<T> codec, T value, string? expected = null)
{
    byte[] bytes = codec.Pack(value);
    Check(codec.Size(value) == bytes.Length);
    string hex = Convert.ToHexString(bytes);
    if (expected != null) Check(hex == expected);
    fixtures.Add(hex);
    for (int i = 0; i < bytes.Length; i++)
    {
        try { codec.Unpack(bytes.AsSpan(0, i)); }
        catch (InvalidDataException) { continue; }
        throw new Exception($"Accepted truncation at {i}");
    }
    return codec.Unpack(fromPeer == null ? bytes : Convert.FromHexString(fromPeer[fixtures.Count - 1]));
}

Check(RoundTrip(Number, 0x12345678, "78563412") == 0x12345678);
var vector = new Vec3B { X = 1, Y = -2, Z = 3 };
Check(Vector.FixedSize == 12 && RoundTrip(Vector, vector, "0000803F000000C000004040").Z == 3);
Check(RoundTrip(Custom, new Color(200), "C8").Value == 200);
Check(RoundTrip(Text, null!, "FFFFFFFF") == null);
Check(RoundTrip(Text, "", "00000000") == "");
Check(RoundTrip(Text, "Привет 🌐") == "Привет 🌐");
var player = RoundTrip(Player, new PlayerData { Name = "Игрок", Position = vector, Inventory = [1, 2, 3] });
Check(player.Inventory![1] == 2 && player.Name == "Игрок" && player.Position.Y == -2);
// Additional checks use the same CLR and AOT executables without changing
// the checked-in interop fixtures. Reuse an independent root as part of a graph.
byte[] batch = Vectors.Pack([vector, vector]);
Check(batch.Length == 5 + 2 * Vector.FixedSize && Vectors.Unpack(batch)[1].Y == -2);
Check(VectorList.Pack([vector, vector]).AsSpan().SequenceEqual(batch));
Check(VectorList.Unpack(batch, 24)[1].X == 1);
try { Vectors.Unpack(batch, 23); throw new Exception("Collection budget ignored"); }
catch (CollectionLimitException) { }
try { Inventory.Unpack([2, 1, 0, 0, 0]); throw new Exception("Impossible back reference"); }
catch (InvalidDataException) { }
var shared = new PlayerData { Name = "A🌐", Inventory = [7, 42], Position = vector };
var single = Player.Pack(shared);
var pair = new byte[single.Length + 5];
var writer = new WireWriter(pair);
Player.Write(ref writer, shared);
Inventory.Write(ref writer, shared.Inventory);
writer.AssertSize(pair.Length);
Check(single.AsSpan().SequenceEqual(pair.AsSpan(0, single.Length)));
var reader = new WireReader(pair);
var first = Player.Read(ref reader);
Check(ReferenceEquals(first.Inventory, Inventory.Read(ref reader)));
reader.Finish();
var map = new int[16, 16];
map[2, 3] = 77;
var chunk = RoundTrip(Chunk, new WorldChunk { HeightMap = map, LightMap = new float[256] });
Check(chunk.HeightMap![2, 3] == 77 && chunk.LightMap!.Length == 256);
Check(RoundTrip(Optionals, [4, null])[1] == null);
Check(RoundTrip(Jagged, [[1], [2, 3]])[1][1] == 3);
var external = RoundTrip(Other, new External(11, 12), "010B0000000C000000");
Check(external.BaseKey() == 11 && external.Key() == 12);
Check(RoundTrip(Private, new Hidden(42), "2A000000").Get() == 42);
Check(RoundTrip(Boxed, new Box<int>(9), "0109000000").Get() == 9);
var child = new Node();
var root = new Node { Next = child, Items = [child, child, new Node(), new Node()] };
child.Next = root;
var graph = RoundTrip(Graph, root);
Check(ReferenceEquals(graph, graph.Next!.Next) && ReferenceEquals(graph.Next, graph.Items[0]) &&
      ReferenceEquals(graph.Items[0], graph.Items[1]) && !ReferenceEquals(graph, Graph.Unpack(Graph.Pack(root))));
foreach (byte[] bad in new byte[][] { [2, 1, 0, 0, 0], [1, 255, 255, 255, 127], [3], [0, 0], [1, 255, 255, 255, 255] })
{
    try { Owned.Unpack(bad); }
    catch (InvalidDataException) { continue; }
    throw new Exception("Malformed array accepted");
}
Check(RoundTrip(Id, Guid.Parse("00112233-4455-6677-8899-aabbccddeeff"), "00112233445566778899AABBCCDDEEFF") != Guid.Empty);
Check(RoundTrip(Rectangle, new int[2, 0]).GetLength(0) == 2);
Check(RoundTrip(CompositeValue, new Composite { Value = new Risky { Data = "ok" } }).Value.Data == "ok");
Check(CompositeValue.Lifetime == PayloadLifetime.Unknown && CustomOwner.Lifetime == PayloadLifetime.Unknown);
var deep = new Node();
for (int i = 0; i < MeasureContext.MaxDepth; ++i) deep = new Node { Next = deep };
try { Graph.Size(deep); throw new Exception("Deep graph accepted"); } catch (InvalidDataException) { }
try { Rectangle.Unpack([1, 0, 0, 1, 0, 0, 0, 1, 0]); throw new Exception("Overflow accepted"); }
catch (OverflowException) { }
try { Text.Unpack([2, 0, 0, 0, 0xff, 0xff]); throw new Exception("Bad UTF-8 accepted"); }
catch (System.Text.DecoderFallbackException) { }
var limits = new MeasureContext();
limits.Reserve(MeasureContext.MaxElements);
try { limits.Reserve(1); throw new Exception("Element limit not enforced"); } catch (InvalidDataException) { }
byte[] rented = new byte[8192];
int length = View.Pack(new Block { Data = new BorrowedBytes([10, 11]) }, rented.AsSpan(7));
var view = View.Unpack(rented.AsSpan(7, length));
rented[11] = 99;
Check(View.Lifetime == PayloadLifetime.Borrowed && view.Data.Span[0] == 99);
Check(View.Unpack(new byte[4]).Data.Span.IsEmpty);
byte[] stored = Owned.Pack([7, 8, 9]);
var independent = Owned.Unpack(stored);
stored[^1] = 100;
Check(independent[2] == 9);
var copy = RoundTrip(Owned, new byte[] { 1, 2 });
Check(copy[1] == 2);
for (int i = 0; i < 10_000; ++i) Vector.Pack(vector, rented);
long start = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 100_000; ++i) Vector.Pack(vector, rented);
Check(GC.GetAllocatedBytesForCurrentThread() == start);
if (args.Length > 1)
{
    if (fromPeer != null) Check(fromPeer.SequenceEqual(fixtures));
    else File.WriteAllLines(args[1], fixtures);
}
Console.WriteLine($"PASS {fixtures.Count} fixtures, vector 12 bytes, 0 allocated");
await Features.Verify(args.ElementAtOrDefault(2));
Discovery.Verify(args.ElementAtOrDefault(3));


public sealed class Node
{
    public Node? Next;
    public List<Node> Items = [];
}
[SearchPrivateFields]
public struct Hidden
{
    private int value;
    public Hidden(int v) => value = v;
    public int Get() => value;
}
public ref struct Block { public BorrowedBytes Data; }
public readonly record struct Color(byte Value);
public static class ColorCodec
{
    public static void Write(ref WireWriter w, Color v) => w.Take(1)[0] = v.Value;
    public static Color Read(scoped ref WireReader r) => new(r.Take(1)[0]);
}

public sealed class Composite { public Risky Value; }
public struct Risky { public string? Data; }
public static class RiskyCodec
{
    public static int Measure(ref MeasureContext c, Risky value) => MeasureContext.StringSize(value.Data);
    public static void Write(ref WireWriter w, Risky value) => w.String(value.Data);
    public static Risky Read(scoped ref WireReader r) => new() { Data = r.String() };
}
