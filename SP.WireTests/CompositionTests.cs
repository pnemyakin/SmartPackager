using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using SP.WireTests;
using static SmartPackager.Generated.SP_WireTestsPacks;

[assembly: PackRoot(typeof(InventoryRecord), "Immutable")]
[assembly: PackRoot(typeof(InventoryRecord[]), "RepeatedRecord")]
[assembly: PackRoot(typeof(FixedRecord), "RecordValue")]
[assembly: PackRoot(typeof(ManualRecord), "Manual")]
[assembly: PackRoot(typeof(ImmutableChain), "Chain")]
[assembly: PackRoot(typeof((int, string, long)), "Triple")]
[assembly: PackRoot(typeof(PairWithNames), "TupleFields")]
[assembly: PackRoot(typeof(KeyValuePair<int, string>), "KeyAndText")]
[assembly: PackRoot(typeof(IItem), "Item")]
[assembly: PackRoot(typeof(List<IItem>), "UnionItems")]
[assembly: PackGroup("PairMessage", typeof(int), typeof(string))]
[assembly: PackGroup("GroupMessage", typeof(int), typeof(string), typeof(float))]
[assembly: PackGroup("FixedGroup", typeof(int), typeof(int), typeof(int), typeof(int))]
[assembly: PackGroup("MixedGroup", typeof(string), typeof(long), typeof(int), typeof(float), typeof(double), typeof(string), typeof(int[]), typeof(int[]))]
[assembly: PackGroup("SharedUnion", typeof(IItem), typeof(Wand))]

namespace SP.WireTests;

public sealed record InventoryRecord(string Name, int[] Items);
public readonly record struct FixedRecord(int Z, short A, bool Enabled);
public readonly struct ManualRecord
{
    public readonly int Z;
    public string Name { get; }
    public ManualRecord(int z) : this(z, "unused") { }
    [PackConstructor]
    public ManualRecord(int z, string name) { Z = z; Name = name; }
}
public sealed record ImmutableChain(List<ImmutableChain> Links);
public struct PairWithNames
{
    public (int Left, int Right) Range;
    public (string Name, long Id) Owner;
}

[PackUnion(1, typeof(Wand))]
[PackUnion(400, typeof(Blade))]
public interface IItem { }
public sealed record Blade(int Id) : IItem;
public sealed class Wand : IItem { public IItem? Next; }
public sealed record UnknownItem(int Id) : IItem;

[TestClass]
public sealed class CompositionTests
{
    [TestMethod]
    public void PositionalAndManualConstructorsReadInDeclaredParameterOrder()
    {
        var record = Immutable.Unpack(Immutable.Pack(new("item", [1, 2])));
        Assert.AreEqual("item", record.Name);
        CollectionAssert.AreEqual(new[] { 1, 2 }, record.Items);
        var manual = Manual.Unpack(Manual.Pack(new(42, "ok")));
        Assert.AreEqual(42, manual.Z);
        Assert.AreEqual("ok", manual.Name);
        Assert.AreEqual(7, RecordValue.FixedSize);
        var fixedRecord = new FixedRecord(42, 3, true);
        CollectionAssert.AreEqual(new byte[] { 3, 0, 1, 42, 0, 0, 0 }, RecordValue.Pack(fixedRecord));
        Assert.AreEqual(fixedRecord, RecordValue.Unpack(RecordValue.Pack(fixedRecord)));
    }

    [TestMethod]
    public void ConstructorSlotSurvivesLaterSharing()
    {
        var a = new InventoryRecord("a", [1]);
        var b = new InventoryRecord("b", a.Items);
        var c = new InventoryRecord("c", [3]);
        var output = RepeatedRecord.Unpack(RepeatedRecord.Pack([a,b,a,c,b,c]));
        Assert.AreSame(output[0], output[2]);
        Assert.AreSame(output[1], output[4]);
        Assert.AreSame(output[3], output[5]);
        Assert.AreSame(output[0].Items, output[1].Items);
        var loop = new ImmutableChain([]);
        loop.Links.Add(loop);
        Assert.ThrowsException<InvalidDataException>(() => Chain.Pack(loop));
        Assert.ThrowsException<InvalidDataException>(() => Chain.Pack(loop, new byte[128]));
        Assert.ThrowsException<InvalidDataException>(() => Chain.Unpack([1,1,1,0,0,0,2,1,0,0,0]));
    }

