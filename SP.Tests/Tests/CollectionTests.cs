using System.Collections.Generic;
using SmartPackager;

namespace SP.Tests.Tests;

[TestClass]
public class CollectionTests
{
    private static T RT<T>(T v) => TestHelpers.RoundTrip(v);

    // ════════════════════════════════════════════════════════════════════════
    // List<T>
    // ════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public void List_Null() => Assert.IsNull(RT<List<int>?>(null));

    [TestMethod]
    public void List_Empty()
    {
        var result = RT(new List<int>());
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void List_Int()
    {
        var input = new List<int> { 1, 2, 3, -999, int.MaxValue, int.MinValue };
        var output = RT(input);
        CollectionAssert.AreEqual(input, output);
    }

    [TestMethod]
    public void List_String()
    {
        var input = new List<string?> { "hello", null, string.Empty, "мир" };
        var output = RT(input);
        CollectionAssert.AreEqual(input, output);
    }

    [TestMethod]
    public void List_Float_SpecialValues()
    {
        var input = new List<float> { float.NaN, float.NegativeInfinity, float.PositiveInfinity, 0f, -0f };
        var output = RT(input);
        Assert.AreEqual(input.Count, output.Count);
        for (int i = 0; i < input.Count; i++)
            Assert.AreEqual(input[i], output[i]);
    }

    [TestMethod]
    public void List_Nested_ListOfList()
    {
        var input = new List<List<int>> {
            new List<int> { 1, 2, 3 },
            new List<int>(),
            new List<int> { -1 },
        };
        var output = RT(input);
        Assert.AreEqual(input.Count, output.Count);
        for (int i = 0; i < input.Count; i++)
            CollectionAssert.AreEqual(input[i], output[i]);
    }

    [TestMethod]
    public void List_CalcNeedSize_Consistent()
    {
        var packer = Packager.Create<List<int>>();
        var list   = new List<int> { 10, 20, 30 };
        int sz1    = packer.CalcNeedSize(list);
        int sz2    = packer.CalcNeedSize(list);
        Assert.IsTrue(sz1 > 0);
        Assert.AreEqual(sz1, sz2);
    }

    [TestMethod]
    public void List_CalcNeedSize_Null_IsPositive()
    {
        // null list — должен дать размер для маркера null (sizeof(int) = 4)
        var packer = Packager.Create<List<int>>();
        int sz = packer.CalcNeedSize((List<int>)null!);
        Assert.IsTrue(sz > 0);
    }

    // ════════════════════════════════════════════════════════════════════════
    // Dictionary<TKey, TValue>
    // ════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public void Dict_Null() => Assert.IsNull(RT<Dictionary<string, int>?>(null));

    [TestMethod]
    public void Dict_Empty()
    {
        var result = RT(new Dictionary<string, int>());
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void Dict_StringInt()
    {
        var input = new Dictionary<string, int> {
            ["one"] = 1,
            ["two"] = 2,
            ["три"] = 3,
        };
        var output = RT(input);
        Assert.AreEqual(input.Count, output.Count);
        foreach (var kvp in input)
        {
            Assert.IsTrue(output.ContainsKey(kvp.Key), $"Ключ '{kvp.Key}' не найден");
            Assert.AreEqual(kvp.Value, output[kvp.Key]);
        }
    }

    [TestMethod]
    public void Dict_IntString()
    {
        var input = new Dictionary<int, string?> {
            [1]  = "one",
            [-1] = null,
            [0]  = string.Empty,
        };
        var output = RT(input);
        Assert.AreEqual(input.Count, output.Count);
        foreach (var kvp in input)
        {
            Assert.IsTrue(output.ContainsKey(kvp.Key));
            Assert.AreEqual(kvp.Value, output[kvp.Key]);
        }
    }

    [TestMethod]
    public void Dict_IntInt()
    {
        var input = new Dictionary<int, int> {
            [int.MinValue] = int.MaxValue,
            [0]            = 0,
            [42]           = -42,
        };
        var output = RT(input);
        Assert.AreEqual(input.Count, output.Count);
        foreach (var kvp in input)
        {
            Assert.IsTrue(output.ContainsKey(kvp.Key));
            Assert.AreEqual(kvp.Value, output[kvp.Key]);
        }
    }

    [TestMethod]
    public void Dict_StringListValue()
    {
        // Dictionary<string, List<int>> — вложенные коллекции
        var input = new Dictionary<string, List<int>> {
            ["a"] = new List<int> { 1, 2, 3 },
            ["b"] = new List<int>(),
        };
        var output = RT(input);
        Assert.AreEqual(input.Count, output.Count);
        CollectionAssert.AreEqual(input["a"], output["a"]);
        CollectionAssert.AreEqual(input["b"], output["b"]);
    }

    [TestMethod]
    public void Dict_CalcNeedSize_Consistent()
    {
        var packer = Packager.Create<Dictionary<string, int>>();
        var dict   = new Dictionary<string, int> { ["x"] = 1, ["y"] = 2 };
        int sz1    = packer.CalcNeedSize(dict);
        int sz2    = packer.CalcNeedSize(dict);
        Assert.IsTrue(sz1 > 0);
        Assert.AreEqual(sz1, sz2);
    }
}
