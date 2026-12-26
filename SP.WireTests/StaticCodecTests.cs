using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using SP.WireTests;
using static SmartPackager.Generated.SP_WireTestsPacks;

[assembly: PackRoot(typeof(FixedPacket), "FixedPacketCodec")]
[assembly: PackRoot(typeof(Reading), "SampleCodec")]
[assembly: PackRoot(typeof(Attachment), "AttachmentCodec")]
[assembly: PackRoot(typeof(AttachmentPair), "PairCodec")]
[assembly: PackRoot(typeof(Attachment[]), "ManyCodec")]
[assembly: PackRoot(typeof(int[]), "ItemsCodec")]
[assembly: PackRoot(typeof(FixedPacket[,]), "GridCodec")]
[assembly: PackRoot(typeof(List<FixedPacket>), "ListCodec")]
[assembly: PackRoot(typeof(bool[]), "FlagsCodec")]
[assembly: PackRoot(typeof(int[,]), "MatrixCodec")]
[assembly: PackRoot(typeof(NamedPairs), "NamedCodec")]
[assembly: PackRoot(typeof(DynamicPair), "DynamicCodec")]

namespace SP.WireTests;

public struct Point
{
    public short X;
    public short Y;
}

public struct FixedPacket
{
    public byte A;
    public Point B { get; set; }
    public int C;
}

public sealed class Reading
{
    private FixedPacket _point;
    internal int Gets;
    internal int Sets;
    public int A;
    public FixedPacket B { get { Gets++; return _point; } set { Sets++; _point = value; } }
    public string? C;
}

public class Attachment
{
    // A user member with this name must not hide the runtime type test.
    public new Type GetType() => typeof(Attachment);
    public int[]? Items;
    public string? Name;
    public float[]? Weights;
}

public sealed class Tag<T> { public int Value; }

public sealed class NamedPairs
{
    public Tag<(int X, int Y)>? First;
    public Tag<(int Width, int Height)>? Second;
}

public sealed class DynamicPair
{
    public Tag<dynamic>? First;
    public Tag<object>? Second;
}

public sealed class ExtendedAttachment : Attachment { public int Extra; }
public sealed class AttachmentPair { public Attachment? A, B; }

[TestClass]
public sealed class StaticCodecTests
{
    private static FixedPacket Packet => new() { A = 1, B = new() { X = 0x0302, Y = 0x0504 }, C = 0x09080706 };

