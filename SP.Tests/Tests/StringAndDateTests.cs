namespace SP.Tests.Tests;

[TestClass]
public class StringAndDateTests
{
    private static T RT<T>(T v) => TestHelpers.RoundTrip(v);

    // ── string ────────────────────────────────────────────────────────────────
    [TestMethod] public void String_Null()    => Assert.IsNull(RT<string?>(null));
    [TestMethod] public void String_Empty()   => Assert.AreEqual(string.Empty, RT(string.Empty));
    [TestMethod] public void String_Simple()  => Assert.AreEqual("Hello World", RT("Hello World"));
    [TestMethod] public void String_Numbers() => Assert.AreEqual("12345678", RT("12345678"));

    [TestMethod]
    public void UnPack_RespectsSliceLength()
    {
        var packer = SmartPackager.Packager.Create<string>();
        var data = packer.PackUP("hello");
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => packer.UnPack(data.AsSpan(0, data.Length - 1), out _));
        packer.UnPack(data.AsSpan(), out var result);
        Assert.AreEqual("hello", result);
    }

    [TestMethod]
    public void String_Unicode()
    {
        const string s = "Привет мир! 你好世界 🎉 العالم";
        Assert.AreEqual(s, RT(s));
    }

    [TestMethod]
    public void String_Large()
    {
        string big = new string('Я', 100_000);
        Assert.AreEqual(big, RT(big));
    }

    [TestMethod]
    public void String_WithNewlines()
    {
        string s = "line1\nline2\r\ntab\there";
        Assert.AreEqual(s, RT(s));
    }

    [TestMethod]
    public void String_NullChar()
    {
        string s = "ab\0cd";
        Assert.AreEqual(s, RT(s));
    }

    // ── DateTime ──────────────────────────────────────────────────────────────
    [TestMethod] public void DateTime_Min() => Assert.AreEqual(DateTime.MinValue, RT(DateTime.MinValue));
    [TestMethod] public void DateTime_Max() => Assert.AreEqual(DateTime.MaxValue, RT(DateTime.MaxValue));

    [TestMethod]
    public void DateTime_Now()
    {
        var now = DateTime.Now;
        Assert.AreEqual(now, RT(now));
    }

    [TestMethod]
    public void DateTime_Utc()
    {
        var utc = new DateTime(2025, 6, 15, 12, 30, 45, DateTimeKind.Utc);
        Assert.AreEqual(utc, RT(utc));
    }

    // ── TimeSpan ──────────────────────────────────────────────────────────────
    [TestMethod] public void TimeSpan_Zero()    => Assert.AreEqual(TimeSpan.Zero,     RT(TimeSpan.Zero));
    [TestMethod] public void TimeSpan_Min()     => Assert.AreEqual(TimeSpan.MinValue, RT(TimeSpan.MinValue));
    [TestMethod] public void TimeSpan_Max()     => Assert.AreEqual(TimeSpan.MaxValue, RT(TimeSpan.MaxValue));

    [TestMethod]
    public void TimeSpan_Negative()
    {
        var ts = TimeSpan.FromSeconds(-999.5);
        Assert.AreEqual(ts, RT(ts));
    }

    [TestMethod]
    public void TimeSpan_LongDuration()
    {
        var ts = TimeSpan.FromDays(365 * 10);
        Assert.AreEqual(ts, RT(ts));
    }
}
