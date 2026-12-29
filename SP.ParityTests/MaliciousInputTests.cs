namespace SP.ParityTests;

[TestClass]
public class MaliciousInputTests
{
    private static void WriteInt32LE(byte[] buffer, int offset, int value) =>
        System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(buffer.AsSpan(offset), value);

    [TestMethod]
    public void List_InflatedCount_Throws()
    {
        var packer = ForListInt;
        byte[] buf = packer.Pack(new List<int> { 1, 2, 3 });
        WriteInt32LE(buf, 1, int.MaxValue);
        Assert.ThrowsException<InvalidDataException>(() => packer.Unpack(buf));
    }

    [TestMethod]
    public void Dictionary_InflatedCount_Throws()
    {
        var packer = ForDictionaryIntInt;
        byte[] buf = packer.Pack(new Dictionary<int, int> { { 1, 1 }, { 2, 2 } });
        WriteInt32LE(buf, 2, int.MaxValue);
        Assert.ThrowsException<InvalidDataException>(() => packer.Unpack(buf));
    }

    [TestMethod]
    public void HashSet_InflatedCount_Throws()
    {
        var packer = ForHashSetInt;
        byte[] buf = packer.Pack(new HashSet<int> { 1, 2, 3 });
        WriteInt32LE(buf, 2, int.MaxValue);
        Assert.ThrowsException<InvalidDataException>(() => packer.Unpack(buf));
    }

    [TestMethod]
    public void String_InflatedLength_Throws()
    {
        var packer = ForString;
        byte[] buf = packer.Pack("hello world");
        WriteInt32LE(buf, 0, int.MaxValue);
        Assert.ThrowsException<InvalidDataException>(() => packer.Unpack(buf));
    }

    [TestMethod]
    public void String_OverflowLength_Throws()
    {
        var packer = ForString;
        byte[] buf = packer.Pack("data");
        WriteInt32LE(buf, 0, 0x40000000);
        Assert.ThrowsException<InvalidDataException>(() => packer.Unpack(buf));
    }

    [TestMethod]
    public void ValidLargeList_StillRoundTrips()
    {
        var input = new List<int>();
        for (int i = 0; i < 10000; i++) input.Add(i);
        var output = RoundTrip(ForListInt, input);
        CollectionAssert.AreEqual(input, output);
    }
}
