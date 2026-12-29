namespace SP.ParityTests;

[TestClass]
public class PropertyTests
{
    [TestMethod]
    public void PropOnly_Basic()
    {
        var input  = new PropOnlyClass { Id = 42, Name = "hello", Score = 3.14f };
        var output = RoundTrip(ForPropOnlyClass, input);
        Assert.AreEqual(input.Id,    output.Id);
        Assert.AreEqual(input.Name,  output.Name);
        Assert.AreEqual(input.Score, output.Score);
    }

    [TestMethod]
    public void PropOnly_Null()
    {
        Assert.IsNull(RoundTrip(ForPropOnlyClass, null!));
    }

    [TestMethod]
    public void PropOnly_NullString()
    {
        var input  = new PropOnlyClass { Id = 1, Name = null, Score = 0f };
        var output = RoundTrip(ForPropOnlyClass, input);
        Assert.AreEqual(1,   output.Id);
        Assert.IsNull(output.Name);
        Assert.AreEqual(0f,  output.Score);
    }

    [TestMethod]
    public void PropOnly_NegativeValues()
    {
        var input  = new PropOnlyClass { Id = int.MinValue, Name = "neg", Score = float.NegativeInfinity };
        var output = RoundTrip(ForPropOnlyClass, input);
        Assert.AreEqual(input.Id,    output.Id);
        Assert.AreEqual(input.Name,  output.Name);
        Assert.AreEqual(input.Score, output.Score);
    }

    [TestMethod]
    public void PropStruct_Basic()
    {
        var input  = new PropStruct { X = -5, Y = 100 };
        var output = RoundTrip(ForPropStruct, input);
        Assert.AreEqual(input.X, output.X);
        Assert.AreEqual(input.Y, output.Y);
    }

    [TestMethod]
    public void PropStruct_Zero()
    {
        var input  = new PropStruct { X = 0, Y = 0 };
        var output = RoundTrip(ForPropStruct, input);
        Assert.AreEqual(0, output.X);
        Assert.AreEqual(0, output.Y);
    }

    [TestMethod]
    public void PropStruct_Extremes()
    {
        var input  = new PropStruct { X = int.MinValue, Y = int.MaxValue };
        var output = RoundTrip(ForPropStruct, input);
        Assert.AreEqual(input.X, output.X);
        Assert.AreEqual(input.Y, output.Y);
    }

    [TestMethod]
    public void Mixed_FieldsAndProps_Basic()
    {
        var input  = new MixedClass { FieldA = 7, PropB = 13, PropC = "mixed" };
        var output = RoundTrip(ForMixedClass, input);
        Assert.AreEqual(input.FieldA, output.FieldA);
        Assert.AreEqual(input.PropB,  output.PropB);
        Assert.AreEqual(input.PropC,  output.PropC);
    }

    [TestMethod]
    public void Mixed_NullStringProp()
    {
        var input  = new MixedClass { FieldA = 0, PropB = 0, PropC = null };
        var output = RoundTrip(ForMixedClass, input);
        Assert.IsNull(output.PropC);
        Assert.AreEqual(0, output.FieldA);
        Assert.AreEqual(0, output.PropB);
    }

    [TestMethod]
    public void NotPackProp_SecretExcluded()
    {
        var input = new ClassWithNotPackProp { Value = 42, Secret = 9999 };

        var output = RoundTrip(ForClassWithNotPackProp, input);
        Assert.AreEqual(42, output.Value);
        Assert.AreEqual(0,  output.Secret, "Свойство с [NotPack] не должно упаковываться");
    }

    [TestMethod]
    public void StaticProp_Excluded()
    {
        ClassWithStaticProp.StaticProp = 123;

        var input  = new ClassWithStaticProp { InstanceVal = 55 };
        var output = RoundTrip(ForClassWithStaticProp, input);

        Assert.AreEqual(55, output.InstanceVal);

        ClassWithStaticProp.StaticProp = 999;
        var output2 = RoundTrip(ForClassWithStaticProp, input);
        Assert.AreEqual(55, output2.InstanceVal,
            "Статическое свойство не должно присутствовать в упаковке");
    }

    [TestMethod]
    public void PropOnly_CalcNeedSize_PositiveAndConsistent()
    {
        var packer = ForPropOnlyClass;
        var obj    = new PropOnlyClass { Id = 1, Name = "abc", Score = 1f };
        int sz1    = packer.Size(obj);
        int sz2    = packer.Size(obj);
        Assert.IsTrue(sz1 > 0);
        Assert.AreEqual(sz1, sz2);
    }

    [TestMethod]
    public void Mixed_CalcNeedSize_Positive()
    {
        var packer = ForMixedClass;
        int sz = packer.Size(new MixedClass { FieldA = 1, PropB = 2, PropC = "x" });
        Assert.IsTrue(sz > 0);
    }
}
