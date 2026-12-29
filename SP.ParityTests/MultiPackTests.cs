namespace SP.ParityTests;

[TestClass]
public class MultiPackTests
{
    [TestMethod]
    public void M1_Int()
    {
        var p = ForInt;
        int r = p.Unpack(p.Pack(42));
        Assert.AreEqual(42, r);
    }

    [TestMethod]
    public void M1_String_Null()
    {
        var p = ForString;
        string? r = p.Unpack(p.Pack(null!));
        Assert.IsNull(r);
    }

    [TestMethod]
    public void M2_IntString()
    {
        var p = TwoValues;
        p.Unpack(p.Pack(7, "hello"), out int r1, out string r2);
        Assert.AreEqual(7,       r1);
        Assert.AreEqual("hello", r2);
    }

    [TestMethod]
    public void M2_IntString_NullSecond()
    {
        var p = TwoValues;
        p.Unpack(p.Pack(1, null!), out int r1, out string? r2);
        Assert.AreEqual(1, r1);
        Assert.IsNull(r2);
    }

    [TestMethod]
    public void M3_IntFloatString()
    {
        var p = ThreeValues;
        p.Unpack(p.Pack(1, 2.5f, "test"), out int r1, out float r2, out string r3);
        Assert.AreEqual(1,      r1);
        Assert.AreEqual(2.5f,   r2);
        Assert.AreEqual("test", r3);
    }

    [TestMethod]
    public void M4_AllInts()
    {
        var p = FourInts;
        p.Unpack(p.Pack(1, 2, 3, 4), out int a, out int b, out int c, out int d);
        Assert.AreEqual(1, a); Assert.AreEqual(2, b);
        Assert.AreEqual(3, c); Assert.AreEqual(4, d);
    }

    [TestMethod]
    public void M8_Smoke()
    {
        var p = EightInts;
        p.Unpack(p.Pack(1, 2, 3, 4, 5, 6, 7, 8),
            out int a, out int b, out int c, out int d,
            out int e, out int f, out int g, out int h);
        Assert.AreEqual(1, a); Assert.AreEqual(8, h);
    }

    [TestMethod]
    public void PackToBuffer_M1()
    {
        var p   = ForInt;
        var buf = new byte[p.Size(123)];
        p.Pack(123, buf);
        int r = p.Unpack(buf);
        Assert.AreEqual(123, r);
    }

    [TestMethod]
    public void PackToBuffer_M2_WithOffset()
    {
        var p      = TwoInts;
        int header = 4;
        var buf    = new byte[p.Size(10, 20) + header];
        p.Pack(buf.AsSpan(header), 10, 20);
        p.Unpack(buf.AsSpan(header), out int r1, out int r2);
        Assert.AreEqual(10, r1);
        Assert.AreEqual(20, r2);
    }

    [TestMethod]
    public void CalcNeedSize_M2_IsPositive()
    {
        var p = TwoValues;
        Assert.IsTrue(p.Size(42, "hello") > 0);
    }

    [TestMethod]
    public void CalcNeedSize_M1_Int_Is4()
    {
        var p = ForInt;
        Assert.AreEqual(sizeof(int), p.Size(999));
    }
}
