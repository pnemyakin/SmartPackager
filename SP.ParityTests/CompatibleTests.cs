namespace SP.ParityTests;

[TestClass]
public class CompatibleTests
{
    [TestMethod]
    public void RoundTrip_SameVersion_Class()
    {
        var packer = ForPlayerV1;
        var original = new PlayerV1 { Name = "Alex", Level = 5, HP = 100.0f };
        byte[] bytes = packer.Compatible.Pack(original);

        var report = packer.Compatible.CheckCompatibility(bytes);
        Assert.AreEqual(CompatibilityStatus.Compatible, report.Status);
        Assert.IsTrue(report.CanUnpack);
        Assert.AreEqual(0, report.Warnings.Count);

        var result = packer.Compatible.Unpack(bytes);
        Assert.AreEqual("Alex", result.Name);
        Assert.AreEqual(5, result.Level);
        Assert.AreEqual(100.0f, result.HP);
    }

    [TestMethod]
    public void RoundTrip_SameVersion_Struct()
    {
        var packer = ForVec2;
        var original = new Vec2 { X = 1.5f, Y = 2.5f };
        byte[] bytes = packer.Compatible.Pack(original);

        var report = packer.Compatible.CheckCompatibility(bytes);
        Assert.AreEqual(CompatibilityStatus.Compatible, report.Status);

        var result = packer.Compatible.Unpack(bytes);
        Assert.AreEqual(1.5f, result.X);
        Assert.AreEqual(2.5f, result.Y);
    }

    [TestMethod]
    public void FieldAdded_NewField_GetsDefault()
    {
        var packerV1 = ForPlayerV1;
        var original = new PlayerV1 { Name = "Alex", Level = 5, HP = 80.0f };
        byte[] bytes = packerV1.Compatible.Pack(original);

        var packerV2 = ForPlayerV2;
        var report = packerV2.Compatible.CheckCompatibility(bytes);
        Assert.AreEqual(CompatibilityStatus.CompatibleWithWarnings, report.Status);
        Assert.IsTrue(report.CanUnpack);
        Assert.IsTrue(report.Warnings.Any(w => w.Reason == WarningReason.FieldAdded));

        var result = packerV2.Compatible.Unpack(bytes);
        Assert.AreEqual("Alex", result.Name);
        Assert.AreEqual(5, result.Level);
        Assert.AreEqual(80.0f, result.Health);

        Assert.AreEqual(100.0f, result.Mana);
    }

    [TestMethod]
    public void FieldRenamed_FindsViaFormerlyNamed()
    {
        var packerV1 = ForPlayerV1;
        var original = new PlayerV1 { Name = "Alex", Level = 5, HP = 75.0f };
        byte[] bytes = packerV1.Compatible.Pack(original);

        var packerV2 = ForPlayerV2;
        var result = packerV2.Compatible.Unpack(bytes);
        Assert.AreEqual(75.0f, result.Health);
    }

    [TestMethod]
    public void TypeChanged_AutoConvert_IntToLong()
    {
        var packerV2 = ForPlayerV2;
        var original = new PlayerV2 { Name = "Alex", Level = 5, Health = 80.0f };
        byte[] bytes = packerV2.Compatible.Pack(original);

        var packerV3 = ForPlayerV3;
        var report = packerV3.Compatible.CheckCompatibility(bytes);
        var actual = packerV3.Compatible.Unpack(bytes);
        Assert.AreEqual(5L, actual.Experience);
        Assert.AreEqual("Physical", actual.DamageType);

        Assert.AreEqual(CompatibilityStatus.CompatibleWithWarnings, report.Status);
    }

    [TestMethod]
    public void CriticalField_Missing_BecomesIncompatible()
    {
        var packerV1 = ForPlayerV1;
        var original = new PlayerV1 { Name = "Alex", Level = 5, HP = 80.0f };
        byte[] bytes = packerV1.Compatible.Pack(original);

        var packerV4 = ForPlayerV4;
        var report = packerV4.Compatible.CheckCompatibility(bytes);
        Assert.AreEqual(CompatibilityStatus.Incompatible, report.Status);
        Assert.IsFalse(report.CanUnpack);
        Assert.IsTrue(report.Errors.Any(e => e.Reason == WarningReason.CriticalFieldUnavailable));

        Assert.ThrowsException<IncompatibleDataException>(() =>
            packerV4.Compatible.Unpack(bytes));
    }

