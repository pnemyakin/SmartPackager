using SmartPackager.Compatible;

namespace SP.Tests.Tests;

[TestClass]
public class LegacyReadTests
{
    // A seekable stream can return fewer bytes than requested before EOF.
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
        var packer = Packager.Create<int>();
        using var stream = new ShortStream();
        packer.PackUP(stream, 7, 0x12345678);
        packer.UnPack(stream, 7, out int actual);
        Assert.AreEqual(0x12345678, actual);
    }

    [TestMethod]
    public void TruncatedScalarDoesNotInventMissingBytes()
    {
        var packer = Packager.Create<int>();
        using var stream = new MemoryStream(new byte[3]);
        Assert.ThrowsException<EndOfStreamException>(() => packer.UnPack(stream, 0, out int _));
    }

    [TestMethod]
    public void ArrayAcrossShortReads()
    {
        var packer = Packager.Create<int[]>();
        int[] values = [0x12345678, -2, 0x5060708];
        using var stream = new ShortStream();
        packer.PackUP(stream, 13, values);
        packer.UnPack(stream, 13, out int[] actual);
        CollectionAssert.AreEqual(values, actual);
    }

    [TestMethod]
    public void StringAcrossShortReads()
    {
        var packer = Packager.Create<string>();
        const string input = "One byte / Кириллица / \U0001F331";
        using var stream = new ShortStream();
        packer.PackUP(stream, 3, input);
        packer.UnPack(stream, 3, out string actual);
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
        var packer = Packager.Create<State>();
        var input = new State { Saved = 42, Transient = 21 };
        var bytes = packer.PackUP(input);
        packer.UnPack(bytes, 0, out State fast);
        var schemaBytes = packer.PackUP_Compatible(input);
        packer.UnPack_Compatible(schemaBytes, 0, out State compatible);
        Assert.AreEqual(42, fast.Saved);
        Assert.AreEqual(0, fast.Transient);
        Assert.AreEqual(42, compatible.Saved);
        Assert.AreEqual(0, compatible.Transient);
    }
}
