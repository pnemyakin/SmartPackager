using System.Runtime.InteropServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using SmartPackager.Automatic;
using SP.Contracts;
using SP.WireTests;
using static SmartPackager.Generated.SP_WireTestsPacks;

[assembly: PackRoot(typeof(Scalars), "Numbers")]
[assembly: PackRoot(typeof(string), "Utf8")]
[assembly: PackRoot(typeof(Large[]), "SmallFormat")]
[assembly: PackCodec(typeof(Large), typeof(EmptyCodec), 1, -1, PayloadLifetime.Independent)]
[assembly: PackRoot(typeof(Padded), "Layout")]
[assembly: PackRoot(typeof(Container), "ObjectGraph")]
[assembly: PackRoot(typeof(byte[][]), "Blocks")]
[assembly: PackRoot(typeof(int?[,][]), "Mixed")]
[assembly: PackRoot(typeof(List<string>), "Names")]
[assembly: PackRoot(typeof(External), "Private")]
[assembly: PackRoot(typeof(Flag?), "Option")]
[assembly: PackRoot(typeof(bool), "Bool")]
[assembly: PackRoot(typeof(int[,]), "Rectangle")]
[assembly: PackRoot(typeof(Borrowed), "View")]
[assembly: PackRoot(typeof(Broken), "BadSize")]
[assembly: PackRoot(typeof(ClaimedSize), "Variable")]
[assembly: PackRoot(typeof(ClaimedSize[]), "VariableArray")]
[assembly: PackCodec(typeof(ClaimedSize), typeof(ClaimedSizeCodec), 1)]
[assembly: PackCodec(typeof(Broken), typeof(BrokenCodec), 1, 2)]
[assembly: PackRoot(typeof(ParentData), "Base")]

namespace SP.WireTests;

public enum Flag : sbyte { Reverse = -2, Forward = 2 }

[StructLayout(LayoutKind.Sequential, Pack = 8)]
public struct Padded
{
    public int Z;
    public byte A;
    [NotPack] public long Skip;
}

public struct Scalars
{
    public bool A;
    public byte B;
    public sbyte C;
    public char D;
    public short E;
    public ushort F;
    public int G;
    public uint H;
    public long I;
    public ulong J;
    public float K;
    public double L;
    public Guid M;
    public TimeSpan N;
    public DateTime O;
    public Flag P;
}

public class ParentData { public int A; public virtual int Score { get; set; } }
public sealed class Container : ParentData
{
    public new int A;
    public override int Score { get; set; }
    public Container? Back;
    public List<Container>? Entries;
    public Container? First;
    public string? Text;
}

public ref struct Borrowed { public BorrowedBytes Bytes; }

[StructLayout(LayoutKind.Sequential, Size = 512)]
public struct Large { public int Value; }
public static class EmptyCodec
{
    public static int Measure(ref MeasureContext c, Large value) => 0;
    public static void Write(ref WireWriter writer, Large value) { }
    public static Large Read(scoped ref WireReader reader) => default;
}

public readonly record struct ClaimedSize(int Count);
public static class ClaimedSizeCodec
{
    public static int Measure(ref MeasureContext c, ClaimedSize value) => value.Count;
    public static void Write(ref WireWriter writer, ClaimedSize value) => throw new AssertFailedException();
    public static ClaimedSize Read(scoped ref WireReader reader) => throw new AssertFailedException();
}

public struct Broken;
public static class BrokenCodec
{
    public static void Write(ref WireWriter writer, Broken _) => writer.Take(1)[0] = 0;
    public static Broken Read(scoped ref WireReader reader) { reader.Take(1); return default; }
}

[TestClass]
public sealed class WireTests
{
    [TestMethod]
    public void RejectNegativeCustomSizesBeforeCombiningOrAllocating()
    {
        Assert.ThrowsException<InvalidDataException>(() => Variable.Size(new(-1)));
        Assert.ThrowsException<InvalidDataException>(() => VariableArray.Size([new(7), new(-4)]));
        Assert.ThrowsException<InvalidDataException>(() => VariableArray.Pack([new(-1)]));
        Assert.ThrowsException<OverflowException>(() => VariableArray.Size([new(int.MaxValue)]));
        Assert.AreEqual(PayloadLifetime.Unknown, VariableArray.Lifetime);
    }

