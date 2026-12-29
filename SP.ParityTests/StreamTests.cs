namespace SP.ParityTests;

[TestClass]
public class StreamTests
{
    private static MemoryStream MakeStream() => new MemoryStream(new byte[4096]);

    [TestMethod]
    public void Stream_Int_Offset0()
    {
        var p = ForInt;
        using var ms = MakeStream();
        int length = p.Pack(ms, 0, 567);
        var r = p.Unpack(ms, 0, length);
        Assert.AreEqual(567, r);
    }

    [TestMethod]
    public void Stream_Int_Offset8()
    {
        var p = ForInt;
        using var ms = MakeStream();
        int length = p.Pack(ms, 8, 999);
        var r = p.Unpack(ms, 8, length);
        Assert.AreEqual(999, r);
    }

    [TestMethod]
    public void Stream_Int_PositionDoesNotMatter()
    {
        var p = ForInt;
        using var ms = MakeStream();
        int length = p.Pack(ms, 0, 100);
        ms.Position = 2048;
        var r = p.Unpack(ms, 0, length);
        Assert.AreEqual(100, r);
    }

    [TestMethod]
    public void Stream_String()
    {
        var p = ForString;
        using var ms = new MemoryStream();
        int length = p.Pack(ms, 0, "StreamTest");
        var r = p.Unpack(ms, 0, length);
        Assert.AreEqual("StreamTest", r);
    }

    [TestMethod]
    public void Stream_String_Null()
    {
        var p = ForString;
        using var ms = new MemoryStream();
        int length = p.Pack(ms, 0, null!);
        var r = p.Unpack(ms, 0, length);
        Assert.IsNull(r);
    }

    [TestMethod]
    public void Stream_M2_IntString()
    {
        var p = TwoValues;
        using var ms = new MemoryStream();
        int length = p.Pack(ms, 0, (42, "multi"));
        var (r1, r2) = p.Unpack(ms, 0, length);
        Assert.AreEqual(42,      r1);
        Assert.AreEqual("multi", r2);
    }

    [TestMethod]
    public void Stream_MultipleSequentialAtDifferentOffsets()
    {
        var p  = ForInt;
        int sz = sizeof(int);
        using var ms = new MemoryStream(new byte[sz * 5]);

        for (int i = 0; i < 5; i++)
            p.Pack(ms, sz * i, i * 10);

        for (int i = 0; i < 5; i++)
        {
            int r = p.Unpack(ms, sz * i, sz);
            Assert.AreEqual(i * 10, r);
        }
    }

    [TestMethod]
    public void Stream_IntArray()
    {
        var p     = ForIntArray;
        var input = new[] { 10, 20, 30 };
        using var ms = new MemoryStream();
        int length = p.Pack(ms, 0, input);
        var r = p.Unpack(ms, 0, length);
        CollectionAssert.AreEqual(input, r);
    }
}
