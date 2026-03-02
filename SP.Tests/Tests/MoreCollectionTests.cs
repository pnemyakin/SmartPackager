using System;
using System.Collections.Generic;
using SmartPackager;

namespace SP.Tests.Tests;

[TestClass]
public class MoreCollectionTests
{
    private static T RT<T>(T v) => TestHelpers.RoundTrip(v);

    // ════════════════════════════════════════════════════════════════════════
    // Nullable<T>  (int?, float?, bool?, etc.)
    // ════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public void Nullable_Int_Null()   => Assert.IsNull(RT<int?>(null));

    [TestMethod]
    public void Nullable_Int_Value()
    {
        int? v = 42;
        Assert.AreEqual(v, RT(v));
    }

    [TestMethod]
    public void Nullable_Int_MinMax()
    {
        Assert.AreEqual((int?)int.MinValue, RT((int?)int.MinValue));
        Assert.AreEqual((int?)int.MaxValue, RT((int?)int.MaxValue));
    }

    [TestMethod]
    public void Nullable_Float_Null()  => Assert.IsNull(RT<float?>(null));

    [TestMethod]
    public void Nullable_Float_NaN()
    {
        float? v = float.NaN;
        Assert.IsTrue(float.IsNaN(RT(v)!.Value));
    }

    [TestMethod]
    public void Nullable_Bool_True()   => Assert.AreEqual((bool?)true,  RT((bool?)true));

    [TestMethod]
    public void Nullable_Bool_False()  => Assert.AreEqual((bool?)false, RT((bool?)false));

    [TestMethod]
    public void Nullable_Bool_Null()   => Assert.IsNull(RT<bool?>(null));

    [TestMethod]
    public void Nullable_Double_Value()
    {
        double? v = Math.PI;
        Assert.AreEqual(v, RT(v));
    }

    // ════════════════════════════════════════════════════════════════════════
    // HashSet<T>
    // ════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public void HashSet_Null() => Assert.IsNull(RT<HashSet<int>?>(null));

    [TestMethod]
    public void HashSet_Empty()
    {
        var r = RT(new HashSet<int>());
        Assert.IsNotNull(r);
        Assert.AreEqual(0, r.Count);
    }

    [TestMethod]
    public void HashSet_Int()
    {
        var input = new HashSet<int> { 1, 2, 3, -999, int.MaxValue };
        var output = RT(input);
        Assert.AreEqual(input.Count, output.Count);
        foreach (int x in input) Assert.IsTrue(output.Contains(x), $"Missing {x}");
    }

    [TestMethod]
    public void HashSet_String()
    {
        var input = new HashSet<string?> { "alpha", "beta", "gamma", null };
        var output = RT(input);
        Assert.AreEqual(input.Count, output.Count);
        foreach (string? s in input) Assert.IsTrue(output.Contains(s), $"Missing '{s}'");
    }

    [TestMethod]
    public void HashSet_NoDuplicatesAfterRT()
    {
        var input = new HashSet<int> { 10, 20, 30 };
        var output = RT(input);
        // Проверяем что дублей нет (HashSet-семантика)
        Assert.AreEqual(input.Count, output.Count);
    }

    // ════════════════════════════════════════════════════════════════════════
    // Queue<T>
    // ════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public void Queue_Null() => Assert.IsNull(RT<Queue<int>?>(null));

    [TestMethod]
    public void Queue_Empty()
    {
        var r = RT(new Queue<int>());
        Assert.IsNotNull(r);
        Assert.AreEqual(0, r.Count);
    }

    [TestMethod]
    public void Queue_OrderPreserved()
    {
        var input = new Queue<int>();
        input.Enqueue(1); input.Enqueue(2); input.Enqueue(3);

        var output = RT(input);
        Assert.AreEqual(3, output.Count);
        Assert.AreEqual(1, output.Dequeue());
        Assert.AreEqual(2, output.Dequeue());
        Assert.AreEqual(3, output.Dequeue());
    }

    [TestMethod]
    public void Queue_String()
    {
        var input = new Queue<string?>();
        input.Enqueue("first"); input.Enqueue(null); input.Enqueue("last");

        var output = RT(input);
        Assert.AreEqual("first", output.Dequeue());
        Assert.IsNull(output.Dequeue());
        Assert.AreEqual("last", output.Dequeue());
    }

    // ════════════════════════════════════════════════════════════════════════
    // Stack<T>
    // ════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public void Stack_Null() => Assert.IsNull(RT<Stack<int>?>(null));

    [TestMethod]
    public void Stack_Empty()
    {
        var r = RT(new Stack<int>());
        Assert.IsNotNull(r);
        Assert.AreEqual(0, r.Count);
    }