    [TestMethod]
    public void FixedAggregatesUseWireOffsetsAndCheckTheWholeSpan()
    {
        WireCodec<FixedPacket> common = FixedPacketCodec;
        Assert.AreEqual(9, common.FixedSize);
        Assert.AreEqual(9, FixedPacketCodec.Size(Packet));
        Assert.AreEqual("010203040506070809", Convert.ToHexString(common.Pack(Packet)));
        byte[] destination = Enumerable.Repeat((byte)0xab, 20).ToArray();
        Assert.AreEqual(9, FixedPacketCodec.Pack(Packet, destination.AsSpan(3)));
        Assert.AreEqual(0xab, destination[2]);
        Assert.AreEqual(0xab, destination[12]);
        var read = common.Unpack(destination.AsSpan(3, 9), 0);
        Assert.AreEqual(Packet.B.Y, read.B.Y);
        Assert.AreEqual(Packet.C, read.C);
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => common.Unpack(destination.AsSpan(3, 9), -1));
        Assert.ThrowsException<InvalidDataException>(() => FixedPacketCodec.Unpack(destination.AsSpan(3, 10)));
        Assert.ThrowsException<InvalidDataException>(() => common.Unpack(destination.AsSpan(3, 8)));
        Assert.ThrowsException<InvalidDataException>(() => FixedPacketCodec.Pack(Packet, destination.AsSpan(0, 8)));
    }

    [TestMethod]
    public void CombiningBlocksPreservesPropertyAccessAndMemberOrder()
    {
        var input = new Reading { A = 42, B = Packet, C = "я" };
        Assert.AreEqual(20, SampleCodec.Size(input));
        Assert.AreEqual(0, input.Gets);
        var bytes = SampleCodec.Pack(input);
        Assert.AreEqual(1, input.Gets);
        Assert.AreEqual("012A00000001020304050607080902000000D18F", Convert.ToHexString(bytes));
        var read = SampleCodec.Unpack(bytes);
        Assert.AreEqual(1, read.Sets);
        Assert.AreEqual(Packet.C, read.B.C);
        Assert.AreEqual("я", read.C);
    }

    [TestMethod]
    public void TreeAndComposableOperationsAgreeOnBytesAndValidateMalformedInput()
    {
        var data = new Attachment { Items = [42, -4], Name = "Ж🌍", Weights = [0.5f, 1, 2] };
        WireCodec<Attachment> common = AttachmentCodec;
        var encoded = common.Pack(data);
        MeasureContext c = default;
        Assert.AreEqual(encoded.Length, common.Measure(ref c, data));
        Assert.AreEqual(encoded.Length, AttachmentCodec.Size(data));
        byte[] check = new byte[encoded.Length];
        var w = new WireWriter(check);
        common.Write(ref w, data);
        w.AssertSize(check.Length);
        CollectionAssert.AreEqual(encoded, check);
        var read = common.Unpack(check, 20);
        CollectionAssert.AreEqual(data.Weights, read.Weights);
        CollectionAssert.AreEqual(data.Items, read.Items);
        Assert.AreEqual(data.Name, read.Name);
        Assert.ThrowsException<CollectionLimitException>(() => AttachmentCodec.Unpack(check, 19));
        Assert.ThrowsException<InvalidDataException>(() => common.Unpack([.. check, 0]));
        for (int i = 0; i < check.Length; ++i)
        {
            Assert.ThrowsException<InvalidDataException>(() => common.Unpack(check.AsSpan(0, i)));
            Assert.ThrowsException<InvalidDataException>(() => AttachmentCodec.Pack(data, check.AsSpan(0, i)));
        }
        foreach (byte tag in new byte[] { 2, 3, 255 })
        {
            Assert.ThrowsException<InvalidDataException>(() => AttachmentCodec.Unpack([tag, 1, 0, 0, 0]));
            Assert.ThrowsException<InvalidDataException>(() => common.Unpack([1, tag, 1, 0, 0, 0]));
        }
        Assert.IsNull(common.Unpack([0]));
        Assert.AreEqual(1, common.Size(null!));
        Assert.ThrowsException<InvalidDataException>(() => common.Size(new ExtendedAttachment()));
        Assert.ThrowsException<InvalidDataException>(() => AttachmentCodec.Pack(new ExtendedAttachment(), check));
        Assert.ThrowsException<InvalidDataException>(() => ItemsCodec.Unpack([1, 1, 0, 0, 1]));
        Assert.ThrowsException<InvalidDataException>(() => ItemsCodec.Unpack([1, 255, 255, 255, 255]));
    }

    [TestMethod]
    public void SharedContextCanReuseAnObjectEvenWhenItIsAnIndependentRoot()
    {
        var value = new Attachment { Items = [7], Weights = [] };
        MeasureContext c = default;
        int n = AttachmentCodec.Measure(ref c, value);
        Assert.AreEqual(5, AttachmentCodec.Measure(ref c, value));
        Assert.AreEqual(5, ItemsCodec.Measure(ref c, value.Items));
        byte[] bytes = new byte[n + 10];
        var w = new WireWriter(bytes);
        AttachmentCodec.Write(ref w, value);
        AttachmentCodec.Write(ref w, value);
        ItemsCodec.Write(ref w, value.Items);
        w.AssertSize(bytes.Length);
        Assert.AreEqual("02010000000202000000", Convert.ToHexString(bytes.AsSpan(n)));
        var r = new WireReader(bytes);
        var first = AttachmentCodec.Read(ref r);
        Assert.AreSame(first, AttachmentCodec.Read(ref r));
        Assert.AreSame(first.Items, ItemsCodec.Read(ref r));
        r.Finish();
    }

    [TestMethod]
    public void CollectionBlocksUseWireSizesAndKeepElementValidation()
    {
        var list = new List<FixedPacket> { Packet, Packet };
        byte[] bytes = ListCodec.Pack(list);
        Assert.AreEqual("0102000000010203040506070809010203040506070809", Convert.ToHexString(bytes));
        CollectionAssert.AreEqual(list, ListCodec.Unpack(bytes));
        Assert.ThrowsException<InvalidDataException>(() => ListCodec.Unpack(bytes.AsSpan(0, bytes.Length - 1)));
        Assert.ThrowsException<InvalidDataException>(() => ListCodec.Pack(list, new byte[bytes.Length - 1]));
        Assert.ThrowsException<CollectionLimitException>(() => ListCodec.Unpack(bytes, 17));
        var grid = new FixedPacket[,] { { Packet, Packet } };
        byte[] matrix = GridCodec.Pack(grid);
        Assert.AreEqual("010100000002000000010203040506070809010203040506070809", Convert.ToHexString(matrix));
        Assert.AreEqual(Packet, GridCodec.Unpack(matrix)[0, 1]);
        CollectionAssert.AreEqual(new[] { false, true }, FlagsCodec.Unpack([1, 2, 0, 0, 0, 0, 1]));
        Assert.ThrowsException<InvalidDataException>(() => FlagsCodec.Unpack([1, 2, 0, 0, 0, 0, 2]));
        int[] differentRuntimeType = (int[])(object)new uint[] { 1 };
        Assert.ThrowsException<InvalidDataException>(() => ItemsCodec.Size(differentRuntimeType));
        Assert.ThrowsException<InvalidDataException>(() => ItemsCodec.Pack(differentRuntimeType, new byte[9]));
    }

    [TestMethod]
    public void EmptyRectanglesStillCheckEveryDimension()
    {
        foreach (var grid in new[] { new int[0, 3], new int[2, 0] })
        {
            var decoded = MatrixCodec.Unpack(MatrixCodec.Pack(grid), 0);
            Assert.AreEqual(grid.GetLength(0), decoded.GetLength(0));
            Assert.AreEqual(grid.GetLength(1), decoded.GetLength(1));
        }
        var packets = GridCodec.Unpack(GridCodec.Pack(new FixedPacket[2, 0]), 0);
        Assert.AreEqual(2, packets.GetLength(0));
        Assert.AreEqual(0, packets.GetLength(1));
        var nonZero = (int[,])Array.CreateInstance(typeof(int), [1, 2], [1, -1]);
        Assert.ThrowsException<InvalidDataException>(() => MatrixCodec.Size(nonZero));
        Assert.ThrowsException<InvalidDataException>(() => MatrixCodec.Pack(nonZero, new byte[17]));
        Assert.ThrowsException<InvalidDataException>(() => MatrixCodec.Unpack([1, 0, 0, 0, 0, 1, 0, 0, 1]));
        Assert.ThrowsException<InvalidDataException>(() => MatrixCodec.Unpack([1, 0, 0, 0, 0, 255, 255, 255, 255]));
        Assert.ThrowsException<InvalidDataException>(() => MatrixCodec.Unpack([1, 2, 0, 0, 0, 0, 0, 0, 1]));
    }

    [TestMethod]
    public void DifferentSourceSpellingsCanShareTheSameRuntimeIdentity()
    {
        var tuple = new Tag<(int, int)> { Value = 41 };
        var dynamicArgument = new Tag<object> { Value = 42 };
        var named = RoundTrip(NamedCodec, new NamedPairs { First = tuple, Second = tuple });
        Assert.AreSame(named.First, named.Second);
        Assert.AreEqual(41, named.Second!.Value);
        var other = RoundTrip(DynamicCodec, new DynamicPair { First = dynamicArgument, Second = dynamicArgument });
        Assert.AreSame(other.First, other.Second);
        Assert.AreEqual(42, other.Second!.Value);

        static T RoundTrip<T>(WireCodec<T> codec, T value)
        {
            var bytes = codec.Pack(value);
            byte[] buffer = new byte[bytes.Length];
            var w = new WireWriter(buffer);
            codec.Write(ref w, value);
            w.AssertSize(bytes.Length);
            CollectionAssert.AreEqual(bytes, buffer);
            return codec.Unpack(bytes);
        }
    }

    [TestMethod]
    public void RepeatedTypesAndCollectionsKeepReferenceIdentity()
    {
        int[] shared = [4, 5];
        var first = new Attachment { Items = shared };
        var second = new Attachment { Items = shared };
        var pair = PairCodec.Unpack(PairCodec.Pack(new() { A = first, B = second }));
        Assert.AreNotSame(pair.A, pair.B);
        Assert.AreSame(pair.A!.Items, pair.B!.Items);
        var many = ManyCodec.Unpack(ManyCodec.Pack([first, second, first]));
        Assert.AreSame(many[0], many[2]);
        Assert.AreSame(many[0].Items, many[1].Items);
        Assert.IsNull(AttachmentCodec.Unpack(AttachmentCodec.Pack(new Attachment())).Items);
    }
}