    [TestMethod]
    public void MemberOrderIsOrdinalWithoutPadding()
    {
        var value = new Padded { A = 0x7f, Skip = long.MaxValue, Z = 0x12345678 };
        Assert.AreEqual(5, Layout.FixedSize);
        Assert.AreEqual("7F78563412", Convert.ToHexString(Layout.Pack(value)));
        Assert.AreEqual(0L, Layout.Unpack(Layout.Pack(value)).Skip);
    }

    [TestMethod]
    public void ScalarsPreserveSignedAndFloatingPointBits()
    {
        var value = new Scalars
        {
            A = true, B = 254, C = -128, D = 'Я', E = short.MinValue, F = ushort.MaxValue,
            G = int.MinValue, H = uint.MaxValue, I = long.MinValue, J = ulong.MaxValue,
            K = BitConverter.UInt32BitsToSingle(0x7FC00042), L = -0d,
            M = Guid.NewGuid(), N = TimeSpan.MinValue, O = DateTime.UtcNow, P = Flag.Reverse
        };
        byte[] bytes = Numbers.Pack(value);
        Assert.AreEqual(1 + 1 + 1 + 2 + 2 + 2 + 4 + 4 + 8 + 8 + 4 + 8 + 16 + 8 + 8 + 1, bytes.Length);
        Assert.AreEqual(bytes.Length, Numbers.FixedSize);
        Assert.AreEqual("01FE802F040080FFFF", Convert.ToHexString(bytes[..9]));
        var back = Numbers.Unpack(bytes);
        Assert.AreEqual(0x7FC00042u, BitConverter.SingleToUInt32Bits(back.K));
        Assert.AreEqual(1UL << 63, BitConverter.DoubleToUInt64Bits(back.L));
        Assert.AreEqual(value.M, back.M);
        Assert.AreEqual(value.O.Ticks, back.O.Ticks);
        Assert.AreEqual(DateTimeKind.Unspecified, back.O.Kind);
        Assert.AreEqual(value.N, back.N);
        Assert.AreEqual(value.P, back.P);
        CollectionAssert.AreEqual(bytes, Numbers.Pack(back));
    }

    [TestMethod]
    public void CompositionKeepsIdentityAcrossMembersAndLists()
    {
        var root = new Container { A = 1, Score = 2, First = new Container(), Text = "零🪐" };
        ((ParentData)root).A = -1;
        root.First.Back = root;
        root.Entries = [root.First, new(), new(), root, root.First];
        var bytes = ObjectGraph.Pack(root);
        Assert.AreEqual(bytes.Length, ObjectGraph.Size(root));
        var back = ObjectGraph.Unpack(bytes);
        Assert.AreSame(back, back.Entries![3]);
        Assert.AreSame(back, back.First!.Back);
        Assert.AreSame(back.First, back.Entries[0]);
        Assert.AreSame(back.First, back.Entries[4]);
        Assert.AreEqual(-1, ((ParentData)back).A);
        Assert.AreEqual(1, back.A);
        Assert.AreEqual(2, back.Score);
        Assert.AreEqual(root.Text, back.Text);
        Assert.AreNotSame(back, ObjectGraph.Unpack(bytes));
    }

    [TestMethod]
    public void RepeatedArraysShareStorageInsideOneReadOnly()
    {
        byte[] block = [2, 4, 8];
        var bytes = Blocks.Pack([block, block, [], null!, [1], [1]]);
        var a = Blocks.Unpack(bytes);
        Assert.AreSame(a[0], a[1]);
        Assert.AreNotSame(a[4], a[5]);
        Assert.AreEqual(0, a[2].Length);
        Assert.IsNull(a[3]);
        a[0][0] = 99;
        Assert.AreEqual(2, Blocks.Unpack(bytes)[1][0]);
    }

    [TestMethod]
    public void MixedArraysAndNullables()
    {
        var values = new int?[2, 3][];
        values[1, 2] = [42, null, -1];
        var bytes = Mixed.Pack(values);
        Assert.AreEqual(bytes.Length, Mixed.Size(values));
        var back = Mixed.Unpack(bytes);
        Assert.AreEqual(2, back.GetLength(0));
        Assert.AreEqual(3, back.GetLength(1));
        Assert.IsNull(back[1, 1]);
        CollectionAssert.AreEqual(values[1, 2], back[1, 2]);
        Assert.AreEqual("01FE", Convert.ToHexString(Option.Pack(Flag.Reverse)));
        Assert.IsNull(Option.Unpack([0]));
    }

