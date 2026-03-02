namespace SP.Tests.Tests;

[TestClass]
public class MultiPackTests
{
    // ── M<T1> ─────────────────────────────────────────────────────────────────
    [TestMethod]
    public void M1_Int()
    {
        var p = Packager.Create<int>();
        p.UnPack(p.PackUP(42), 0, out int r);
        Assert.AreEqual(42, r);
    }

    [TestMethod]
    public void M1_String_Null()
    {
        var p = Packager.Create<string?>();
        p.UnPack(p.PackUP(null), 0, out string? r);
        Assert.IsNull(r);
    }

    // ── M<T1, T2> ─────────────────────────────────────────────────────────────
    [TestMethod]
    public void M2_IntString()
    {
        var p = Packager.Create<int, string>();
        p.UnPack(p.PackUP(7, "hello"), 0, out int r1, out string r2);
        Assert.AreEqual(7,       r1);
        Assert.AreEqual("hello", r2);
    }

    [TestMethod]
    public void M2_IntString_NullSecond()
    {
        var p = Packager.Create<int, string?>();
        p.UnPack(p.PackUP(1, null), 0, out int r1, out string? r2);
        Assert.AreEqual(1, r1);
        Assert.IsNull(r2);
    }

    // ── M<T1, T2, T3> ────────────────────────────────────────────────────────
    [TestMethod]
    public void M3_IntFloatString()
    {
        var p = Packager.Create<int, float, string>();
        p.UnPack(p.PackUP(1, 2.5f, "test"), 0, out int r1, out float r2, out string r3);
        Assert.AreEqual(1,      r1);
        Assert.AreEqual(2.5f,   r2);
        Assert.AreEqual("test", r3);
    }

    // ── M<T1..T4> ────────────────────────────────────────────────────────────
    [TestMethod]
    public void M4_AllInts()
    {
        var p = Packager.Create<int, int, int, int>();
        p.UnPack(p.PackUP(1, 2, 3, 4), 0, out int a, out int b, out int c, out int d);
        Assert.AreEqual(1, a); Assert.AreEqual(2, b);
        Assert.AreEqual(3, c); Assert.AreEqual(4, d);
    }

    // ── M<T1..T8> ────────────────────────────────────────────────────────────
    [TestMethod]
    public void M8_Smoke()
    {
        var p = Packager.Create<int, int, int, int, int, int, int, int>();
        p.UnPack(p.PackUP(1, 2, 3, 4, 5, 6, 7, 8), 0,
            out int a, out int b, out int c, out int d,
            out int e, out int f, out int g, out int h);
        Assert.AreEqual(1, a); Assert.AreEqual(8, h);
    }

    // ── PackUP в готовый буфер ────────────────────────────────────────────────
    [TestMethod]
    public void PackToBuffer_M1()
    {
        var p   = Packager.Create<int>();
        var buf = new byte[p.CalcNeedSize(123)];
        p.PackUP(buf, 0, 123);
        p.UnPack(buf, 0, out int r);
        Assert.AreEqual(123, r);
    }

    [TestMethod]
    public void PackToBuffer_M2_WithOffset()
    {
        var p      = Packager.Create<int, int>();
        int header = 4; // 4 байта отступ
        var buf    = new byte[p.CalcNeedSize(10, 20) + header];
        p.PackUP(buf, header, 10, 20);
        p.UnPack(buf, header, out int r1, out int r2);
        Assert.AreEqual(10, r1);
        Assert.AreEqual(20, r2);
    }

    // ── CalcNeedSize ─────────────────────────────────────────────────────────
    [TestMethod]
    public void CalcNeedSize_M2_IsPositive()
    {
        var p = Packager.Create<int, string>();
        Assert.IsTrue(p.CalcNeedSize(42, "hello") > 0);
    }

    [TestMethod]
    public void CalcNeedSize_M1_Int_Is4()
    {
        var p = Packager.Create<int>();
        Assert.AreEqual(sizeof(int), p.CalcNeedSize(999));
    }
}
