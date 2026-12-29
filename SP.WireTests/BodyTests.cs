using InventoryExample;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using SP.WireTests;
using static SmartPackager.Generated.SP_WireTestsPacks;

[assembly: PackRoot(typeof(BodyNode), "SavedBody", Compatible = true)]

namespace SP.WireTests;

public sealed class BodyNode
{
    [ThreadStatic] internal static int Created;
    public BodyNode() => ++Created;
    public int Id;
    public List<BodyNode?> Edges { get; } = [];
}

[PackBody<BodyNode>(version: 2, lifetime: PayloadLifetime.Independent)]
internal static class BodyNodeCodec
{
    public static int Measure(ref MeasureContext c, BodyNode node, WireCodec<BodyNode?> child) =>
        checked(8 + c.Items(node.Edges, child));

    public static void Write(ref WireWriter w, BodyNode node, WireCodec<BodyNode?> child)
    {
        w.Int32(node.Id);
        w.Int32(node.Edges.Count);
        w.Items(node.Edges, child);
    }

    public static void Read(ref WireReader r, BodyNode node, WireCodec<BodyNode?> child)
    {
        node.Id = r.Int32();
        r.Items(node.Edges, r.Int32(), child);
    }
}

public sealed class TokenBody(int number)
{
    public int Number { get; } = number;
    public TokenBody? Next;
}

[PackBody<TokenBody>]
internal static class TokenBodyCodec
{
    public static int Measure(ref MeasureContext c, TokenBody token, WireCodec<TokenBody?> next) =>
        checked(4 + next.Measure(ref c, token.Next));

    public static void Write(ref WireWriter w, TokenBody token, WireCodec<TokenBody?> next)
    {
        w.Int32(token.Number);
        next.Write(ref w, token.Next);
    }

    public static TokenBody Read(ref WireReader r, WireCodec<TokenBody?> next) =>
        new(r.Int32()) { Next = next.Read(ref r) };
}

[PackWithoutConstructor]
public sealed class SnapshotBody
{
    public int Number;
    public int Local = 7;
    public SnapshotBody(int number) => Number = number;
}

[PackBody<SnapshotBody>(fixedSize: 4)]
internal static class SnapshotBodyCodec
{
    public static void Write(ref WireWriter w, SnapshotBody v) => w.Int32(v.Number);
    public static void Read(ref WireReader r, SnapshotBody v) => v.Number = r.Int32();
}

public sealed record ShortBody(byte Code);

[PackBody<ShortBody>(fixedSize: 2)]
internal static class ShortBodyCodec
{
    // Deliberately consume just one of the promised two bytes.
    public static void Write(ref WireWriter w, ShortBody v) => w.Take(1)[0] = v.Code;
    public static ShortBody Read(ref WireReader r) => new(r.Take(1)[0]);
}

public class BrokenBody(int size)
{
    public int Size => size;
}

public sealed class DerivedBody() : BrokenBody(1);

[PackBody<BrokenBody>]
internal static class BrokenBodyCodec
{
    public static int Measure(ref MeasureContext c, BrokenBody v) => v.Size;
    public static void Write(ref WireWriter w, BrokenBody v) => w.Take(1)[0] = 0;
    public static BrokenBody Read(ref WireReader r) => r.Take(1)[0] == 0 ? null! : new DerivedBody();
}

[TestClass]
public sealed class BodyTests
{
    private static Inventory Bag()
    {
        var bag = new Inventory { Name = "Bag", Locked = true };
        bag.Items.Add(new Item { Id = 42, Quantity = 3 });
        bag.Items.Add(new Item { Id = ushort.MaxValue, Quantity = 1 });
        return bag;
    }

