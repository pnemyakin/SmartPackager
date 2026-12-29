using System.Buffers.Binary;
using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using SmartPackager.Compatible;
using SP.WireTests;
using static SmartPackager.Generated.SP_WireTestsPacks;

[assembly: PackRoot(typeof(SaveA), "Save1", Compatible = true)]
[assembly: PackRoot(typeof(SaveB), "Save2", Compatible = true)]
[assembly: PackRoot(typeof(SaveC), "Save3", Compatible = true)]
[assembly: PackRoot(typeof(RequiresContent), "Save4", Compatible = true)]
[assembly: PackRoot(typeof(RequiresType), "Save5", Compatible = true)]
[assembly: PackRoot(typeof(OldParent), "Parent1", Compatible = true)]
[assembly: PackRoot(typeof(NewParent), "Parent2", Compatible = true)]
[assembly: PackRoot(typeof(DocPoint), "SavePoint", Compatible = true)]
[assembly: PackRoot(typeof(int), "SaveInt", Compatible = true)]
[assembly: PackRoot(typeof(long), "SaveLong", Compatible = true)]
[assembly: PackRoot(typeof(string), "SaveText", Compatible = true)]
[assembly: PackRoot(typeof(DocInventory), "SaveInventory", Compatible = true)]
[assembly: PackRoot(typeof(ImmutableChain), "SaveChain", Compatible = true)]
[assembly: PackRoot(typeof(SaveConflict), "SaveConflictCodec", Compatible = true)]
[assembly: PackRoot(typeof(ChangedId), "Renumbered", Compatible = true)]
[assembly: PackRoot(typeof(DocGraphs), "SaveGraphs", Compatible = true)]
[assembly: PackGroup("SavePair", typeof(int), typeof(string), Compatible = true)]
[assembly: PackGroup("SameGraph", typeof(SaveA), typeof(SaveA), Compatible = true)]

namespace SP.WireTests;

[PackContract("player")]
public sealed class SaveA
{
    [PackField(1)] public int Level;
    public string? Name;
    public SaveA? Next;
    public float HP;
}

[PackContract("player", 2)]
public sealed class SaveB
{
    [PackField(1)] public long Xp;
    public string? Name;
    public SaveB? Next;
    [FormerlyNamed("HP")] public float Health;
    [DefaultWhenMissing(42)] public int Mana;
    public static int Instances;
    public SaveB() => Instances++;
}

[PackContract("player", 3)]
public sealed class SaveC
{
    [PackField(1), PackConvert(typeof(int), typeof(LevelConverter))] public string? Tier;
    public string? Name;
}

public static class LevelConverter
{
    public static int Calls;
    public static string Convert(int level)
    {
        Calls++;
        if (level < 0) throw new InvalidOperationException("Bad level");
        return "Tier-" + level.ToString(CultureInfo.InvariantCulture);
    }
}

[PackContract("player")]
public sealed class RequiresContent { [CriticalForCompatibility(Message = "Password is required locally.")] public string? Password; }
[PackContract("player")]
public sealed class RequiresType { public CriticalType? Content; }
[CriticalForCompatibility(Message = "Local content is required.")]
public sealed class CriticalType { public bool Flag; }

[PackContract("player")]
public sealed class SaveConflict { [PackField(1)] public string? Name; }
[PackContract("player")]
public sealed class ChangedId { [PackField(17)] public int Level; }

[PackContract("document.v1")]
public sealed class OldParent
{
    public SaveA? Abandoned;
    public SaveA? Inner;
    public int[]? OldIds;
    public List<SaveA>? Players;
}

[PackContract("document", 2), TypeAlias("document.v1")]
public sealed class NewParent
{
    public SaveB? Inner;
    [FormerlyNamed("OldIds")] public long[]? Ids;
    public List<SaveB>? Players;
    [DefaultWhenMissing("empty")] public string? Label;
}

public readonly record struct DocPoint(float X, float Y);
public sealed record DocInventory(
    InventoryRecord[] Items, IItem[] Spells, Token<string> Token, DocPoint? Point, DateOnly Date);

public sealed class DocGraphs
{
    public Dictionary<string, DocGraphs>? Links;
    public SortedDictionary<int,string>? Map;
    public Queue<int>? Queue;
    public HashSet<int>? Set;
    public SortedSet<string>? Sorted;
    public Stack<DocGraphs>? Stack;
    public ReadOnlyMemory<int> Read;
    public Memory<byte> Memory;
    public int[,][]? Grid;
    public Uri? Url;
}

[TestClass]
public sealed class CompatibleTests
{
    private static SaveA Player(int level = 5) => new() { Level = level, Name = "Alex", HP = 75.5f };