    [TestMethod]
    public void HandlesOffsetAndNeverReadsPoolTail()
    {
        List<string> value = ["", "Игрок", "🪐", null!];
        byte[] data = Enumerable.Repeat((byte)0xab, 4096).ToArray();
        int len = Names.Pack(value, data.AsSpan(49));
        Assert.AreEqual(Names.Size(value), len);
        CollectionAssert.AreEqual(value, Names.Unpack(data.AsSpan(49, len)));
        Assert.IsTrue(data[0..49].All(x => x == 0xab));
        Assert.IsTrue(data[(49 + len)..].All(x => x == 0xab));
        for (int i = 0; i < len; ++i)
            Assert.ThrowsException<InvalidDataException>(() => Names.Unpack(data.AsSpan(49, i)));
        Assert.ThrowsException<InvalidDataException>(() => Names.Unpack(data.AsSpan(49)));
    }

    [TestMethod]
    public void NestedBorrowedViewAliasesOnlyLogicalBytes()
    {
        var source = new byte[128];
        var n = View.Pack(new Borrowed { Bytes = new BorrowedBytes([4, 5]) }, source.AsSpan(17));
        var v = View.Unpack(source.AsSpan(17, n));
        Assert.AreEqual(PayloadLifetime.Borrowed, View.Lifetime);
        source[22] = 9;
        Assert.IsTrue(v.Bytes.Span.SequenceEqual(new byte[] { 4, 9 }));
        Assert.IsTrue(View.Unpack([0, 0, 0, 0]).Bytes.Span.IsEmpty);
        Assert.ThrowsException<InvalidDataException>(() => { View.Unpack(source.AsSpan(17, n - 1)); });
    }

    [TestMethod]
    public void ReferencedPrivateBaseAndDerivedAreDifferentFields()
    {
        var result = Private.Unpack(Private.Pack(new External(71, 72)));
        Assert.AreEqual(71, result.BaseKey());
        Assert.AreEqual(72, result.Key());
        Assert.AreEqual(SmartPackager.Generated.SP_ContractsPacks.External.Schema, Private.Schema);
    }

    [TestMethod]
    public void ReaderChecksTagsReferencesBoundsAndLengths()
    {
        Assert.ThrowsException<InvalidDataException>(() => Option.Unpack([2]));
        Assert.ThrowsException<InvalidDataException>(() => Bool.Unpack([255]));
        Assert.ThrowsException<InvalidDataException>(() => Blocks.Unpack([1, 1, 0, 0, 0, 2, 1, 0, 0, 0]));
        Assert.ThrowsException<InvalidDataException>(() => Blocks.Unpack([1, 255, 255, 255, 255]));
        Assert.ThrowsException<InvalidDataException>(() => Rectangle.Unpack([1, 0, 0, 0, 1, 1, 0, 0, 0]));
        Assert.ThrowsException<OverflowException>(() => Rectangle.Unpack([1, 0, 0, 1, 0, 0, 0, 1, 0]));
        Assert.ThrowsException<InvalidDataException>(() => Layout.Pack(new Padded(), new byte[4]));
    }

    [TestMethod]
    public void CustomCodecCannotLieAboutSize()
    {
        Assert.ThrowsException<InvalidDataException>(() => BadSize.Pack(new Broken()));
        Assert.ThrowsException<InvalidDataException>(() => BadSize.Unpack([0, 0]));
        Assert.AreEqual(PayloadLifetime.Unknown, BadSize.Lifetime);
    }

    [TestMethod]
    public void RefuseImplicitPolymorphicSlicing()
    {
        ParentData derived = new Container { A = 55 };
        Assert.ThrowsException<InvalidDataException>(() => Base.Size(derived));
        Assert.ThrowsException<InvalidDataException>(() => Base.Pack(derived, new byte[100]));
    }

    [TestMethod]
    public void ConcurrentReadersDoNotShareIdentityMaps()
    {
        Parallel.For(0, 3000, i =>
        {
            var c = new Container { Score = i };
            c.Back = c;
            var back = ObjectGraph.Unpack(ObjectGraph.Pack(c));
            Assert.AreSame(back, back.Back);
            Assert.AreEqual(i, back.Score);
        });
    }