    [TestMethod]
    public void FullInventoryExamplePreservesExistingBytes()
    {
        var bag = Bag();
        var codec = Packager.Create<Inventory>();
        var bytes = Convert.FromHexString("0103000000426167822A0003FFFF01");
        Assert.AreEqual(PayloadLifetime.Independent, codec.Lifetime);
        Assert.IsTrue(codec.Schema.Contains("PackRange:v1:int:0:65535:2"));
        Assert.AreEqual(-1, codec.FixedSize);
        Assert.AreEqual(1, codec.MinimumSize);
        Assert.AreEqual(3, Packager.Create<Item>().MinimumSize);
        Assert.AreEqual(bytes.Length, codec.Size(bag));
        CollectionAssert.AreEqual(bytes, Packager.Pack(bag));
        var buffer = new byte[bytes.Length + 2];
        Assert.AreEqual(bytes.Length, Packager.Pack(bag, buffer.AsSpan(1)));
        CollectionAssert.AreEqual(bytes, buffer[1..^1]);
        var copy = Packager.Unpack<Inventory>(bytes);
        Assert.AreEqual((bag.Name, bag.Locked), (copy.Name, copy.Locked));
        CollectionAssert.AreEqual(bag.Items, copy.Items);
        var pair = Packager.Unpack<Inventory[]>(Packager.Pack(new[] { bag, bag }));
        Assert.AreSame(pair[0], pair[1]);
        var empty = Packager.Unpack<Inventory>(Packager.Pack(new Inventory()));
        Assert.IsTrue(empty.Name == null && !empty.Locked && empty.Items.Count == 0);
    }

    [TestMethod]
    public void ItemCountAndRangeAreCheckedOnBothWritePaths()
    {
        var bag = new Inventory { Name = "Предметы" };
        for (int i = 0; i < 127; ++i) bag.Items.Add(new Item { Id = i, Quantity = 1 });
        var copy = Packager.Unpack<Inventory>(Packager.Pack(bag));
        Assert.AreEqual(bag.Name, copy.Name);
        Assert.IsFalse(copy.Locked);
        CollectionAssert.AreEqual(bag.Items, copy.Items);
        var codec = Packager.Create<Inventory>();
        bag.Items.Add(default);
        Assert.ThrowsException<InvalidDataException>(() => codec.Size(bag));
        Assert.ThrowsException<InvalidDataException>(() => Packager.Pack(bag));
        Assert.ThrowsException<InvalidDataException>(() => Packager.Pack(bag, new byte[1024]));
        foreach (int id in new[] { -1, 65536 })
        {
            bag.Items.Clear();
            bag.Items.Add(new Item { Id = id });
            Assert.ThrowsException<InvalidDataException>(() => Packager.Pack(bag));
            Assert.ThrowsException<InvalidDataException>(() => Packager.Pack(bag, new byte[1024]));
        }
    }

    [TestMethod]
    public void InlineCollectionRespectsInputAndStorageBeforeGrowing()
    {
        var codec = Packager.Create<Inventory>();
        var bytes = codec.Pack(Bag());
        for (int i = 0; i < bytes.Length; i++)
            Assert.ThrowsException<InvalidDataException>(() => codec.Unpack(bytes.AsSpan(0, i)));
        Assert.ThrowsException<InvalidDataException>(() => codec.Unpack([.. bytes, 0]));
        Assert.ThrowsException<CollectionLimitException>(() => codec.Unpack(bytes, 0));
        Assert.AreEqual(0, codec.Unpack(codec.Pack(new Inventory()), 0).Items.Count);
        bytes[8] = 127;
        Assert.ThrowsException<InvalidDataException>(() => codec.Unpack(bytes, 0));
        bytes[5] = 0xff;
        Assert.ThrowsException<System.Text.DecoderFallbackException>(() => codec.Unpack(bytes));

        var reader = new WireReader([]);
        var target = new List<BodyNode>();
        try
        {
            reader.Items(target, MeasureContext.MaxElements, SavedBody);
            Assert.Fail("Every child needs at least one tag byte.");
        }
        catch (InvalidDataException) { }
        Assert.AreEqual(0, target.Capacity);
    }