    [TestMethod]
    public void SameClassAndFastBytes()
    {
        var model = Player();
        byte[] fast = Save1.Pack(model);
        byte[] bytes = Save1.Compatible.Pack(model);
        CollectionAssert.AreEqual("SPC4"u8.ToArray(), bytes[..4]);
        Assert.AreEqual(1, fast[0]);
        Assert.AreEqual(18, fast.Length);
        Assert.ThrowsException<InvalidDataException>(() => Save1.Unpack(bytes));
        var report = Save1.Compatible.CheckCompatibility(bytes);
        Assert.AreEqual(CompatibilityStatus.Compatible, report.Status);
        Assert.IsTrue(report.CanUnpack);
        Assert.AreEqual(0, report.Warnings.Count);
        Assert.AreEqual("player", report.Schema[0].Name);
        Assert.AreEqual(1, report.Schema[0].Version);
        Assert.AreEqual(1, report.Schema[0].Fields.Single(f => f.Name == "Level").Id);
        var result = Save1.Compatible.Unpack(bytes);
        Assert.AreEqual(("Alex", 5, 75.5f), (result.Name, result.Level, result.HP));
        CollectionAssert.AreEqual(fast, Save1.Pack(result));
        CollectionAssert.AreEqual(bytes, Save1.Compatible.Pack(result));
        Assert.IsNull(Save1.Compatible.Unpack(Save1.Compatible.Pack(null!)));
    }

    [TestMethod]
    public void SameStructAndStringAndNumber()
    {
        DocPoint value = new(1.5f, 2.5f);
        Assert.AreEqual(value, SavePoint.Compatible.Unpack(SavePoint.Compatible.Pack(value)));
        Assert.AreEqual(42, SaveInt.Compatible.Unpack(SaveInt.Compatible.Pack(42)));
        Assert.AreEqual(-42L, SaveLong.Compatible.Unpack(SaveInt.Compatible.Pack(-42)));
        foreach (string? text in new[] { "текст😀", "", null })
            Assert.AreEqual(text, SaveText.Compatible.Unpack(SaveText.Compatible.Pack(text!)));
    }

    [TestMethod]
    public void AddedRenamedAndWidenedFields()
    {
        var bytes = Save1.Compatible.Pack(Player(-5));
        SaveB.Instances = 0;
        var report = Save2.Compatible.CheckCompatibility(bytes);
        Assert.AreEqual(0, SaveB.Instances);
        Assert.AreEqual(CompatibilityStatus.CompatibleWithWarnings, report.Status);
        foreach (var reason in new[] { WarningReason.FieldAdded, WarningReason.TypeConverted,
                     WarningReason.FieldRenamed, WarningReason.VersionChanged })
            Assert.IsTrue(report.Warnings.Any(w => w.Reason == reason), reason.ToString());
        var result = Save2.Compatible.Unpack(bytes);
        Assert.AreEqual(1, SaveB.Instances);
        Assert.AreEqual((-5L, "Alex", 75.5f, 42), (result.Xp, result.Name, result.Health, result.Mana));
        Assert.IsFalse(Save1.Compatible.CheckCompatibility(Save2.Compatible.Pack(result)).CanUnpack);
    }

    [TestMethod]
    public void CriticalFieldsAreCheckedBeforeConstruction()
    {
        var bytes = Save1.Compatible.Pack(Player());
        foreach (var report in new[] { Save4.Compatible.CheckCompatibility(bytes), Save5.Compatible.CheckCompatibility(bytes) })
        {
            Assert.AreEqual(CompatibilityStatus.Incompatible, report.Status);
            Assert.IsFalse(report.CanUnpack);
            Assert.IsTrue(report.Errors.Any(e => e.Reason == WarningReason.CriticalFieldUnavailable));
        }
        var ex = Assert.ThrowsException<IncompatibleDataException>(() => Save4.Compatible.Unpack(bytes));
        Assert.AreEqual("$.Password", ex.Report.Errors[0].Path);
        Assert.AreEqual("Password is required locally.", ex.Report.Errors[0].Message);
        Assert.AreEqual("Local content is required.", Save5.Compatible.CheckCompatibility(bytes).Errors.Single().Message);
        Assert.IsFalse(Save1.Compatible.CheckCompatibility(SaveText.Compatible.Pack("test")).CanUnpack);
    }

    [TestMethod]
    public void ConflictingIdsAndNamesNeverSilentlyReplaceValues()
    {
        var bytes = Save1.Compatible.Pack(Player());
        Assert.IsTrue(SaveConflictCodec.Compatible.CheckCompatibility(bytes).Errors.Any(e => e.Reason == WarningReason.AmbiguousField));
        Assert.IsFalse(Renumbered.Compatible.CheckCompatibility(bytes).CanUnpack);
    }