    [TestMethod]
    public void Stack_OrderPreserved()
    {
        var input = new Stack<int>();
        input.Push(1); input.Push(2); input.Push(3); // top = 3

        var output = RT(input);
        Assert.AreEqual(3, output.Count);
        Assert.AreEqual(3, output.Pop()); // top должен быть 3
        Assert.AreEqual(2, output.Pop());
        Assert.AreEqual(1, output.Pop());
    }

    [TestMethod]
    public void Stack_String()
    {
        var input = new Stack<string?>();
        input.Push("bottom"); input.Push(null); input.Push("top");

        var output = RT(input);
        Assert.AreEqual("top", output.Pop());
        Assert.IsNull(output.Pop());
        Assert.AreEqual("bottom", output.Pop());
    }

    // ════════════════════════════════════════════════════════════════════════
    // SortedDictionary<K, V>
    // ════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public void SortedDict_Null() => Assert.IsNull(RT<SortedDictionary<int, string>?>(null));

    [TestMethod]
    public void SortedDict_Empty()
    {
        var r = RT(new SortedDictionary<int, string>());
        Assert.IsNotNull(r);
        Assert.AreEqual(0, r.Count);
    }

    [TestMethod]
    public void SortedDict_IntString()
    {
        var input = new SortedDictionary<int, string?> { [3] = "c", [1] = "a", [2] = "b" };
        var output = RT(input);
        Assert.AreEqual(input.Count, output.Count);
        foreach (var kvp in input)
        {
            Assert.IsTrue(output.ContainsKey(kvp.Key));
            Assert.AreEqual(kvp.Value, output[kvp.Key]);
        }
    }

    [TestMethod]
    public void SortedDict_IsSortedAfterRT()
    {
        var input = new SortedDictionary<int, int> { [30] = 3, [10] = 1, [20] = 2 };
        var output = RT(input);
        // Ключи должны быть в порядке возрастания
        int prev = int.MinValue;
        foreach (int k in output.Keys)
        {
            Assert.IsTrue(k > prev, "Нарушен порядок сортировки");
            prev = k;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // SortedSet<T>
    // ════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public void SortedSet_Null() => Assert.IsNull(RT<SortedSet<int>?>(null));

    [TestMethod]
    public void SortedSet_Empty()
    {
        var r = RT(new SortedSet<int>());
        Assert.IsNotNull(r);
        Assert.AreEqual(0, r.Count);
    }

    [TestMethod]
    public void SortedSet_Int()
    {
        var input = new SortedSet<int> { 5, 1, 3, 2, 4 };
        var output = RT(input);
        Assert.AreEqual(input.Count, output.Count);
        foreach (int x in input) Assert.IsTrue(output.Contains(x));
    }

    [TestMethod]
    public void SortedSet_IsSortedAfterRT()
    {
        var input = new SortedSet<int> { 50, 10, 30 };
        var output = RT(input);
        int prev = int.MinValue;
        foreach (int x in output)
        {
            Assert.IsTrue(x > prev, "Нарушен порядок сортировки");
            prev = x;
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // Uri
    // ════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public void Uri_Null() => Assert.IsNull(RT<Uri?>(null));

    [TestMethod]
    public void Uri_Absolute()
    {
        var input  = new Uri("https://example.com/path?q=1#frag");
        var output = RT(input);
        Assert.AreEqual(input.ToString(), output.ToString());
    }

    [TestMethod]
    public void Uri_Relative()
    {
        var input  = new Uri("/api/v1/data", UriKind.Relative);
        var output = RT(input);
        Assert.AreEqual(input.ToString(), output.ToString());
    }

    [TestMethod]
    public void Uri_WithSpecialChars()
    {
        var input  = new Uri("http://пример.рф/путь");
        var output = RT(input);
        Assert.AreEqual(input.ToString(), output.ToString());
    }

    // ════════════════════════════════════════════════════════════════════════
    // Version
    // ════════════════════════════════════════════════════════════════════════

    [TestMethod]
    public void Version_Null() => Assert.IsNull(RT<Version?>(null));

    [TestMethod]
    public void Version_TwoComponent()
    {
        var v = new Version(1, 2);
        Assert.AreEqual(v, RT(v));
    }

    [TestMethod]
    public void Version_ThreeComponent()
    {
        var v = new Version(3, 14, 159);
        Assert.AreEqual(v, RT(v));
    }

    [TestMethod]
    public void Version_FourComponent()
    {
        var v = new Version(1, 0, 0, 42);
        Assert.AreEqual(v, RT(v));
    }

    [TestMethod]
    public void Version_Zero() => Assert.AreEqual(new Version(0, 0), RT(new Version(0, 0)));
}
