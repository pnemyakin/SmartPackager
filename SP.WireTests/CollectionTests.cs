using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using SP.WireTests;
using static SmartPackager.Generated.SP_WireTestsPacks;

[assembly: PackRoot(typeof(Dictionary<string, List<int>>), "IndexCodec")]
[assembly: PackRoot(typeof(Dictionary<int, int>), "IntMap")]
[assembly: PackRoot(typeof(SortedDictionary<int, string>), "OrderedMap")]
[assembly: PackRoot(typeof(HashSet<string>), "UniqueNames")]
[assembly: PackRoot(typeof(SortedSet<int>), "OrderedIds")]
[assembly: PackRoot(typeof(Queue<string>), "PendingNames")]
[assembly: PackRoot(typeof(Stack<string>), "UndoNames")]
[assembly: PackRoot(typeof(IndexedGraph), "Indexed")]
[assembly: PackRoot(typeof(Memory<byte>), "OwnedSlice")]
[assembly: PackRoot(typeof(ReadOnlyMemory<int>), "ReadSlice")]
[assembly: PackRoot(typeof(OtherScalars), "OtherTypes")]
[assembly: PackRoot(typeof(Uri), "Address")]
[assembly: PackRoot(typeof(Version), "Versions")]
[assembly: PackRoot(typeof(decimal), "Money")]
[assembly: PackCodec(typeof(Token<>), typeof(TokenCodec<>), 1, 4, PayloadLifetime.Independent)]
[assembly: PackCodec(typeof(Token<string>), typeof(StringTokenCodec), 1, 1, PayloadLifetime.Independent)]
[assembly: PackRoot(typeof(Token<Guid>), "GenericToken")]
[assembly: PackRoot(typeof(Token<string>), "SpecialToken")]

namespace SP.WireTests;

public sealed class IndexedGraph
{
    public Dictionary<int, IndexedGraph>? Children;
    public Dictionary<int, IndexedGraph>? Same;
    public Stack<IndexedGraph>? Trail;
}

public struct OtherScalars
{
    public DateOnly Date;
    public DateTimeOffset Stamp;
    public TimeOnly Time;
    public decimal Decimal;
    public Half Number;
    public Int128 Signed;
    public UInt128 Unsigned;
}

public readonly record struct Token<T>(int Key);
public static class TokenCodec<T>
{
    public static void Write(ref WireWriter w, Token<T> token) => w.Int32(token.Key);
    public static Token<T> Read(ref WireReader r) => new(r.Int32());
}
public static class StringTokenCodec
{
    public static void Write(ref WireWriter w, Token<string> token) => w.Take(1)[0] = checked((byte)token.Key);
    public static Token<string> Read(ref WireReader r) => new(r.Take(1)[0]);
}

[TestClass]
public sealed class CollectionTests
{
    private static T Round<T>(WireCodec<T> codec, T value)
    {
        byte[] array = codec.Pack(value);
        Assert.AreEqual(array.Length, codec.Size(value));
        var padded = new byte[array.Length + 3];
        Assert.AreEqual(array.Length, codec.Pack(value, padded.AsSpan(1)));
        CollectionAssert.AreEqual(array, padded[1..^2]);
        var read = codec.Unpack(array);
        CollectionAssert.AreEqual(array, codec.Pack(read));
        return read;
    }

    [TestMethod]
    public void NullCollections()
    {
        Assert.IsNull(Round(IndexCodec, null!));
        Assert.IsNull(Round(OrderedMap, null!));
        Assert.IsNull(Round(UniqueNames, null!));
        Assert.IsNull(Round(OrderedIds, null!));
        Assert.IsNull(Round(PendingNames, null!));
        Assert.IsNull(Round(UndoNames, null!));
    }

    [TestMethod]
    public void EmptyCollections()
    {
        Assert.AreEqual(0, Round(IndexCodec, new()).Count);
        Assert.AreEqual(0, Round(OrderedMap, new()).Count);
        Assert.AreEqual(0, Round(UniqueNames, new()).Count);
        Assert.AreEqual(0, Round(OrderedIds, new()).Count);
        Assert.AreEqual(0, Round(PendingNames, new()).Count);
        Assert.AreEqual(0, Round(UndoNames, new()).Count);
    }

    [TestMethod]
    public void DictionaryKeepsComparerAndSharedValues()
    {
        var items = new List<int> { 2, 1 };
        var map = Round(IndexCodec, new(StringComparer.OrdinalIgnoreCase) { ["One"] = items, ["Two"] = items });
        Assert.AreSame(map["one"], map["TWO"]);
        Assert.AreEqual(2, map["ONE"][0]);
        Assert.AreEqual(-1, Round(IntMap, new() { [1] = -1 })[1]);
        CollectionAssert.AreEqual(new[] { -3, 5 }, Round(OrderedMap, new() { [5] = "A", [-3] = "B" }).Keys.ToArray());
    }

    [TestMethod]
    public void SetOrderingAndEquality()
    {
        var names = Round(UniqueNames, new(StringComparer.OrdinalIgnoreCase) { "One", "one", "Two" });
        Assert.IsTrue(names.Contains("ONE"));
        Assert.AreEqual(2, names.Count);
        CollectionAssert.AreEqual(new[] { 1, 2 }, Round(OrderedIds, new() { 2, 1, 1 }).ToArray());
    }

