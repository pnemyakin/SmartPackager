using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using SP.Benchmarks;
using SP.WireTests;
using static SmartPackager.Generated.SP_WireTestsPacks;

[assembly: PackRoot(typeof(PlayerData), "LivePlayer")]
[assembly: PackRoot(typeof(WorldChunk), "LiveWorld")]
[assembly: PackRoot(typeof(Snapshot), "LiveSnapshot")]
[assembly: PackRoot(typeof(StateWithProperties), "LiveProperty")]
[assembly: PackRoot(typeof(List<int>), "LiveList")]
[assembly: PackRoot(typeof(Overlay), "LiveOverlay")]

namespace SP.WireTests;

public sealed class Snapshot
{
    public PlayerData? Player;
    public List<long>? Stats;
    public bool Valid;
}
public sealed class StateWithProperties { public int[]? Values { get; set; } }
public sealed class Overlay
{
    public List<byte>? Bytes;
    public int[]? More;
}

[TestClass]
public sealed class ReuseTests
{
    private static PlayerData Player(int seed, int count) => new()
    {
        Health = 80 + seed, Id = seed, Inventory = Enumerable.Range(1 + seed, count).ToArray(),
        Name = "Alex" + seed, Position = new() { X = seed, Y = -seed, Z = 7 }
    };

    [TestMethod]
    public void PlayerAndInventoryReuseWhenSizeMatches()
    {
        Assert.IsTrue(LivePlayer.SupportsReuse);
        var original = Player(1, 50);
        var existing = original;
        var values = existing.Inventory;
        var encoded = LivePlayer.Pack(Player(2, 50));
        LivePlayer.UnpackInto(encoded, ref existing);
        Assert.AreSame(original, existing);
        Assert.AreSame(values, existing.Inventory);
        CollectionAssert.AreEqual(encoded, LivePlayer.Pack(existing));
        LivePlayer.UnpackInto(LivePlayer.Pack(Player(9, 2)), ref existing);
        Assert.AreSame(original, existing);
        Assert.AreNotSame(values, existing.Inventory);
        Assert.AreEqual(10, existing.Inventory![0]);
        LivePlayer.UnpackInto([0], ref existing);
        Assert.IsNull(existing);
        LivePlayer.UnpackInto(encoded, ref existing!);
        Assert.IsNotNull(existing);
        Assert.AreNotSame(original, existing);
        CollectionAssert.AreEqual(encoded, LivePlayer.Pack(existing));
    }

    [TestMethod]
    public void WorldChunkRequiresExactDimensions()
    {
        Assert.IsTrue(LiveWorld.SupportsReuse);
        var height = new int[16,16];
        var light = new float[256];
        var existing = new WorldChunk { HeightMap = height, LightMap = light };
        var original = existing;
        var update = new WorldChunk { Biome = "tundra", HeightMap = new int[16,16], LightMap = new float[256] };
        update.HeightMap[3,4] = -55;
        update.LightMap[56] = 45.25f;
        LiveWorld.UnpackInto(LiveWorld.Pack(update), ref existing);
        Assert.AreSame(original, existing);
        Assert.AreSame(height, existing.HeightMap);
        Assert.AreSame(light, existing.LightMap);
        Assert.AreEqual(-55, height[3,4]);
        Assert.AreEqual(45.25f, light[56]);
        update.HeightMap = new int[8,32];
        update.LightMap = null;
        LiveWorld.UnpackInto(LiveWorld.Pack(update), ref existing);
        Assert.AreNotSame(height, existing.HeightMap);
        Assert.AreEqual(32, existing.HeightMap!.GetLength(1));
        Assert.IsNull(existing.LightMap);
        update.HeightMap = new int[0,16];
        LiveWorld.UnpackInto(LiveWorld.Pack(update), ref existing);
        var empty = existing.HeightMap;
        LiveWorld.UnpackInto(LiveWorld.Pack(update), ref existing);
        Assert.AreSame(empty, existing.HeightMap);
    }