    [TestMethod]
    public void ShortNamesMatchStrictUtf8AtEveryOffsetAndLeaveGuardsIntact()
    {
        var strict = new System.Text.UTF8Encoding(false, true);
        for (int length = 0; length <= 33; ++length)
        {
            // Distinct low bytes catch reversed lanes and incorrect overlapping writes.
            string ascii = new(Enumerable.Range(0, length).Select(i => (char)((37 * i + 13) & 127)).ToArray());
            Verify(ascii);
            for (int i = 0; i < length; ++i)
            {
                foreach (string marker in new[] { "\0", "\u007f", "\u0080", "Я", "水", "🦊" })
                    Verify(ascii[..i] + marker + ascii[(i + 1)..]);
                foreach (char invalid in new[] { '\ud800', '\udfff' })
                {
                    string malformed = ascii[..i] + invalid + ascii[(i + 1)..];
                    Assert.ThrowsException<System.Text.EncoderFallbackException>(
                        () => Utf8.Pack(malformed, new byte[128]));
                }
            }
        }

        void Verify(string value)
        {
            var expected = strict.GetBytes(value);
            int length = sizeof(int) + expected.Length;
            byte[] buffer = Enumerable.Repeat((byte)0xab, length + 19).ToArray();
            int start = 1 + value.Length % 16;
            int used = Utf8.Pack(value, buffer.AsSpan(start, length));
            Assert.AreEqual(length, used);
            Assert.AreEqual(expected.Length, System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(buffer.AsSpan(start)));
            Assert.IsTrue(buffer.AsSpan(start + sizeof(int), expected.Length).SequenceEqual(expected));
            Assert.AreEqual(value, Utf8.Unpack(buffer.AsSpan(start, length)));
            Assert.AreEqual((byte)0xab, buffer[start - 1]);
            Assert.AreEqual((byte)0xab, buffer[start + length]);
            Array.Fill(buffer, (byte)0xcd);
            Assert.ThrowsException<InvalidDataException>(() => Utf8.Pack(value, buffer.AsSpan(start, length - 1)));
            Assert.AreEqual((byte)0xcd, buffer[start - 1]);
            Assert.AreEqual((byte)0xcd, buffer[start + length - 1]);
        }
    }

    [TestMethod]
    public void AsciiPrefixContinuesAtTheExactUtf16Boundary()
    {
        var strict = new System.Text.UTF8Encoding(false, true);
        for (int n = 0; n <= 130; ++n)
        foreach (var suffix in new[] { "", "\0", "🙂", "Ж中🐻я", "\u007f\u0080" })
        {
            string value = new string('A', n) + suffix;
            var expected = strict.GetBytes(value);
            var bytes = Utf8.Pack(value);
            Assert.AreEqual(expected.Length + 4, bytes.Length);
            Assert.AreEqual(expected.Length, System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(bytes));
            Assert.IsTrue(bytes.AsSpan(4).SequenceEqual(expected));
            Assert.AreEqual(value, Utf8.Unpack(bytes));
            Assert.ThrowsException<InvalidDataException>(() => Utf8.Pack(value, new byte[bytes.Length - 1]));
        }
        Assert.ThrowsException<System.Text.EncoderFallbackException>(() => Utf8.Size("Player_\udfff"));
        Assert.ThrowsException<System.Text.EncoderFallbackException>(() => Utf8.Pack("Player_\ud800", new byte[128]));
        Assert.ThrowsException<System.Text.DecoderFallbackException>(() => Utf8.Unpack([2,0,0,0,0xc0,0x80]));
        Assert.ThrowsException<System.Text.DecoderFallbackException>(() => Utf8.Unpack([2,0,0,0,0xe2,0x82]));
    }

    [TestMethod]
    public void CollectionStorageHonorsAggregateLimitBeforeMaterialization()
    {
        var bytes = SmallFormat.Pack([new(), new()]);
        Assert.AreEqual(5, bytes.Length);
        Assert.ThrowsException<CollectionLimitException>(() => SmallFormat.Unpack(bytes, 1023));
        Assert.AreEqual(2, SmallFormat.Unpack(bytes, 1024).Length);
        Assert.ThrowsException<CollectionLimitException>(() => SmallFormat.Unpack([1, 0, 0, 0, 1]));
        var multi = Blocks.Pack([[1, 2, 3], [4, 5, 6]]);
        Assert.ThrowsException<CollectionLimitException>(() => Blocks.Unpack(multi, 2 * IntPtr.Size + 5));
        Assert.AreEqual(2, Blocks.Unpack(multi, 2 * IntPtr.Size + 6).Length);
        byte[] one = [1, 2, 3];
        var shared = Blocks.Unpack(Blocks.Pack([one, one]), 2 * IntPtr.Size + 3);
        Assert.AreSame(shared[0], shared[1]);
    }
}
