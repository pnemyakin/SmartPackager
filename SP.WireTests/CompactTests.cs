using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using SP.WireTests;
using static SmartPackager.Generated.SP_WireTestsPacks;

[assembly: PackRoot(typeof(VarInt), "UnsignedBits")]
[assembly: PackRoot(typeof(Delta), "SignedValue")]
[assembly: PackRoot(typeof(ReadingRange), "Ranges", Compatible = true)]
[assembly: PackRoot(typeof(Tiny), "TinyValue")]
[assembly: PackRoot(typeof(BitFlags), "BooleanBits")]
[assembly: PackRoot(typeof(PackedState), "CompactState", Compatible = true)]
[assembly: PackRoot(typeof(PackedInventory), "InventoryNumbers")]
[assembly: PackRoot(typeof(UnpackedInventory), "PlainInventory")]
[assembly: PackRoot(typeof(Wide), "FullWidth")]
[assembly: PackRoot(typeof(SharedNumbers), "MixedNumbers", Compatible = true)]

namespace SP.WireTests;

public struct VarInt { [PackVarInt] public int Value; }
public struct Delta { [PackZigZag] public long Value; }
public struct ReadingRange
{
    [PackRange(-10,90)] public int Value;
    [PackRange(-100, 200)] public long Wide;
}
public struct Tiny { [PackRange(0,100)] public int Health; }
public struct Wide { [PackRange(long.MinValue, long.MaxValue)] public long Value; }
public struct BitFlags { [PackBits] public bool[] Flags; }
public struct PackedInventory { [PackVarInt] public int[] Items; }
public struct UnpackedInventory { public int[] Items; }
public struct SharedNumbers
{
    public int[] A;
    [PackVarInt] public int[] B;
    [PackZigZag] public int[] C;
}

public sealed class PackedState
{
    [PackVarInt] public int[]? Inventory;
    [PackVarInt] public uint[]? Ids;
    [PackZigZag] public int Temperature;
    [PackZigZag] public long[]? Differences;
    [PackVarInt] public ulong Revision;
    [PackRange(0,100)] public int Health;
    [PackBits] public bool[]? Flags;
}

[TestClass]
public sealed class CompactTests
{
    [TestMethod]
    public void VarIntBoundariesAndMalformedEncodings()
    {
        foreach ((int value, byte[] bytes) in new (int, byte[])[]
        {
            (0, [0]), (1, [1]), (127, [127]), (128, [128,1]), (16384, [128,128,1]),
            (-1, [255,255,255,255,15]), (int.MinValue, [128,128,128,128,8])
        })
        {
            Assert.AreEqual(bytes.Length, UnsignedBits.Size(new() { Value = value }));
            CollectionAssert.AreEqual(bytes, UnsignedBits.Pack(new() { Value = value }));
            Assert.AreEqual(value, UnsignedBits.Unpack(bytes).Value);
        }
        foreach (byte[] bytes in new byte[][] { [], [128], [128,0], [129,0], [255,255,255,255,16], [128,128,128,128,128,1] })
            Assert.ThrowsException<InvalidDataException>(() => UnsignedBits.Unpack(bytes));
        Assert.ThrowsException<InvalidDataException>(() => SignedValue.Unpack([255,255,255,255,255,255,255,255,255,2]));
    }

    [TestMethod]
    public void ZigZagAndRangePreserveExtremes()
    {
        foreach (long value in new[] { long.MinValue, -333L, -1, 0, 1, 333, long.MaxValue })
        {
            Assert.AreEqual(value, SignedValue.Unpack(SignedValue.Pack(new() { Value = value })).Value);
            Assert.AreEqual(value, FullWidth.Unpack(FullWidth.Pack(new() { Value = value })).Value);
        }
        CollectionAssert.AreEqual(new byte[] { 1 }, SignedValue.Pack(new() { Value = -1 }));
        Assert.AreEqual(1, TinyValue.FixedSize);
        Assert.AreEqual(3, Ranges.FixedSize);
        CollectionAssert.AreEqual(new byte[] { 0, 44, 1 }, Ranges.Pack(new() { Value = -10, Wide = 200 }));
        var x = new ReadingRange { Value = 90, Wide = -100 };
        Assert.AreEqual(x, Ranges.Compatible.Unpack(Ranges.Compatible.Pack(x)));
        Assert.ThrowsException<InvalidDataException>(() => Ranges.Unpack([101,0,0]));
        Assert.ThrowsException<InvalidDataException>(() => Ranges.Unpack([90,45,1]));
        Assert.ThrowsException<InvalidDataException>(() => TinyValue.Pack(new() { Health = -1 }));
        Assert.ThrowsException<InvalidDataException>(() => TinyValue.Pack(new() { Health = 101 }, new byte[1]));
        Assert.ThrowsException<InvalidDataException>(() => Ranges.Compatible.Pack(new() { Wide = -101 }));
    }

