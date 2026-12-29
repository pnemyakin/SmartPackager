using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using SP.WireTests;
using static SmartPackager.Generated.SP_WireTestsPacks;

[assembly: PackCodec(typeof(Pocket<>), typeof(PocketCodec<>), 2, lifetime: PayloadLifetime.Independent)]
[assembly: PackCodec(typeof(Entry<,>), typeof(EntryCodec<,>), 1, lifetime: PayloadLifetime.Independent)]
[assembly: PackRoot(typeof(Pocket<int>), "IntPocket", Compatible = true)]
[assembly: PackRoot(typeof(Pocket<InventoryRecord>), "ObjectPocket")]
[assembly: PackRoot(typeof(Entry<int, string>), "TwoTypes")]
[assembly: PackRoot(typeof(PocketLink), "RecursiveCodec")]
[assembly: PackGroup("WithSibling", typeof(Pocket<InventoryRecord>), typeof(int[]))]

namespace SP.WireTests;

public sealed class Pocket<T> : List<T> { }
public sealed class PocketLink { public Pocket<PocketLink>? Items; }
public readonly record struct Entry<K,V>(K Key, V Value);

public static class PocketCodec<T>
{
    public static int Measure(ref MeasureContext c, Pocket<T> value, WireCodec<T> item)
    {
        if (!c.Begin(value, out int size)) return size;
        c.Reserve(value.Count);
        foreach (var e in value) size = checked(size + item.Measure(ref c, e));
        c.End();
        return checked(size + 4);
    }

    public static void Write(ref WireWriter w, Pocket<T> value, WireCodec<T> item)
    {
        if (!w.Begin(value)) return;
        w.Reserve(value.Count);
        w.Int32(value.Count);
        foreach (var e in value) item.Write(ref w, e);
        w.End();
    }

    public static Pocket<T> Read(ref WireReader r, WireCodec<T> item)
    {
        if (!r.Begin<Pocket<T>>(out var value)) return value!;
        int count = r.Int32();
        r.ReserveCollection<T>(count, Math.Max(0, item.FixedSize));
        value = new() { Capacity = count };
        r.Register(value);
        for (int i = 0; i < count; ++i) value.Add(item.Read(ref r));
        r.End();
        return value;
    }
}

public static class EntryCodec<K,V>
{
    public static int Measure(ref MeasureContext c, Entry<K,V> v, WireCodec<K> key, WireCodec<V> value) =>
        checked(key.Measure(ref c, v.Key) + value.Measure(ref c, v.Value));

    public static void Write(ref WireWriter w, Entry<K,V> v, WireCodec<K> key, WireCodec<V> value)
    {
        key.Write(ref w, v.Key);
        value.Write(ref w, v.Value);
    }

    public static Entry<K,V> Read(ref WireReader r, WireCodec<K> key, WireCodec<V> value) =>
        new(key.Read(ref r), value.Read(ref r));
}

[TestClass]
public sealed class GenericTests
{
    [TestMethod]
    public void OpenGenericCanComposeArbitraryGeneratedElementCodecs()
    {
        var items = new Pocket<int> { 1, 2, 3 };
        var encoded = IntPocket.Pack(items);
        CollectionAssert.AreEqual(items, IntPocket.Unpack(encoded, 12));
        Assert.ThrowsException<CollectionLimitException>(() => IntPocket.Unpack(encoded, 11));
        CollectionAssert.AreEqual(items, IntPocket.Compatible.Unpack(IntPocket.Compatible.Pack(items)));
        Assert.IsNull(IntPocket.Unpack(IntPocket.Pack(null!)));
        var entry = new Entry<int,string>(42, "абв");
        Assert.AreEqual(entry, TwoTypes.Unpack(TwoTypes.Pack(entry)));
        StringAssert.Contains(TwoTypes.Schema, "utf8:i32:-1");
    }

    [TestMethod]
    public void ElementCodecUsesParentReferenceAndAllocationContext()
    {
        InventoryRecord record = new("A", [4, 5]);
        Pocket<InventoryRecord> items = [record, record];
        var bytes = WithSibling.Pack(items, record.Items);
        WithSibling.Unpack(bytes, out var copy, out var data);
        Assert.AreSame(copy[0], copy[1]);
        Assert.AreSame(copy[0].Items, data);
        StringAssert.Contains(ObjectPocket.Schema, "InventoryRecord.Items");
        var node = new PocketLink { Items = [] };
        node.Items.Add(node);
        var restored = RecursiveCodec.Unpack(RecursiveCodec.Pack(node));
        Assert.AreSame(restored, restored.Items![0]);
    }
}
