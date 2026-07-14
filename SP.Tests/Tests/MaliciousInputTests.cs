using System;
using System.Collections.Generic;
using SmartPackager;

namespace SP.Tests.Tests;

/// <summary>
/// Проверяет устойчивость распаковки к недоверенным данным: раздутые/переполняющие
/// счётчики длины должны давать контролируемое исключение, а не OutOfMemoryException
/// или выход за границы буфера.
/// </summary>
[TestClass]
public class MaliciousInputTests
{
    // Записывает int (LE) по указанному смещению — там лежит префикс длины/счётчика.
    private static void WriteInt32LE(byte[] buffer, int offset, int value)
    {
        buffer[offset + 0] = (byte)value;
        buffer[offset + 1] = (byte)(value >> 8);
        buffer[offset + 2] = (byte)(value >> 16);
        buffer[offset + 3] = (byte)(value >> 24);
    }

    // Валидную упаковку портим, подменяя счётчик, и убеждаемся, что распаковка
    // бросает контролируемое ArgumentOutOfRangeException, а не падает в OOM.
    private static void AssertControlledFailure<T>(byte[] malicious)
    {
        var packer = Packager.Create<T>();
        Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
            packer.UnPack(malicious, 0, out T _));
    }

    // ── List<T>: счётчик в префиксе (offset 0) ───────────────────────────────
    [TestMethod]
    public void List_InflatedCount_Throws()
    {
        var packer = Packager.Create<List<int>>();
        byte[] buf = packer.PackUP(new List<int> { 1, 2, 3 });
        WriteInt32LE(buf, 0, int.MaxValue); // 2 млрд элементов в ~16-байтном буфере
        AssertControlledFailure<List<int>>(buf);
    }

    [TestMethod]
    public void Dictionary_InflatedCount_Throws()
    {
        var packer = Packager.Create<Dictionary<int, int>>();
        byte[] buf = packer.PackUP(new Dictionary<int, int> { { 1, 1 }, { 2, 2 } });
        WriteInt32LE(buf, 0, int.MaxValue);
        AssertControlledFailure<Dictionary<int, int>>(buf);
    }

    [TestMethod]
    public void HashSet_InflatedCount_Throws()
    {
        var packer = Packager.Create<HashSet<int>>();
        byte[] buf = packer.PackUP(new HashSet<int> { 1, 2, 3 });
        WriteInt32LE(buf, 0, int.MaxValue);
        AssertControlledFailure<HashSet<int>>(buf);
    }

    // ── string: длина в символах, sizeof(char)=2 — проверяем переполнение ─────
    [TestMethod]
    public void String_InflatedLength_Throws()
    {
        var packer = Packager.Create<string>();
        byte[] buf = packer.PackUP("hello world");
        WriteInt32LE(buf, 0, int.MaxValue); // len*2 переполняет int
        AssertControlledFailure<string>(buf);
    }

    [TestMethod]
    public void String_OverflowLength_Throws()
    {
        var packer = Packager.Create<string>();
        byte[] buf = packer.PackUP("data");
        WriteInt32LE(buf, 0, 0x40000000); // *2 = 0x80000000 → переполнение в отрицательное
        AssertControlledFailure<string>(buf);
    }

    // ── валидные данные по-прежнему распаковываются (нет ложных отказов) ──────
    [TestMethod]
    public void ValidLargeList_StillRoundTrips()
    {
        var input = new List<int>();
        for (int i = 0; i < 10000; i++) input.Add(i);
        var output = TestHelpers.RoundTrip(input);
        CollectionAssert.AreEqual(input, output);
    }
}