    [TestMethod]
    public void InvalidData_WrongSignature_Throws()
    {
        byte[] garbage = new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07 };
        var packer = ForPlayerV1;
        Assert.ThrowsException<FormatException>(() => packer.Compatible.CheckCompatibility(garbage));
    }

    [TestMethod]
    public void RoundTrip_String_Compatible()
    {
        var packer = ForString;
        var original = "Hello, SmartPackager!";
        byte[] bytes = packer.Compatible.Pack(original);

        var report = packer.Compatible.CheckCompatibility(bytes);
        Assert.AreEqual(CompatibilityStatus.Compatible, report.Status);

        var result = packer.Compatible.Unpack(bytes);
        Assert.AreEqual(original, result);
    }

    [TestMethod]
    public void RoundTrip_Int_Compatible()
    {
        var packer = ForInt;
        byte[] bytes = packer.Compatible.Pack(42);

        var report = packer.Compatible.CheckCompatibility(bytes);
        Assert.AreEqual(CompatibilityStatus.Compatible, report.Status);

        var result = packer.Compatible.Unpack(bytes);
        Assert.AreEqual(42, result);
    }

    [TestMethod]
    public void RoundTrip_NullString_Compatible()
    {
        var packer = ForString;
        byte[] bytes = packer.Compatible.Pack(null!);
        var result = packer.Compatible.Unpack(bytes);
        Assert.IsNull(result);
    }

    [TestMethod]
    public void NestedType_RoundTrip_Works()
    {
        var packer = ForOuterClassV1;
        var original = new OuterClassV1
        {
            Id = 1,
            Inner = new SimpleClass { Id = 10, Name = "Inner", Value = 3.14f }
        };
        byte[] bytes = packer.Compatible.Pack(original);

        var report = packer.Compatible.CheckCompatibility(bytes);
        Assert.AreEqual(CompatibilityStatus.Compatible, report.Status);

        Assert.AreEqual(2, report.Schema.Count(t => t.Kind == "Class"));

        var result = packer.Compatible.Unpack(bytes);
        Assert.AreEqual(1, result.Id);
        Assert.IsNotNull(result.Inner);
        Assert.AreEqual(10, result.Inner.Id);
        Assert.AreEqual("Inner", result.Inner.Name);
        Assert.AreEqual(3.14f, result.Inner.Value);
    }

    [TestMethod]
    public void NestedType_NewFieldAdded_GetsDefault()
    {
        var packerV1 = ForOuterClassV1;
        var original = new OuterClassV1
        {
            Id = 5,
            Inner = new SimpleClass { Id = 99, Name = "Test", Value = 1.0f }
        };
        byte[] bytes = packerV1.Compatible.Pack(original);

        var packerV2 = ForOuterClassV2;
        var report = packerV2.Compatible.CheckCompatibility(bytes);
        Assert.AreEqual(CompatibilityStatus.CompatibleWithWarnings, report.Status);
        Assert.IsTrue(report.Warnings.Any(w => w.Reason == WarningReason.FieldAdded));

        var result = packerV2.Compatible.Unpack(bytes);
        Assert.AreEqual(5, result.Id);
        Assert.IsNotNull(result.Inner);
        Assert.AreEqual(99, result.Inner.Id);
        Assert.AreEqual("Test", result.Inner.Name);
        Assert.AreEqual(42.0f, result.Extra);
    }

    [TestMethod]
    public void NestedType_NullInner_Works()
    {
        var packer = ForOuterClassV1;
        var original = new OuterClassV1 { Id = 7, Inner = null };
        byte[] bytes = packer.Compatible.Pack(original);
        var result = packer.Compatible.Unpack(bytes);
        Assert.AreEqual(7, result.Id);
        Assert.IsNull(result.Inner);
    }

    [TestMethod]
    public void SelfRef_RoundTrip_Works()
    {
        var packer = ForSelfRefNode;
        var original = new SelfRefNode { Value = 1, Next = new SelfRefNode { Value = 2, Next = null } };
        byte[] bytes = packer.Compatible.Pack(original);

        var report = packer.Compatible.CheckCompatibility(bytes);
        Assert.AreEqual(CompatibilityStatus.Compatible, report.Status);

        var result = packer.Compatible.Unpack(bytes);
        Assert.AreEqual(1, result.Value);
        Assert.IsNotNull(result.Next);
        Assert.AreEqual(2, result.Next.Value);
        Assert.IsNull(result.Next.Next);
    }

    [TestMethod]
    public void SelfRef_Cycle_Works()
    {
        var packer = ForSelfRefNode;
        var node = new SelfRefNode { Value = 1 };
        node.Next = node;

        byte[] bytes = packer.Compatible.Pack(node);
        var result = packer.Compatible.Unpack(bytes);
        Assert.AreEqual(1, result.Value);
        Assert.AreSame(result, result.Next);
    }

    [TestMethod]
    public void CriticalNestedField_Missing_BecomesIncompatible()
    {
        var packerStr = ForString;
        byte[] bytes = packerStr.Compatible.Pack("test");

        var packerContainer = ForContainerWithCritical;
        var report = packerContainer.Compatible.CheckCompatibility(bytes);
        Assert.AreEqual(CompatibilityStatus.Incompatible, report.Status);
    }
}