    [TestMethod]
    public void ExplicitConverterRunsOnlyOnceAndPropagatesErrors()
    {
        LevelConverter.Calls = 0;
        var bytes = Save1.Compatible.Pack(Player());
        var report = Save3.Compatible.CheckCompatibility(bytes);
        Assert.IsTrue(report.CanUnpack);
        Assert.AreEqual(0, LevelConverter.Calls);
        Assert.AreEqual("Tier-5", Save3.Compatible.Unpack(bytes).Tier);
        Assert.AreEqual(1, LevelConverter.Calls);
        Assert.ThrowsException<InvalidOperationException>(() => Save3.Compatible.Unpack(Save1.Compatible.Pack(Player(-1))));
    }

    [TestMethod]
    public void NestedMigrationIncludingSkippedFirstDefinition()
    {
        var a = Player();
        a.Next = a;
        var bytes = Parent1.Compatible.Pack(new() { Abandoned = a, Inner = a, Players = [a,a], OldIds = [int.MinValue, 4] });
        var report = Parent2.Compatible.CheckCompatibility(bytes);
        Assert.IsTrue(report.Warnings.Any(w => w.Reason == WarningReason.TypeRenamed));
        Assert.IsTrue(report.Warnings.Any(w => w.Reason == WarningReason.FieldRemoved));
        Assert.IsTrue(report.Schema.Any(t => t.Name == "player"));
        var result = Parent2.Compatible.Unpack(bytes);
        Assert.AreEqual("empty", result.Label);
        Assert.AreEqual(42, result.Inner!.Mana);
        Assert.AreSame(result.Inner, result.Inner.Next);
        Assert.AreSame(result.Inner, result.Players![0]);
        Assert.AreSame(result.Inner, result.Players[1]);
        CollectionAssert.AreEqual(new long[] { int.MinValue, 4 }, result.Ids!);
        Assert.IsNull(Parent2.Compatible.Unpack(Parent1.Compatible.Pack(new())).Inner);
        Assert.ThrowsException<CollectionLimitException>(() => Parent2.Compatible.Unpack(bytes, 15));
    }

    [TestMethod]
    public void SharedReferencesAndCycles()
    {
        var a = Player();
        a.Next = Player(7);
        Assert.AreEqual(7, Save1.Compatible.Unpack(Save1.Compatible.Pack(a)).Next!.Level);
        a.Next.Next = a;
        var result = Save1.Compatible.Unpack(Save1.Compatible.Pack(a));
        Assert.AreSame(result, result.Next!.Next);
        var repeated = SameGraph.Compatible.Unpack(SameGraph.Compatible.Pack((a, a)));
        Assert.AreSame(repeated.Item1, repeated.Item2);
        Assert.AreSame(repeated.Item1, repeated.Item2.Next!.Next);
        var loop = new ImmutableChain([]);
        loop.Links.Add(loop);
        Assert.ThrowsException<InvalidDataException>(() => SaveChain.Compatible.Pack(loop));
    }

    [TestMethod]
    public void BothGroupArguments()
    {
        var bytes = SavePair.Compatible.Pack((77, "second"));
        Assert.AreEqual((77, "second"), SavePair.Compatible.Unpack(bytes));
        Assert.IsFalse(SavePair.Compatible.CheckCompatibility(SaveInt.Compatible.Pack(77)).CanUnpack);
    }

    [TestMethod]
    public void RecordsNullableUnionAndStaticCustomCodec()
    {
        var item = new InventoryRecord("name", [1,2]);
        var spell = new Wand();
        spell.Next = spell;
        DocInventory value = new([item, item], [spell, new Blade(3), null!], new(42), new(1,2), new(2022,2,2));
        var result = SaveInventory.Compatible.Unpack(SaveInventory.Compatible.Pack(value));
        Assert.AreSame(result.Items[0], result.Items[1]);
        Assert.AreEqual("name", result.Items[0].Name);
        Assert.AreSame(result.Spells[0], ((Wand)result.Spells[0]).Next);
        Assert.AreEqual(new Blade(3), result.Spells[1]);
        Assert.IsNull(result.Spells[2]);
        Assert.AreEqual(value.Point, result.Point);
        Assert.AreEqual(value.Date, result.Date);
        Assert.AreEqual(42, result.Token.Key);
        Assert.IsNull(SaveInventory.Compatible.Unpack(SaveInventory.Compatible.Pack(value with { Point = null })).Point);
    }

