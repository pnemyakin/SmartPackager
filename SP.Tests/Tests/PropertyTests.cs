using SP.Tests.DataClasses;
using SmartPackager;

namespace SP.Tests.Tests;

/// <summary>
/// Тесты для упаковки свойств (авто-свойства, NotPack, статические, микс полей и свойств).
/// Регрессия для фикса: property.GetGetMethod(false) == null  →  != null
/// </summary>
[TestClass]
public class PropertyTests
{
    private static T RT<T>(T v) => TestHelpers.RoundTrip(v);

    // ── PropOnlyClass: класс только из авто-свойств ───────────────────────────

    [TestMethod]
    public void PropOnly_Basic()
    {
        var input  = new PropOnlyClass { Id = 42, Name = "hello", Score = 3.14f };
        var output = RT(input);
        Assert.AreEqual(input.Id,    output.Id);
        Assert.AreEqual(input.Name,  output.Name);
        Assert.AreEqual(input.Score, output.Score);
    }

    [TestMethod]
    public void PropOnly_Null()
    {
        Assert.IsNull(RT<PropOnlyClass?>(null));
    }

    [TestMethod]
    public void PropOnly_NullString()
    {
        var input  = new PropOnlyClass { Id = 1, Name = null, Score = 0f };
        var output = RT(input);
        Assert.AreEqual(1,   output.Id);
        Assert.IsNull(output.Name);
        Assert.AreEqual(0f,  output.Score);
    }

    [TestMethod]
    public void PropOnly_NegativeValues()
    {
        var input  = new PropOnlyClass { Id = int.MinValue, Name = "neg", Score = float.NegativeInfinity };
        var output = RT(input);
        Assert.AreEqual(input.Id,    output.Id);
        Assert.AreEqual(input.Name,  output.Name);
        Assert.AreEqual(input.Score, output.Score);
    }

    // ── PropStruct: структура с авто-свойствами ───────────────────────────────

    [TestMethod]
    public void PropStruct_Basic()
    {
        var input  = new PropStruct { X = -5, Y = 100 };
        var output = RT(input);
        Assert.AreEqual(input.X, output.X);
        Assert.AreEqual(input.Y, output.Y);
    }

    [TestMethod]
    public void PropStruct_Zero()
    {
        var input  = new PropStruct { X = 0, Y = 0 };
        var output = RT(input);
        Assert.AreEqual(0, output.X);
        Assert.AreEqual(0, output.Y);
    }

    [TestMethod]
    public void PropStruct_Extremes()
    {
        var input  = new PropStruct { X = int.MinValue, Y = int.MaxValue };
        var output = RT(input);
        Assert.AreEqual(input.X, output.X);
        Assert.AreEqual(input.Y, output.Y);
    }

    // ── MixedClass: поля + свойства вместе ───────────────────────────────────

    [TestMethod]
    public void Mixed_FieldsAndProps_Basic()
    {
        var input  = new MixedClass { FieldA = 7, PropB = 13, PropC = "mixed" };
        var output = RT(input);
        Assert.AreEqual(input.FieldA, output.FieldA);
        Assert.AreEqual(input.PropB,  output.PropB);
        Assert.AreEqual(input.PropC,  output.PropC);
    }

    [TestMethod]
    public void Mixed_NullStringProp()
    {
        var input  = new MixedClass { FieldA = 0, PropB = 0, PropC = null };
        var output = RT(input);
        Assert.IsNull(output.PropC);
        Assert.AreEqual(0, output.FieldA);
        Assert.AreEqual(0, output.PropB);
    }

    // ── ClassWithNotPackProp: property.GetCustomAttribute<NotPackAttribute>() ─

    [TestMethod]
    public void NotPackProp_SecretExcluded()
    {
        var input = new ClassWithNotPackProp { Value = 42, Secret = 9999 };
        // Secret помечен [NotPack] — должен упаковываться в default(0), не в 9999
        var output = RT(input);
        Assert.AreEqual(42, output.Value);
        Assert.AreEqual(0,  output.Secret, "Свойство с [NotPack] не должно упаковываться");
    }

    // ── ClassWithStaticProp: статическое свойство исключается ─────────────────

    [TestMethod]
    public void StaticProp_Excluded()
    {
        ClassWithStaticProp.StaticProp = 123; // устанавливаем статическое

        var input  = new ClassWithStaticProp { InstanceVal = 55 };
        var output = RT(input);

        // Только InstanceVal должен упаковываться
        Assert.AreEqual(55, output.InstanceVal);

        // Статическое поле никак не должно влиять на roundtrip
        ClassWithStaticProp.StaticProp = 999;
        var output2 = RT(input);
        Assert.AreEqual(55, output2.InstanceVal,
            "Статическое свойство не должно присутствовать в упаковке");
    }

    // ── CalcNeedSize консистентен ─────────────────────────────────────────────

    [TestMethod]
    public void PropOnly_CalcNeedSize_PositiveAndConsistent()
    {
        var packer = Packager.Create<PropOnlyClass>();
        var obj    = new PropOnlyClass { Id = 1, Name = "abc", Score = 1f };
        int sz1    = packer.CalcNeedSize(obj);
        int sz2    = packer.CalcNeedSize(obj);
        Assert.IsTrue(sz1 > 0);
        Assert.AreEqual(sz1, sz2);
    }

    [TestMethod]
    public void Mixed_CalcNeedSize_Positive()
    {
        var packer = Packager.Create<MixedClass>();
        int sz = packer.CalcNeedSize(new MixedClass { FieldA = 1, PropB = 2, PropC = "x" });
        Assert.IsTrue(sz > 0);
    }
}
