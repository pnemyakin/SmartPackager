namespace SP.ParityTests;

[TestClass]
public class LegacyReadTests
{
    private sealed class ShortStream : MemoryStream
    {
        public override int Read(byte[] buffer, int offset, int count) =>
            base.Read(buffer, offset, Math.Min(1, count));

        public override int Read(Span<byte> buffer) =>
            base.Read(buffer[..Math.Min(1, buffer.Length)]);
    }

    [TestMethod]
    public void ScalarAcrossShortReads()
    {
        var packer = ForInt;
        using var stream = new ShortStream();
        int length = packer.Pack(stream, 7, 0x12345678);
        var actual = packer.Unpack(stream, 7, length);
        Assert.AreEqual(0x12345678, actual);
    }

    [TestMethod]
    public void TruncatedScalarDoesNotInventMissingBytes()
    {
        var packer = ForInt;
        using var stream = new MemoryStream(new byte[3]);
        Assert.ThrowsException<EndOfStreamException>(() => packer.Unpack(stream, 0, 4));
    }

    [TestMethod]
    public void ArrayAcrossShortReads()
    {
        var packer = ForIntArray;
        int[] values = [0x12345678, -2, 0x5060708];
        using var stream = new ShortStream();
        int length = packer.Pack(stream, 13, values);
        var actual = packer.Unpack(stream, 13, length);
        CollectionAssert.AreEqual(values, actual);
    }

    [TestMethod]
    public void StringAcrossShortReads()
    {
        var packer = ForString;
        const string input = "One byte / Кириллица / \U0001F331";
        using var stream = new ShortStream();
        int length = packer.Pack(stream, 3, input);
        var actual = packer.Unpack(stream, 3, length);
        Assert.AreEqual(input, actual);
    }

    public sealed class State
    {
        public int Saved;
        [NonSerialized] public int Transient;
    }

    [TestMethod]
    public void FastAndCompatibleSkipNonSerialized()
    {
        var packer = ForState;
        var input = new State { Saved = 42, Transient = 21 };
        var bytes = packer.Pack(input);
        var fast = packer.Unpack(bytes);
        var schemaBytes = packer.Compatible.Pack(input);
        var compatible = packer.Compatible.Unpack(schemaBytes);
        Assert.AreEqual(42, fast.Saved);
        Assert.AreEqual(0, fast.Transient);
        Assert.AreEqual(42, compatible.Saved);
        Assert.AreEqual(0, compatible.Transient);
    }
}
