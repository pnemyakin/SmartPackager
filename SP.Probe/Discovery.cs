using InventoryExample;
using SmartPackager;
using SmartPackager.Automatic;
using SmartPackager.Generated;
using SP.Contracts;
using System.Numerics;

[assembly: PackRoot(typeof(CapturedMove), "MoveSave", Compatible = true)]

public readonly record struct ScreenName(string Value);

[PackAs<ScreenName, string>]
internal static class NameFormat
{
    public static string ToWire(ScreenName name) => name.Value;
    public static ScreenName FromWire(string? value) => new(value ?? throw new InvalidDataException());
}

[PackWithoutConstructor]
public sealed class CapturedMove
{
    public static int Calls;
    public EquipmentId Id;
    [NotPack] public int Local = 99;
    public CapturedMove? Next;
    public Vector3 Position;
    public CapturedMove(string context) { Calls++; Local = context.Length; }
}

internal sealed class Ring
{
    internal byte Label;
    internal Ring? Next;
}

[PackBody<Ring>]
internal static class RingCodec
{
    public static int Measure(ref MeasureContext c, Ring ring, WireCodec<Ring?> next) =>
        checked(1 + next.Measure(ref c, ring.Next));

    public static void Write(ref WireWriter w, Ring ring, WireCodec<Ring?> next)
    {
        w.Take(1)[0] = ring.Label;
        next.Write(ref w, ring.Next);
    }

    public static void Read(ref WireReader r, Ring ring, WireCodec<Ring?> next)
    {
        ring.Label = r.Take(1)[0];
        ring.Next = next.Read(ref r);
    }
}

internal sealed record Request(int Id);

[PackBody<Request>(fixedSize: 4)]
internal static class RequestCodec
{
    public static void Write(ref WireWriter w, Request request) => w.Int32(request.Id);
    public static Request Read(ref WireReader r) => new(r.Int32());
}

internal static class Discovery
{
    private static void Check(bool success)
    {
        if (!success) throw new InvalidDataException("Inferred codec check failed");
    }

    private static byte[] Send<T>(T value) => Encode(value);
    private static byte[] Encode<U>(U value) => Packager.Pack(value);
    private static T Receive<T>(byte[] data) => Packager.Unpack<T>(data);

    internal static void Verify(string? path)
    {
        string[]? fromPeer = path != null && File.Exists(path) ? File.ReadAllLines(path) : null;
        List<string> fixtures = [];
        T Exchange<T>(T value)
        {
            var bytes = Send(value);
            string hex = Convert.ToHexString(bytes);
            if (fromPeer != null)
            {
                Check(hex == fromPeer[fixtures.Count]);
                bytes = Convert.FromHexString(fromPeer[fixtures.Count]);
            }
            fixtures.Add(hex);
            return Receive<T>(bytes);
        }

        var position = new Vector3(1, -2, 3);
        Check(Exchange(position) == position);
        var item = new EquipmentId(513);
        Check(Exchange(item) == item);
        Check(SP_ContractsPacks.Equipment.Schema == Packager.Create<EquipmentId>().Schema);
        var name = new ScreenName("AΩ");
        Check(Exchange(name) == name);
        Check(CodecConsumer.Copy(name, Packager.Create<ScreenName>()) == name);
        var move = new CapturedMove("session") { Id = item, Position = position };
        move.Next = move;
        var copy = Exchange(move);
        Check(copy.Id == item && copy.Position == position && copy.Local == 0 && ReferenceEquals(copy, copy.Next));
        var documents = SP_ProbePacks.MoveSave.Compatible;
        var restored = documents.Unpack(documents.Pack(move));
        Check(ReferenceEquals(restored, restored.Next) && restored.Local == 0 && CapturedMove.Calls == 1);

        var bag = new Inventory { Name = "Bag", Locked = true };
        bag.Items.Add(new Item { Id = 42, Quantity = 3 });
        bag.Items.Add(new Item { Id = ushort.MaxValue, Quantity = 1 });
        var inventory = Exchange(bag);
        Check(inventory.Name == bag.Name && inventory.Locked && inventory.Items.SequenceEqual(bag.Items));
        var ring = new Ring { Label = 5 };
        ring.Next = ring;
        var link = Exchange(ring);
        Check(link.Label == 5 && ReferenceEquals(link, link.Next));
        var request = new Request(42);
        var pair = Exchange((request, request));
        Check(pair.Item1.Id == 42 && ReferenceEquals(pair.Item1, pair.Item2));

        var bodyBuffer = new byte[16];
        var fill = Packager.Create<Inventory>();
        var make = Packager.Create<Request>();
        int total = fill.Size(bag) + fill.Pack(bag, bodyBuffer) + make.Size(request) + make.Pack(request, bodyBuffer);
        Check(total == 40);
        long before = GC.GetAllocatedBytesForCurrentThread();
        Check(fill.Size(bag) + fill.Pack(bag, bodyBuffer) + make.Size(request) + make.Pack(request, bodyBuffer) == total);
        Check(GC.GetAllocatedBytesForCurrentThread() == before);

        var buffer = new byte[12];
        Check(Packager.Pack(position, buffer) == 12 && Convert.ToHexString(buffer) == fixtures[0]);
        long start = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 10_000; ++i) Packager.Pack(position, buffer);
        Check(GC.GetAllocatedBytesForCurrentThread() == start);
        if (fromPeer != null) Check(fixtures.SequenceEqual(fromPeer));
        else if (path != null) File.WriteAllLines(path, fixtures);
        Console.WriteLine($"PASS {fixtures.Count} inferred fixtures, allocator, adapters, PackBody, warm vector and body buffers 0 allocated");
    }
}