    [TestMethod]
    public void NestedFieldsAndListCapacity()
    {
        var before = new Snapshot { Player = Player(1, 5), Stats = new List<long>(64) { 0 } };
        var existing = before;
        var player = existing.Player;
        var inventory = player!.Inventory;
        var stats = existing.Stats;
        var bytes = LiveSnapshot.Pack(new Snapshot { Player = Player(3,5), Stats = [9, 8, 7], Valid = true });
        LiveSnapshot.UnpackInto(bytes, ref existing);
        Assert.IsTrue(LiveSnapshot.SupportsReuse);
        Assert.AreSame(before, existing);
        Assert.AreSame(player, existing.Player);
        Assert.AreSame(inventory, player.Inventory);
        Assert.AreSame(stats, existing.Stats);
        Assert.AreEqual(64, existing.Stats!.Capacity);
        CollectionAssert.AreEqual(bytes, LiveSnapshot.Pack(existing));
        List<int> list = new(8) { 4, 5, 6 };
        var target = list;
        LiveList.UnpackInto(LiveList.Pack([8]), ref target);
        Assert.AreSame(list, target);
        CollectionAssert.AreEqual(new List<int> { 8 }, target);
        LiveList.UnpackInto(LiveList.Pack(Enumerable.Range(0, 10).ToList()), ref target);
        Assert.AreNotSame(list, target);
    }

    [TestMethod]
    public void InvalidInputNeverPartiallyUpdatesDestination()
    {
        var original = new Snapshot { Player = Player(2, 10), Stats = new(8) { 10, 4 }, Valid = true };
        var dest = original;
        var inventory = original.Player!.Inventory;
        var stats = original.Stats;
        byte[] before = LiveSnapshot.Pack(original);
        byte[] update = LiveSnapshot.Pack(new Snapshot { Player = Player(7, 10), Stats = [1, 2, 3], Valid = false });
        for (int i = 0; i < update.Length; ++i)
            Assert.ThrowsException<InvalidDataException>(() => LiveSnapshot.UnpackInto(update.AsSpan(0, i), ref dest));
        Assert.ThrowsException<InvalidDataException>(() => LiveSnapshot.UnpackInto([..update, 0], ref dest));
        Assert.ThrowsException<CollectionLimitException>(() => LiveSnapshot.UnpackInto(update, ref dest, 63));
        update[^1] = 2;
        Assert.ThrowsException<InvalidDataException>(() => LiveSnapshot.UnpackInto(update, ref dest));
        Assert.AreSame(original, dest);
        Assert.AreSame(stats, dest.Stats);
        Assert.AreSame(inventory, dest.Player!.Inventory);
        CollectionAssert.AreEqual(before, LiveSnapshot.Pack(dest));
    }

    [TestMethod]
    public void MessageAliasingPriorStorageForcesReplacement()
    {
        var encoded = LiveOverlay.Pack(new Overlay { Bytes = [9, 8, 7, 6], More = [12, 13] });
        var existing = new Overlay { Bytes = new(encoded), More = new int[2] };
        var storage = existing.Bytes;
        LiveOverlay.UnpackInto(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(storage), ref existing);
        Assert.AreNotSame(storage, existing.Bytes);
        CollectionAssert.AreEqual(encoded, storage.ToArray());
        CollectionAssert.AreEqual(encoded, LiveOverlay.Pack(existing));
    }

    [TestMethod]
    public void CyclesAndPropertySettersUseCompleteReplacement()
    {
        Assert.IsFalse(ObjectGraph.SupportsReuse);
        var old = new Container { A = 10 };
        var dest = old;
        var value = new Container { A = 20 };
        value.Back = value;
        byte[] update = ObjectGraph.Pack(value);
        Assert.ThrowsException<InvalidDataException>(() => ObjectGraph.UnpackInto([..update,0], ref dest));
        Assert.AreSame(old, dest);
        ObjectGraph.UnpackInto(update, ref dest);
        Assert.AreNotSame(old, dest);
        Assert.AreSame(dest, dest.Back);
        Assert.AreEqual(10, old.A);
        Assert.IsFalse(LiveProperty.SupportsReuse);
        var prior = new StateWithProperties { Values = [7] };
        var target = prior;
        LiveProperty.UnpackInto(LiveProperty.Pack(new StateWithProperties { Values = [9] }), ref target);
        Assert.AreNotSame(prior, target);
        Assert.AreEqual(9, target.Values![0]);
    }
}