    [TestMethod]
    public void TupleAndKeyValuePair()
    {
        Assert.AreEqual((1, "two", -3L), Triple.Unpack(Triple.Pack((1, "two", -3L))));
        var item = new PairWithNames { Range = (5,8), Owner = ("ä", 42) };
        Assert.AreEqual(item, TupleFields.Unpack(TupleFields.Pack(item)));
        Assert.AreEqual(new KeyValuePair<int,string>(2,"k"), KeyAndText.Unpack(KeyAndText.Pack(new(2,"k"))));
    }

    [TestMethod]
    public void KnownUnionAndSharedConcreteCase()
    {
        var w = new Wand();
        w.Next = w;
        var list = UnionItems.Unpack(UnionItems.Pack([new Blade(17), w, null!, w]));
        Assert.AreEqual(new Blade(17), list[0]);
        Assert.IsNull(list[2]);
        Assert.AreSame(list[1], list[3]);
        Assert.AreSame(list[1], ((Wand)list[1]).Next);
        var payload = SharedUnion.Pack(w, w);
        SharedUnion.Unpack(payload, out var item, out var concrete);
        Assert.AreSame(item, concrete);
        Assert.IsNull(Item.Unpack([0,0]));
        Assert.ThrowsException<InvalidDataException>(() => Item.Pack(new UnknownItem(1)));
        Assert.ThrowsException<InvalidDataException>(() => Item.Unpack([1,0,0]));
        Assert.ThrowsException<InvalidDataException>(() => Item.Unpack([2,0,1]));
    }

    [TestMethod]
    public void CompositeValuesAndBoundaries()
    {
        PairMessage.Unpack(PairMessage.Pack(4, null!), out var number, out var text);
        Assert.AreEqual(4, number);
        Assert.IsNull(text);
        var encoded = GroupMessage.Pack(12, "hello", 3.5f);
        var padded = new byte[GroupMessage.Size(12, "hello", 3.5f) + 1];
        Assert.AreEqual(encoded.Length, GroupMessage.Pack(padded.AsSpan(1), 12, "hello", 3.5f));
        CollectionAssert.AreEqual(encoded, padded[1..]);
        GroupMessage.Unpack(padded.AsSpan(1), out var x, out var y, out var z);
        Assert.AreEqual((12, "hello", 3.5f), (x, y, z));
        Assert.ThrowsException<InvalidDataException>(() => GroupMessage.Unpack([..encoded,0], out _,out _,out _));
        Assert.ThrowsException<InvalidDataException>(() => GroupMessage.Unpack(encoded[..^1], out _,out _,out _));
        Assert.AreEqual(16, FixedGroup.FixedSize);
        FixedGroup.Unpack(FixedGroup.Pack(1,2,3,4),out int a,out int b,out int c,out int d);
        Assert.AreEqual((1,2,3,4), (a,b,c,d));
    }

    [TestMethod]
    public void ArgumentsShareReferencesAndOneBudget()
    {
        int[] values = [10,20];
        var payload = MixedGroup.Pack("", -1, 0, 1, 2, "text", values, values);
        MixedGroup.Unpack(payload, out _,out _,out _,out _,out _,out var text,out var first,out var second,8);
        Assert.AreEqual("text", text);
        Assert.AreSame(first, second);
        Assert.ThrowsException<CollectionLimitException>(() =>
            MixedGroup.Unpack(payload,out _,out _,out _,out _,out _,out _,out _,out _,7));
    }
}