    [TestMethod]
    public void FillRegistersBeforeChildrenAndSkipsNullAndRepeatedInstances()
    {
        var a = new BodyNode { Id = 1 };
        var b = new BodyNode { Id = 2 };
        a.Edges.AddRange([a, b, null, b]);
        b.Edges.Add(a);
        BodyNode.Created = 0;
        CollectionAssert.AreEqual(new byte[] { 0 }, Packager.Pack<BodyNode?>(null));
        Assert.IsNull(Packager.Unpack<BodyNode?>([0]));
        Assert.AreEqual(0, BodyNode.Created);
        var bytes = SavedBody.Pack(a);
        Assert.AreEqual(bytes.Length, SavedBody.Size(a));
        var copy = SavedBody.Unpack(bytes);
        Assert.AreEqual(2, BodyNode.Created);
        Assert.AreSame(copy, copy.Edges[0]);
        Assert.AreSame(copy.Edges[1], copy.Edges[3]);
        Assert.IsNull(copy.Edges[2]);
        Assert.AreSame(copy, copy.Edges[1]!.Edges.Single());
        Assert.AreEqual(2, copy.Edges[1]!.Id);
        Assert.ThrowsException<CollectionLimitException>(() => SavedBody.Unpack(bytes, 4 * IntPtr.Size));
        var save = SavedBody.Compatible;
        var restored = save.Unpack(save.Pack(a));
        Assert.AreSame(restored, restored.Edges[1]!.Edges.Single());
        Assert.AreSame(restored.Edges[1], restored.Edges[3]);
    }

    [TestMethod]
    public void InvalidTagsBackReferencesAndNestingAreRejected()
    {
        Assert.ThrowsException<InvalidDataException>(() => SavedBody.Unpack([3]));
        Assert.ThrowsException<InvalidDataException>(() => SavedBody.Unpack([2, 1, 0, 0, 0]));
        Assert.ThrowsException<InvalidDataException>(() => SavedBody.Unpack([1, 0, 0, 0, 0, 1, 0, 0, 0, 2, 2, 0, 0, 0]));
        var root = new BodyNode();
        var node = root;
        for (int i = 1; i < MeasureContext.MaxDepth; i++)
        {
            var next = new BodyNode();
            node.Edges.Add(next);
            node = next;
        }
        var bytes = SavedBody.Pack(root);
        Assert.IsNotNull(SavedBody.Unpack(bytes));
        node.Edges.Add(new BodyNode());
        Assert.ThrowsException<InvalidDataException>(() => SavedBody.Size(root));
        Assert.ThrowsException<InvalidDataException>(() => SavedBody.Pack(root, new byte[bytes.Length + 10]));
        Assert.ThrowsException<InvalidDataException>(() => SavedBody.Unpack([1, 0, 0, 0, 0, 1, 0, 0, 0, .. bytes]));
    }

    [TestMethod]
    public void FactoryAllowsSharingButRejectsUnfinishedReferences()
    {
        var b = new TokenBody(2);
        var a = new TokenBody(1) { Next = b };
        var codec = Packager.Create<TokenBody>();
        Assert.AreEqual(PayloadLifetime.Unknown, codec.Lifetime);
        var all = Packager.Unpack<TokenBody[]>(Packager.Pack(new[] { a, b, a }));
        Assert.AreSame(all[0], all[2]);
        Assert.AreSame(all[0].Next, all[1]);
        Assert.AreEqual(2, all[1].Number);
        Assert.IsNull(all[1].Next);
        a.Next = a;
        Assert.ThrowsException<InvalidDataException>(() => codec.Size(a));
        Assert.ThrowsException<InvalidDataException>(() => codec.Pack(a, new byte[16]));
        Assert.ThrowsException<InvalidDataException>(() => codec.Unpack([1, 1, 0, 0, 0, 2, 1, 0, 0, 0]));
    }