    [TestMethod]
    public void DictionarySetStackMemoryAndRectangularArray()
    {
        var value = new DocGraphs
        {
            Links = new(StringComparer.OrdinalIgnoreCase), Map = new() { [1] = "one" },
            Queue = new([4, 3]), Set = [5, 6], Sorted = new(StringComparer.Ordinal) { "a" },
            Stack = new(), Read = new[] { 4, 5 }, Memory = new byte[] { 9 },
            Grid = new int[1, 2][], Url = new("images/data", UriKind.Relative)
        };
        value.Grid[0, 0] = [3];
        value.Grid[0, 1] = value.Grid[0, 0];
        value.Links.Add("ABC", value);
        value.Stack.Push(value);
        var bytes = SaveGraphs.Compatible.Pack(value);
        var result = SaveGraphs.Compatible.Unpack(bytes);
        Assert.AreSame(result, result.Links!["abc"]);
        Assert.AreEqual("one", result.Map![1]);
        Assert.AreEqual(4, result.Queue!.Dequeue());
        Assert.IsTrue(result.Set!.SetEquals([6, 5]));
        Assert.IsTrue(result.Sorted!.Contains("a"));
        Assert.AreSame(result, result.Stack!.Peek());
        Assert.AreEqual(4, result.Read.Span[0]);
        Assert.AreEqual(9, result.Memory.Span[0]);
        Assert.AreEqual(3, result.Grid![0,0][0]);
        Assert.AreSame(result.Grid[0,0], result.Grid[0,1]);
        Assert.AreEqual(value.Url, result.Url);
        Assert.ThrowsException<CollectionLimitException>(() => SaveGraphs.Compatible.Unpack(bytes, 5));
    }


    [TestMethod]
    public void ProducerCriticalFieldsAndTypesCannotBeDiscarded()
    {
        foreach (var bytes in new[] { Save4.Compatible.Pack(new() { Password = "keep" }),
                     Save5.Compatible.Pack(new() { Content = new() { Flag = true } }) })
        {
            Assert.AreEqual(-1, bytes.AsSpan().IndexOf("Password is required locally."u8));
            Assert.AreEqual(-1, bytes.AsSpan().IndexOf("Local content is required."u8));
            var report = Save1.Compatible.CheckCompatibility(bytes);
            Assert.IsFalse(report.CanUnpack);
            Assert.IsTrue(report.Errors.Any(e => e.Reason == WarningReason.CriticalFieldUnavailable));
            Assert.IsTrue(report.Schema[0].Fields[0].Critical || report.Schema[report.Schema[0].Fields[0].TypeIndex].Critical);
            Assert.ThrowsException<IncompatibleDataException>(() => Save1.Compatible.Unpack(bytes));
        }
    }

    [TestMethod]
    public void MalformedSourceDescriptionsDoNotConstructApplicationTypes()
    {
        var bytes = Save1.Compatible.Pack(Player());
        SaveB.Instances = 0;
        var badKind = (byte[])bytes.Clone();
        badKind[12] = 127;
        Assert.ThrowsException<InvalidDataException>(() => Save2.Compatible.Unpack(badKind));
        var alias = (byte[])bytes.Clone();
        int payload = 8 + BinaryPrimitives.ReadInt32LittleEndian(alias.AsSpan(4));
        BinaryPrimitives.WriteInt32LittleEndian(alias.AsSpan(payload), -3);
        Assert.ThrowsException<InvalidDataException>(() => Save2.Compatible.Unpack(alias));
        Assert.AreEqual(0, SaveB.Instances);
    }

    [TestMethod]
    public void RejectsWrongSignatureTruncationTrailingBytesAndDamagedIndices()
    {
        var bytes = Save1.Compatible.Pack(Player());
        Assert.ThrowsException<FormatException>(() => Save1.Compatible.CheckCompatibility(new byte[8]));
        Assert.ThrowsException<InvalidDataException>(() => Save1.Compatible.Unpack([..bytes, 1]));
        Assert.ThrowsException<InvalidDataException>(() => Save1.Compatible.Unpack(bytes, maxDocumentBytes: bytes.Length - 1));
        Assert.ThrowsException<InvalidDataException>(() => Save1.Compatible.Pack(Player(), bytes.Length - 1));
        for (int i = 0; i < bytes.Length; i++)
            Assert.ThrowsException<InvalidDataException>(() => Save1.Compatible.CheckCompatibility(bytes.AsSpan(0, i)));
        int body = 8 + BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(4));
        foreach (var offset in new[] { 4, 8, body, body + 4, bytes.Length - 4 })
        {
            var broken = bytes.ToArray();
            BinaryPrimitives.WriteInt32LittleEndian(broken.AsSpan(offset), int.MaxValue);
            Assert.ThrowsException<InvalidDataException>(() => Save1.Compatible.CheckCompatibility(broken));
            Assert.ThrowsException<InvalidDataException>(() => Save1.Compatible.Unpack(broken));
        }
    }
}