    [TestMethod]
    public void BitPaddingAndCollectionBudgets()
    {
        bool[] flags = [true, false, false, true, true, false, false, true, true];
        var bytes = BooleanBits.Pack(new() { Flags = flags });
        CollectionAssert.AreEqual(new byte[] { 1,9,0,0,0,153,1 }, bytes);
        CollectionAssert.AreEqual(flags, BooleanBits.Unpack(bytes, 9).Flags);
        Assert.ThrowsException<CollectionLimitException>(() => BooleanBits.Unpack(bytes, 8));
        bytes[^1] |= 128;
        Assert.ThrowsException<InvalidDataException>(() => BooleanBits.Unpack(bytes));
        Assert.AreEqual(0, BooleanBits.Unpack([1,0,0,0,0]).Flags.Length);
        Assert.IsNull(BooleanBits.Unpack([0]).Flags);
    }

    [TestMethod]
    public void SameArrayUnderDifferentRepresentations()
    {
        int[] values = [-1, 0, 123, 1234];
        foreach (var model in new[] { new SharedNumbers { A = values, B = values, C = values },
                     new SharedNumbers { B = values, C = values } })
        {
            var decoded = MixedNumbers.Unpack(MixedNumbers.Pack(model));
            Assert.AreSame(decoded.B, decoded.C);
            if (model.A != null) Assert.AreSame(decoded.A, decoded.B);
            var doc = MixedNumbers.Compatible.Unpack(MixedNumbers.Compatible.Pack(model));
            Assert.AreSame(doc.B, doc.C);
            if (model.A != null) Assert.AreSame(doc.A, doc.B);
        }
    }

    [TestMethod]
    public void WidthIsOptInAndPartOfTheSchema()
    {
        var items = Enumerable.Range(100,50).ToArray();
        var compact = InventoryNumbers.Pack(new() { Items = items });
        Assert.AreEqual(5 + 72, compact.Length);
        Assert.AreEqual(5 + 200, PlainInventory.Pack(new() { Items = items }).Length);
        StringAssert.Contains(InventoryNumbers.Schema, "PackVarInt");
        Assert.IsFalse(PlainInventory.Schema.Contains("PackVarInt"));
        CollectionAssert.AreEqual(items, InventoryNumbers.Unpack(compact).Items);
        Assert.ThrowsException<CollectionLimitException>(() => InventoryNumbers.Unpack(compact, 199));
        Assert.ThrowsException<InvalidDataException>(() => InventoryNumbers.Unpack(compact[..^1]));
        Assert.ThrowsException<InvalidDataException>(() => InventoryNumbers.Unpack([1, 255, 255, 255, 127]));
    }

    [TestMethod]
    public void MixedArraysAndDocumentStorage()
    {
        PackedState state = new()
        {
            Differences = [long.MinValue, 0, long.MaxValue], Flags = [true, false, true], Inventory = [0, -1, 250],
            Health = 91, Ids = [0, uint.MaxValue], Revision = ulong.MaxValue, Temperature = int.MinValue
        };
        var bytes = CompactState.Pack(state);
        var doc = CompactState.Compatible.Pack(state);
        CollectionAssert.AreEqual(bytes, CompactState.Pack(CompactState.Unpack(bytes)));
        CollectionAssert.AreEqual(bytes, CompactState.Pack(CompactState.Compatible.Unpack(doc)));
        Assert.AreEqual(bytes.Length, CompactState.Size(state));
    }
}
