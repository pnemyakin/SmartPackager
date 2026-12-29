namespace SP.ParityTests;

[TestClass]
public class ClassAndStructTests
{
    [TestMethod]
    public void SimpleClass_Null() => Assert.IsNull(RoundTrip(ForSimpleClass, null!));

    [TestMethod]
    public void SimpleClass_Basic()
    {
        var input = new SimpleClass { Id = 42, Name = "TestName", Value = 3.14f };
        var output = RoundTrip(ForSimpleClass, input);
        Assert.AreEqual(input.Id,    output.Id);
        Assert.AreEqual(input.Name,  output.Name);
        Assert.AreEqual(input.Value, output.Value);
    }

    [TestMethod]
    public void SimpleClass_NullName()
    {
        var input = new SimpleClass { Id = 1, Name = null, Value = -1f };
        var output = RoundTrip(ForSimpleClass, input);
        Assert.AreEqual(input.Id, output.Id);
        Assert.IsNull(output.Name);
    }

    [TestMethod]
    public void SimpleClass_ZeroValues()
    {
        var input = new SimpleClass { Id = 0, Name = string.Empty, Value = 0f };
        var output = RoundTrip(ForSimpleClass, input);
        Assert.AreEqual(0, output.Id);
        Assert.AreEqual(string.Empty, output.Name);
        Assert.AreEqual(0f, output.Value);
    }

    [TestMethod]
    public void OuterClass_WithInner()
    {
        var input = new OuterClass
        {
            Inner = new SimpleClass { Id = 7, Name = "inner", Value = 1.5f },
            Extra = 99
        };
        var output = RoundTrip(ForOuterClass, input);
        Assert.AreEqual(input.Extra,       output.Extra);
        Assert.IsNotNull(output.Inner);
        Assert.AreEqual(input.Inner.Id,    output.Inner.Id);
        Assert.AreEqual(input.Inner.Name,  output.Inner.Name);
        Assert.AreEqual(input.Inner.Value, output.Inner.Value);
    }

    [TestMethod]
    public void OuterClass_NullInner()
    {
        var input = new OuterClass { Inner = null, Extra = 5 };
        var output = RoundTrip(ForOuterClass, input);
        Assert.IsNull(output.Inner);
        Assert.AreEqual(5, output.Extra);
    }

    [TestMethod]
    public void ClassWithVec3_Basic()
    {
        var input = new ClassWithVec3 { Position = new Vec3 { X = 1f, Y = 2f, Z = 3f }, Label = "origin" };
        var output = RoundTrip(ForClassWithVec3, input);
        Assert.AreEqual(input.Position.X, output.Position.X);
        Assert.AreEqual(input.Position.Y, output.Position.Y);
        Assert.AreEqual(input.Position.Z, output.Position.Z);
        Assert.AreEqual(input.Label,      output.Label);
    }

    [TestMethod]
    public void ClassWithVec3_NullLabel()
    {
        var input = new ClassWithVec3 { Position = default, Label = null };
        var output = RoundTrip(ForClassWithVec3, input);
        Assert.IsNull(output.Label);
        Assert.AreEqual(0f, output.Position.X);
    }

    [TestMethod]
    public void ClassWithArrays_Basic()
    {
        var input = new ClassWithArrays { Ints = [1, 2, 3], Strings = ["a", "b", "c"] };
        var output = RoundTrip(ForClassWithArrays, input);
        CollectionAssert.AreEqual(input.Ints,    output.Ints);
        CollectionAssert.AreEqual(input.Strings, output.Strings);
    }

    [TestMethod]
    public void ClassWithArrays_NullArrays()
    {
        var input = new ClassWithArrays { Ints = null, Strings = null };
        var output = RoundTrip(ForClassWithArrays, input);
        Assert.IsNull(output.Ints);
        Assert.IsNull(output.Strings);
    }

    [TestMethod]
    public void ClassWithArrays_EmptyArrays()
    {
        var input = new ClassWithArrays { Ints = [], Strings = [] };
        var output = RoundTrip(ForClassWithArrays, input);
        Assert.IsNotNull(output.Ints);
        Assert.IsNotNull(output.Strings);
        Assert.AreEqual(0, output.Ints.Length);
        Assert.AreEqual(0, output.Strings.Length);
    }

    [TestMethod]
    public void Struct_IntPair()
    {
        var input = new IntPair { A = int.MinValue, B = int.MaxValue };
        var output = RoundTrip(ForIntPair, input);
        Assert.AreEqual(input.A, output.A);
        Assert.AreEqual(input.B, output.B);
    }
}
