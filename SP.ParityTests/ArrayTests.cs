namespace SP.ParityTests;

[TestClass]
public class ArrayTests
{
    [TestMethod] public void IntArray_Null()  => Assert.IsNull(RoundTrip(ForIntArray, null!));
    [TestMethod] public void IntArray_Empty() => Assert.AreEqual(0, RoundTrip(ForIntArray, Array.Empty<int>()).Length);

    [TestMethod]
    public void IntArray_Values()
    {
        int[] data = [1, 2, 3, -100, int.MaxValue, int.MinValue];
        CollectionAssert.AreEqual(data, RoundTrip(ForIntArray, data));
    }

    [TestMethod]
    public void IntArray_Large()
    {
        int[] data = Enumerable.Range(0, 50_000).ToArray();
        CollectionAssert.AreEqual(data, RoundTrip(ForIntArray, data));
    }

    [TestMethod] public void StringArray_Null()  => Assert.IsNull(RoundTrip(ForStringArray, null!));
    [TestMethod] public void StringArray_Empty() => Assert.AreEqual(0, RoundTrip(ForStringArray, Array.Empty<string>()).Length);

    [TestMethod]
    public void StringArray_WithNulls()
    {
        string?[] input = ["a", null, "c", null, ""];
        var output = RoundTrip(ForStringArray, input);
        Assert.AreEqual(input.Length, output.Length);
        for (int i = 0; i < input.Length; i++)
            Assert.AreEqual(input[i], output[i]);
    }

    [TestMethod] public void JaggedArray_Null()  => Assert.IsNull(RoundTrip(ForIntArrayArray, null!));

    [TestMethod]
    public void JaggedArray_WithNullInner()
    {
        int[]?[] input = [[1, 2, 3], null, [4, 5]];
        var output = RoundTrip(ForIntArrayArray, input);
        Assert.AreEqual(3, output.Length);
        CollectionAssert.AreEqual(input[0], output[0]);
        Assert.IsNull(output[1]);
        CollectionAssert.AreEqual(input[2], output[2]);
    }

    [TestMethod]
    public void JaggedArray_Irregular()
    {
        int[][] input = [[], [1], [1, 2], [1, 2, 3]];
        var output = RoundTrip(ForIntArrayArray, input);
        Assert.AreEqual(4, output.Length);
        for (int i = 0; i < input.Length; i++)
            CollectionAssert.AreEqual(input[i], output[i]);
    }

    [TestMethod]
    public void TripleJagged_Simple()
    {
        int[][][] input = [[[1, 2], [3]], [[4, 5, 6]]];
        var output = RoundTrip(ForIntArrayArrayArray, input);
        Assert.AreEqual(2, output.Length);
        CollectionAssert.AreEqual(input[0][0], output[0][0]);
        CollectionAssert.AreEqual(input[0][1], output[0][1]);
        CollectionAssert.AreEqual(input[1][0], output[1][0]);
    }

    [TestMethod]
    public void MultiDim2D()
    {
        var input = new int[3, 4];
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 4; j++)
                input[i, j] = i * 10 + j;

        var output = RoundTrip(ForIntMatrix, input);
        Assert.AreEqual(3, output.GetLength(0));
        Assert.AreEqual(4, output.GetLength(1));
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 4; j++)
                Assert.AreEqual(input[i, j], output[i, j]);
    }

    [TestMethod]
    public void MultiDim3D()
    {
        var input = new int[2, 3, 4];
        for (int i = 0; i < 2; i++)
        for (int j = 0; j < 3; j++)
        for (int k = 0; k < 4; k++)
            input[i, j, k] = i + j + k;

        var output = RoundTrip(ForIntCube, input);
        for (int i = 0; i < 2; i++)
        for (int j = 0; j < 3; j++)
        for (int k = 0; k < 4; k++)
            Assert.AreEqual(input[i, j, k], output[i, j, k]);
    }

    [TestMethod]
    public void FloatArray_SpecialValues()
    {
        float[] input = [0f, float.MinValue, float.MaxValue, float.NaN, float.PositiveInfinity, float.NegativeInfinity];
        var output = RoundTrip(ForFloatArray, input);
        Assert.AreEqual(input.Length, output.Length);
        for (int i = 0; i < input.Length; i++)
        {
            if (float.IsNaN(input[i])) Assert.IsTrue(float.IsNaN(output[i]));
            else Assert.AreEqual(input[i], output[i]);
        }
    }
}
