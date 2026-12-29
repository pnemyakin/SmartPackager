namespace SP.ParityTests;

[TestClass]
public class MoreCollectionTests
{
    [TestMethod]
    public void Nullable_Int_Null()   => Assert.IsNull(RoundTrip(ForIntNullable, null!));

    [TestMethod]
    public void Nullable_Int_Value()
    {
        int? v = 42;
        Assert.AreEqual(v, RoundTrip(ForIntNullable, v));
    }

    [TestMethod]
    public void Nullable_Int_MinMax()
    {
        Assert.AreEqual((int?)int.MinValue, RoundTrip(ForIntNullable, (int?)int.MinValue));
        Assert.AreEqual((int?)int.MaxValue, RoundTrip(ForIntNullable, (int?)int.MaxValue));
    }

    [TestMethod]
    public void Nullable_Float_Null()  => Assert.IsNull(RoundTrip(ForFloatNullable, null!));

    [TestMethod]
    public void Nullable_Float_NaN()
    {
        float? v = float.NaN;
        Assert.IsTrue(float.IsNaN(RoundTrip(ForFloatNullable, v)!.Value));
    }

    [TestMethod]
    public void Nullable_Bool_True()   => Assert.AreEqual((bool?)true,  RoundTrip(ForBoolNullable, (bool?)true));

    [TestMethod]
    public void Nullable_Bool_False()  => Assert.AreEqual((bool?)false, RoundTrip(ForBoolNullable, (bool?)false));

    [TestMethod]
    public void Nullable_Bool_Null()   => Assert.IsNull(RoundTrip(ForBoolNullable, null!));

    [TestMethod]
    public void Nullable_Double_Value()
    {
        double? v = Math.PI;
        Assert.AreEqual(v, RoundTrip(ForDoubleNullable, v));
    }

    [TestMethod]
    public void HashSet_Null() => Assert.IsNull(RoundTrip(ForHashSetInt, null!));

    [TestMethod]
    public void HashSet_Empty()
    {
        var r = RoundTrip(ForHashSetInt, new HashSet<int>());
        Assert.IsNotNull(r);
        Assert.AreEqual(0, r.Count);
    }

    [TestMethod]
    public void HashSet_Int()
    {
        var input = new HashSet<int> { 1, 2, 3, -999, int.MaxValue };
        var output = RoundTrip(ForHashSetInt, input);
        Assert.AreEqual(input.Count, output.Count);
        foreach (int x in input) Assert.IsTrue(output.Contains(x), $"Missing {x}");
    }

    [TestMethod]
    public void HashSet_String()
    {
        var input = new HashSet<string?> { "alpha", "beta", "gamma", null };
        var output = RoundTrip(ForHashSetString, input);
        Assert.AreEqual(input.Count, output.Count);
        foreach (string? s in input) Assert.IsTrue(output.Contains(s), $"Missing '{s}'");
    }

    [TestMethod]
    public void HashSet_NoDuplicatesAfterRT()
    {
        var input = new HashSet<int> { 10, 20, 30 };
        var output = RoundTrip(ForHashSetInt, input);

        Assert.AreEqual(input.Count, output.Count);
    }

    [TestMethod]
    public void Queue_Null() => Assert.IsNull(RoundTrip(ForQueueInt, null!));

    [TestMethod]
    public void Queue_Empty()
    {
        var r = RoundTrip(ForQueueInt, new Queue<int>());
        Assert.IsNotNull(r);
        Assert.AreEqual(0, r.Count);
    }

    [TestMethod]
    public void Queue_OrderPreserved()
    {
        var input = new Queue<int>();
        input.Enqueue(1); input.Enqueue(2); input.Enqueue(3);

        var output = RoundTrip(ForQueueInt, input);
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

        var output = RoundTrip(ForQueueString, input);
        Assert.AreEqual("first", output.Dequeue());
        Assert.IsNull(output.Dequeue());
        Assert.AreEqual("last", output.Dequeue());
    }

    [TestMethod]
    public void Stack_Null() => Assert.IsNull(RoundTrip(ForStackInt, null!));

    [TestMethod]
    public void Stack_Empty()
    {
        var r = RoundTrip(ForStackInt, new Stack<int>());
        Assert.IsNotNull(r);
        Assert.AreEqual(0, r.Count);
    }

