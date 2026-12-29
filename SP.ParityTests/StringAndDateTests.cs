namespace SP.ParityTests;

[TestClass]
public class StringAndDateTests
{
    [TestMethod] public void String_Null()    => Assert.IsNull(RoundTrip(ForString, null!));
    [TestMethod] public void String_Empty()   => Assert.AreEqual(string.Empty, RoundTrip(ForString, string.Empty));
    [TestMethod] public void String_Simple()  => Assert.AreEqual("Hello World", RoundTrip(ForString, "Hello World"));
    [TestMethod] public void String_Numbers() => Assert.AreEqual("12345678", RoundTrip(ForString, "12345678"));

    [TestMethod]
    public void UnPack_RespectsSliceLength()
    {
        var packer = ForString;
        var data = packer.Pack("hello");
        Assert.ThrowsException<InvalidDataException>(() => packer.Unpack(data.AsSpan(0, data.Length - 1)));
        var result = packer.Unpack(data.AsSpan());
        Assert.AreEqual("hello", result);
    }

    [TestMethod]
    public void String_Unicode()
    {
        const string s = "Привет мир! 你好世界 🎉 العالم";
        Assert.AreEqual(s, RoundTrip(ForString, s));
    }

    [TestMethod]
    public void String_Large()
    {
        string big = new string('Я', 100_000);
        Assert.AreEqual(big, RoundTrip(ForString, big));
    }

    [TestMethod]
    public void String_WithNewlines()
    {
        string s = "line1\nline2\r\ntab\there";
        Assert.AreEqual(s, RoundTrip(ForString, s));
    }

    [TestMethod]
    public void String_NullChar()
    {
        string s = "ab\0cd";
        Assert.AreEqual(s, RoundTrip(ForString, s));
    }

    [TestMethod] public void DateTime_Min() => Assert.AreEqual(DateTime.MinValue, RoundTrip(ForDateTime, DateTime.MinValue));
    [TestMethod] public void DateTime_Max() => Assert.AreEqual(DateTime.MaxValue, RoundTrip(ForDateTime, DateTime.MaxValue));

    [TestMethod]
    public void DateTime_Now()
    {
        var now = DateTime.Now;
        Assert.AreEqual(now, RoundTrip(ForDateTime, now));
    }

    [TestMethod]
    public void DateTime_Utc()
    {
        var utc = new DateTime(2025, 6, 15, 12, 30, 45, DateTimeKind.Utc);
        Assert.AreEqual(utc, RoundTrip(ForDateTime, utc));
    }

    [TestMethod] public void TimeSpan_Zero()    => Assert.AreEqual(TimeSpan.Zero,     RoundTrip(ForTimeSpan, TimeSpan.Zero));
    [TestMethod] public void TimeSpan_Min()     => Assert.AreEqual(TimeSpan.MinValue, RoundTrip(ForTimeSpan, TimeSpan.MinValue));
    [TestMethod] public void TimeSpan_Max()     => Assert.AreEqual(TimeSpan.MaxValue, RoundTrip(ForTimeSpan, TimeSpan.MaxValue));

    [TestMethod]
    public void TimeSpan_Negative()
    {
        var ts = TimeSpan.FromSeconds(-999.5);
        Assert.AreEqual(ts, RoundTrip(ForTimeSpan, ts));
    }

    [TestMethod]
    public void TimeSpan_LongDuration()
    {
        var ts = TimeSpan.FromDays(365 * 10);
        Assert.AreEqual(ts, RoundTrip(ForTimeSpan, ts));
    }
}