    [TestMethod]
    public void StackAndQueuePreserveEnumerationOrder()
    {
        string[] values = ["one", "two", "three"];
        CollectionAssert.AreEqual(values, Round(PendingNames, new(values)).ToArray());
        var stack = Round(UndoNames, new(values));
        CollectionAssert.AreEqual(values.Reverse().ToArray(), stack.ToArray());
        Assert.AreEqual("three", stack.Pop());
    }

    [TestMethod]
    public void ContainersRegisterBeforeElements()
    {
        var root = new IndexedGraph();
        root.Children = root.Same = new() { [4] = root };
        root.Trail = new([root, root]);
        var read = Round(Indexed, root);
        Assert.AreSame(read, read.Children![4]);
        Assert.AreSame(read.Children, read.Same);
        Assert.AreSame(read, read.Trail!.Pop());
    }

    [TestMethod]
    public void MalformedCollections()
    {
        var data = IntMap.Pack(new() { [0] = 4, [1] = 5 });
        Assert.ThrowsException<CollectionLimitException>(() => IntMap.Unpack(data, 16));
        for (int i = 0; i < data.Length; ++i)
            Assert.ThrowsException<InvalidDataException>(() => IntMap.Unpack(data.AsSpan(0, i)));
        data[14] = 0;
        Assert.ThrowsException<InvalidDataException>(() => IntMap.Unpack(data));
        data[1] = 1;
        Assert.ThrowsException<InvalidDataException>(() => IntMap.Unpack(data));
        Assert.ThrowsException<InvalidDataException>(() => OrderedIds.Unpack([1,0,2,0,0,0,7,0,0,0,7,0,0,0]));
        Assert.ThrowsException<InvalidDataException>(() => UniqueNames.Unpack([1,99,0,0,0,0]));
        Assert.ThrowsException<InvalidDataException>(() => OrderedIds.Pack(new(Comparer<int>.Create((a,b) => b.CompareTo(a)))));
        var stack = UndoNames.Pack(new(["x", "y"]));
        Assert.ThrowsException<CollectionLimitException>(() => UndoNames.Unpack(stack, 2 * IntPtr.Size));
    }

    [TestMethod]
    public void MemoryUsesOnlyTheLogicalSliceAndOwnsItsResult()
    {
        byte[] original = [9, 1, 2, 9];
        var encoded = OwnedSlice.Pack(original.AsMemory(1, 2));
        var result = OwnedSlice.Unpack(encoded, 2);
        encoded[4] = 9;
        CollectionAssert.AreEqual(new byte[] { 1, 2 }, result.ToArray());
        int[] numbers = [10, 20, 30];
        CollectionAssert.AreEqual(numbers[1..], Round(ReadSlice, numbers.AsMemory(1)).ToArray());
        Assert.ThrowsException<CollectionLimitException>(() => ReadSlice.Unpack(ReadSlice.Pack(numbers), 11));
    }

    [TestMethod]
    public void UriVersionAndNull()
    {
        Assert.IsNull(Round(Address, null!));
        Assert.IsNull(Round(Versions, null!));
        foreach (var value in new[] { new Uri("../path a", UriKind.Relative), new Uri("https://example.org/a%20b#c") })
        {
            var copy = Round(Address, value);
            Assert.AreEqual(value.OriginalString, copy.OriginalString);
            Assert.AreEqual(value.IsAbsoluteUri, copy.IsAbsoluteUri);
        }
        foreach (var v in new[] { new Version(), new Version(1, 2, 3), new Version(4, 5, 6, 7) })
            Assert.AreEqual(v, Round(Versions, v));
        Assert.ThrowsException<InvalidDataException>(() => Versions.Unpack([1,0,0,0,49]));
        Assert.ThrowsException<InvalidDataException>(() => Address.Unpack([1,0,0,0,50]));
    }

    [TestMethod]
    public void DecimalPreservesSignAndScale()
    {
        foreach (var value in new[] { 0m, decimal.MinValue, decimal.MaxValue, 3.141500m, new decimal(0,0,0,true,9) })
            CollectionAssert.AreEqual(decimal.GetBits(value), decimal.GetBits(Round(Money, value)));
        var invalid = Money.Pack(0);
        invalid[12] = 1;
        Assert.ThrowsException<InvalidDataException>(() => Money.Unpack(invalid));
    }

    [TestMethod]
    public void ScalarBitPatternsAndOffset()
    {
        var data = new OtherScalars
        {
            Date = DateOnly.MaxValue, Stamp = new(2022, 1, 2, 3, 4, 5, TimeSpan.FromMinutes(-210)),
            Time = TimeOnly.MaxValue, Decimal = decimal.MaxValue, Number = BitConverter.UInt16BitsToHalf(0xfe24),
            Signed = Int128.MinValue, Unsigned = UInt128.MaxValue
        };
        var actual = Round(OtherTypes, data);
        Assert.AreEqual(data, actual);
        Assert.IsTrue(actual.Stamp.EqualsExact(data.Stamp));
        Assert.AreEqual((ushort)0xfe24, BitConverter.HalfToUInt16Bits(actual.Number));
        Assert.AreEqual(72, OtherTypes.FixedSize);
    }

    [TestMethod]
    public void ClosedRegistrationWinsOverGenericTemplate()
    {
        Assert.AreEqual(42, Round(GenericToken, new(42)).Key);
        Assert.AreEqual(4, GenericToken.FixedSize);
        Assert.AreEqual(8, Round(SpecialToken, new(8)).Key);
        Assert.AreEqual(1, SpecialToken.FixedSize);
    }
}