    [TestMethod]
    public void PendingReferencesRemainCheckedAfterTheInlineSlots()
    {
        var nodes = Enumerable.Range(1, 6).Select(i => new TokenBody(i)).ToArray();
        for (int i = 1; i < nodes.Length; ++i) nodes[i - 1].Next = nodes[i];
        var codec = Packager.Create<TokenBody>();
        var bytes = codec.Pack(nodes[0]);
        Assert.AreEqual(31, bytes.Length);
        var all = Packager.Unpack<TokenBody[]>(Packager.Pack(nodes));
        for (int i = 1; i < nodes.Length; ++i) Assert.AreSame(all[i], all[i - 1].Next);
        for (byte i = 1; i <= nodes.Length; ++i)
        {
            nodes[^1].Next = nodes[i - 1];
            Assert.ThrowsException<InvalidDataException>(() => codec.Size(nodes[0]));
            Assert.ThrowsException<InvalidDataException>(() => codec.Pack(nodes[0], new byte[64]));
            Assert.ThrowsException<InvalidDataException>(() => codec.Unpack([.. bytes[..^1], 2, i, 0, 0, 0]));
        }
    }

    [TestMethod]
    public void SmallBodiesAndFactoriesUseNoTemporaryManagedStorage()
    {
        var chain = new TokenBody(1) { Next = new TokenBody(2) { Next = new TokenBody(3) } };
        var bag = Bag();
        var factory = Packager.Create<TokenBody>();
        var fill = Packager.Create<Inventory>();
        Span<byte> target = stackalloc byte[32];
        int total = factory.Size(chain) + factory.Pack(chain, target) + fill.Size(bag) + fill.Pack(bag, target);
        Assert.AreEqual(62, total);
        long start = GC.GetAllocatedBytesForCurrentThread();
        int measured = factory.Size(chain) + factory.Pack(chain, target) + fill.Size(bag) + fill.Pack(bag, target);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
        Assert.AreEqual(total, measured);
        Assert.AreEqual(0L, allocated);
    }

    [TestMethod]
    public void ConstructorBypassStillRequiresExplicitOptIn()
    {
        var copy = Packager.Unpack<SnapshotBody>(Packager.Pack(new SnapshotBody(22)));
        Assert.AreEqual((22, 0), (copy.Number, copy.Local));
    }

    [TestMethod]
    public void FixedBodyStillCountsTagsAndChecksBothDirections()
    {
        var codec = Packager.Create<SnapshotBody>();
        var value = new SnapshotBody(1);
        Assert.AreEqual(-1, codec.FixedSize);
        Assert.AreEqual(1, codec.Size(null!));
        Assert.AreEqual(5, codec.Size(value));
        CollectionAssert.AreEqual(new byte[] { 1, 1, 0, 0, 0, 2, 1, 0, 0, 0 }, Packager.Pack((value, value)));
        var broken = Packager.Create<ShortBody>();
        Assert.AreEqual(3, broken.Size(new ShortBody(7)));
        Assert.ThrowsException<InvalidDataException>(() => broken.Pack(new ShortBody(7), new byte[16]));
        Assert.ThrowsException<InvalidDataException>(() => broken.Unpack([1, 7]));
        Assert.IsNull(broken.Unpack([0]));
    }

    [TestMethod]
    public void BodyRejectsInvalidSizesAndIncorrectRuntimeTypes()
    {
        var codec = Packager.Create<BrokenBody>();
        Assert.ThrowsException<InvalidDataException>(() => codec.Size(new BrokenBody(-1)));
        Assert.ThrowsException<OverflowException>(() => codec.Size(new BrokenBody(int.MaxValue)));
        Assert.ThrowsException<InvalidDataException>(() => codec.Pack(new BrokenBody(2)));
        Assert.ThrowsException<InvalidDataException>(() => codec.Size(new DerivedBody()));
        Assert.ThrowsException<InvalidDataException>(() => codec.Pack(new DerivedBody(), new byte[2]));
        Assert.ThrowsException<InvalidDataException>(() => codec.Unpack([1, 0]));
        Assert.ThrowsException<InvalidDataException>(() => codec.Unpack([1, 1]));
    }
}
