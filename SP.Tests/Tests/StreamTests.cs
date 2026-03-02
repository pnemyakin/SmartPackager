namespace SP.Tests.Tests;

[TestClass]
public class StreamTests
{
    private static MemoryStream MakeStream() => new MemoryStream(new byte[4096]);

    // ── int ───────────────────────────────────────────────────────────────────
    [TestMethod]
    public void Stream_Int_Offset0()
    {
        var p = Packager.Create<int>();
        using var ms = MakeStream();
        p.PackUP(ms, 0, 567);
        p.UnPack(ms, 0, out int r);
        Assert.AreEqual(567, r);
    }

    [TestMethod]
    public void Stream_Int_Offset8()
    {
        var p = Packager.Create<int>();
        using var ms = MakeStream();
        p.PackUP(ms, 8, 999);
        p.UnPack(ms, 8, out int r);
        Assert.AreEqual(999, r);
    }

    [TestMethod]
    public void Stream_Int_PositionDoesNotMatter()
    {
        // PackUP и UnPack работают через offset, а не через ms.Position
        var p = Packager.Create<int>();
        using var ms = MakeStream();
        p.PackUP(ms, 0, 100);
        ms.Position = 2048;          // намеренно неверная позиция
        p.UnPack(ms, 0, out int r);
        Assert.AreEqual(100, r);
    }

    // ── string ────────────────────────────────────────────────────────────────
    [TestMethod]
    public void Stream_String()
    {
        var p = Packager.Create<string>();
        using var ms = new MemoryStream();
        p.PackUP(ms, 0, "StreamTest");
        p.UnPack(ms, 0, out string? r);
        Assert.AreEqual("StreamTest", r);
    }

    [TestMethod]
    public void Stream_String_Null()
    {
        var p = Packager.Create<string?>();
        using var ms = new MemoryStream();
        p.PackUP(ms, 0, null);
        p.UnPack(ms, 0, out string? r);
        Assert.IsNull(r);
    }

    // ── M<T1, T2> ─────────────────────────────────────────────────────────────
    [TestMethod]
    public void Stream_M2_IntString()
    {
        var p = Packager.Create<int, string>();
        using var ms = new MemoryStream();
        p.PackUP(ms, 0, 42, "multi");
        p.UnPack(ms, 0, out int r1, out string r2);
        Assert.AreEqual(42,      r1);
        Assert.AreEqual("multi", r2);
    }

    // ── несколько записей подряд в поток ────────────────────────────────────
    [TestMethod]
    public void Stream_MultipleSequentialAtDifferentOffsets()
    {
        var p  = Packager.Create<int>();
        int sz = sizeof(int);
        using var ms = new MemoryStream(new byte[sz * 5]);

        for (int i = 0; i < 5; i++)
            p.PackUP(ms, sz * i, i * 10);

        for (int i = 0; i < 5; i++)
        {
            p.UnPack(ms, sz * i, out int r);
            Assert.AreEqual(i * 10, r);
        }
    }

    // ── float[] ───────────────────────────────────────────────────────────────
    [TestMethod]
    public void Stream_IntArray()
    {
        var p     = Packager.Create<int[]>();
        var input = new[] { 10, 20, 30 };
        using var ms = new MemoryStream();
        p.PackUP(ms, 0, input);
        p.UnPack(ms, 0, out int[] r);
        CollectionAssert.AreEqual(input, r);
    }
}