    [TestMethod]
    public void Stack_OrderPreserved()
    {
        var input = new Stack<int>();
        input.Push(1); input.Push(2); input.Push(3);

        var output = RoundTrip(ForStackInt, input);
        Assert.AreEqual(3, output.Count);
        Assert.AreEqual(3, output.Pop());
        Assert.AreEqual(2, output.Pop());
        Assert.AreEqual(1, output.Pop());
    }

    [TestMethod]
    public void Stack_String()
    {
        var input = new Stack<string?>();
        input.Push("bottom"); input.Push(null); input.Push("top");

        var output = RoundTrip(ForStackString, input);
        Assert.AreEqual("top", output.Pop());
        Assert.IsNull(output.Pop());
        Assert.AreEqual("bottom", output.Pop());
    }

    [TestMethod]
    public void SortedDict_Null() => Assert.IsNull(RoundTrip(ForSortedDictionaryIntString, null!));

    [TestMethod]
    public void SortedDict_Empty()
    {
        var r = RoundTrip(ForSortedDictionaryIntString, new SortedDictionary<int, string>());
        Assert.IsNotNull(r);
        Assert.AreEqual(0, r.Count);
    }

    [TestMethod]
    public void SortedDict_IntString()
    {
        var input = new SortedDictionary<int, string?> { [3] = "c", [1] = "a", [2] = "b" };
        var output = RoundTrip(ForSortedDictionaryIntString, input);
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
        var output = RoundTrip(ForSortedDictionaryIntInt, input);

        int prev = int.MinValue;
        foreach (int k in output.Keys)
        {
            Assert.IsTrue(k > prev, "Нарушен порядок сортировки");
            prev = k;
        }
    }

    [TestMethod]
    public void SortedSet_Null() => Assert.IsNull(RoundTrip(ForSortedSetInt, null!));

    [TestMethod]
    public void SortedSet_Empty()
    {
        var r = RoundTrip(ForSortedSetInt, new SortedSet<int>());
        Assert.IsNotNull(r);
        Assert.AreEqual(0, r.Count);
    }

    [TestMethod]
    public void SortedSet_Int()
    {
        var input = new SortedSet<int> { 5, 1, 3, 2, 4 };
        var output = RoundTrip(ForSortedSetInt, input);
        Assert.AreEqual(input.Count, output.Count);
        foreach (int x in input) Assert.IsTrue(output.Contains(x));
    }

    [TestMethod]
    public void SortedSet_IsSortedAfterRT()
    {
        var input = new SortedSet<int> { 50, 10, 30 };
        var output = RoundTrip(ForSortedSetInt, input);
        int prev = int.MinValue;
        foreach (int x in output)
        {
            Assert.IsTrue(x > prev, "Нарушен порядок сортировки");
            prev = x;
        }
    }

    [TestMethod]
    public void Uri_Null() => Assert.IsNull(RoundTrip(ForUri, null!));

    [TestMethod]
    public void Uri_Absolute()
    {
        var input  = new Uri("https://example.com/path?q=1#frag");
        var output = RoundTrip(ForUri, input);
        Assert.AreEqual(input.ToString(), output.ToString());
    }

    [TestMethod]
    public void Uri_Relative()
    {
        var input  = new Uri("/api/v1/data", UriKind.Relative);
        var output = RoundTrip(ForUri, input);
        Assert.AreEqual(input.ToString(), output.ToString());
    }

    [TestMethod]
    public void Uri_WithSpecialChars()
    {
        var input  = new Uri("http://пример.рф/путь");
        var output = RoundTrip(ForUri, input);
        Assert.AreEqual(input.ToString(), output.ToString());
    }

    [TestMethod]
    public void Version_Null() => Assert.IsNull(RoundTrip(ForVersion, null!));

    [TestMethod]
    public void Version_TwoComponent()
    {
        var v = new Version(1, 2);
        Assert.AreEqual(v, RoundTrip(ForVersion, v));
    }

    [TestMethod]
    public void Version_ThreeComponent()
    {
        var v = new Version(3, 14, 159);
        Assert.AreEqual(v, RoundTrip(ForVersion, v));
    }

    [TestMethod]
    public void Version_FourComponent()
    {
        var v = new Version(1, 0, 0, 42);
        Assert.AreEqual(v, RoundTrip(ForVersion, v));
    }

    [TestMethod]
    public void Version_Zero() => Assert.AreEqual(new Version(0, 0), RoundTrip(ForVersion, new Version(0, 0)));
}
