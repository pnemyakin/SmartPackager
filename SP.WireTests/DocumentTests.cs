using System.Buffers;
using System.Buffers.Binary;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using SP.WireTests;
using SmartPackager.Compatible;
using SmartPackager.Documents;
using static SmartPackager.Generated.SP_WireTestsPacks;

[assembly: PackRoot(typeof(Dictionary<DocPoint, int>), "PointMap", Compatible = true)]
[assembly: PackRoot(typeof(ScalarDocument), "ScalarsDocument", Compatible = true)]

namespace SP.WireTests;

public sealed class ScalarDocument
{
    public bool Flag;
    public char Letter;
    public byte Byte;
    public sbyte Signed;
    public short Short;
    public ushort UShort;
    public uint UInt;
    public long Long;
    public ulong ULong;
    public Int128 Int;
    public UInt128 Big;
    public Half Half;
    public double Real;
    public decimal Amount;
    public Guid Id;
    public TimeSpan Duration;
    public DateTime Time;
    public DateTimeOffset Stamp;
    public TimeOnly Clock;
    public Uri? Url;
    public Version? Version;
}

[TestClass]
public sealed class DocumentTests
{
    [TestMethod]
    public void RandomizedGraphEditsMatchFreshEncoding()
    {
        var random = new Random(401);
        for (int run = 0; run < 32; run++)
        {
            var players = Enumerable.Range(0, 12).Select(i => new SaveA { Name = $"Player {i}" }).ToList();
            foreach (var item in players) item.Next = players[random.Next(players.Count)];
            var model = new OldParent { Abandoned = players[4], Inner = players[0], Players = players };
            using var doc = PackDocument.Open(Parent1.Compatible.Pack(model));
            using var edit = doc.BeginEdit();
            for (int step = 0; step < 24; step++)
            {
                int i = random.Next(players.Count);
                var target = players[i].Next!;
                var node = edit.Root["Players"][i]["Next"];
                target.Name = step % 5 == 0 ? null : new string('Я', random.Next(100));
                node["Name"].Set(target.Name);
                target.Level = random.Next();
                node["Level"].Set(target.Level);
            }
            CollectionAssert.AreEqual(Parent1.Compatible.Pack(model), edit.Commit());
        }
    }

    [TestMethod]
    public void OutputsPreserveBytesAndFixedWidthDiffSkipsEqualRuns()
    {
        var model = new OldParent { OldIds = new int[200000] };
        byte[] source = Parent1.Compatible.Pack(model);
        using var doc = PackDocument.Open(source);
        using var stream = new Sequential();
        doc.Write(stream);
        CollectionAssert.AreEqual(source, stream.ToArray());
        var buffer = new ArrayBufferWriter<byte>();
        doc.Write(buffer);
        CollectionAssert.AreEqual(source, buffer.WrittenSpan.ToArray());
        byte[] target = new byte[source.Length];
        Assert.AreEqual(source.Length, doc.Write(target));
        CollectionAssert.AreEqual(source, target);
        using var edit = doc.BeginEdit();
        edit.Root["OldIds"][1].Set(256);
        edit.Root["OldIds"][199999].Set(int.MinValue);
        using var other = PackDocument.Open(edit.Commit());
        CollectionAssert.AreEqual(new[] { "$.OldIds[1]", "$.OldIds[199999]" },
            doc.Compare(other).Select(d => d.Path).ToArray());
    }

    [TestMethod]
    public void ExternalLocationsOnlyApplyToOneRevision()
    {
        var model = new SaveA { Next = new() { HP = 21f, Name = "Alex" } };
        byte[] bytes = Save1.Compatible.Pack(model);
        using var first = PackDocument.Open(bytes);
        var location = first.GetLocation(first.Root["Next"].ReferenceId);
        using var second = PackDocument.Open(bytes);
        Assert.AreEqual(21f, second.GetObject(location)["HP"].Read<float>());
        Assert.ThrowsException<InvalidDataException>(() => second.GetObject(location with { Offset = int.MaxValue }));
        Assert.ThrowsException<InvalidDataException>(() => second.GetObject(location with { ReferenceId = 1 }));
        using var edit = second.BeginEdit();
        edit.Root["Name"].Set("extension");
        var result = new byte[edit.Length];
        Assert.AreEqual(result.Length, edit.Commit(result));
        using var changed = PackDocument.Open(result);
        Assert.ThrowsException<InvalidDataException>(() => changed.GetObject(location));
        Assert.AreEqual(21f, changed.GetObject(location.ReferenceId)["HP"].Read<float>());
    }

    [TestMethod]
    public void RangeValidationAndUnsupportedKeyOrder()
    {
        using var doc = PackDocument.Open(Ranges.Compatible.Pack(new() { Value = 7, Wide = -100 }));
        Assert.AreEqual(7, doc.Root["Value"].Read<int>());
        using var edit = doc.BeginEdit();
        Assert.ThrowsException<InvalidDataException>(() => edit.Root["Value"].Set(91));
        edit.Root["Wide"].Set(200L);
        Assert.AreEqual(200L, Ranges.Compatible.Unpack(edit.Commit()).Wide);
        var map = new Dictionary<DocPoint, int> { [new(1f, 2f)] = 1 };
        Assert.AreEqual(1, PointMap.Compatible.Unpack(PointMap.Compatible.Pack(map)).Count);
        Assert.ThrowsException<NotSupportedException>(() =>
            PointMap.Compatible.Pack(map, new CompatibleOptions { Deterministic = true }));
    }

    [TestMethod]
    public void NonSeekableOutputAndSeveralNestedResizes()
    {
        var a = new SaveA { Name = "first" };
        var b = new SaveA { Name = "second" };
        var parent = new OldParent { Players = [a, b, a] };
        using var doc = PackDocument.Open(Parent1.Compatible.Pack(parent));
        using var edit = doc.BeginEdit();
        edit.Root["Players"][2]["Name"].Set("123456789");
        edit.Root["Players"][1]["Name"].Set("ab");
        edit.Root["Players"][0]["HP"].Set(8f);
        using var stream = new Sequential();
        edit.Commit(stream);
        a.Name = "123456789";
        a.HP = 8f;
        b.Name = "ab";
        CollectionAssert.AreEqual(Parent1.Compatible.Pack(parent), stream.ToArray());
        Assert.ThrowsException<ArgumentException>(() => Parent1.Compatible.Write(parent, stream));
    }

    private sealed class Sequential : MemoryStream
    {
        public override bool CanSeek => false;
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }
    }

    [TestMethod]
    public void BuiltInAtomsUseExactWireIdentities()
    {
        var codec = ScalarsDocument.Compatible;
        using var doc = PackDocument.Open(codec.Pack(new()));
        using var edit = doc.BeginEdit();
        Assert.IsTrue(doc.Root["Url"].IsNull);
        var expected = new ScalarDocument
        {
            Flag = true, Letter = 'Я', Byte = 255, Signed = -100, Short = -32768,
            UShort = 65535, UInt = uint.MaxValue, Long = long.MinValue, ULong = ulong.MaxValue,
            Int = Int128.MinValue, Big = UInt128.MaxValue, Half = (Half)5, Real = Math.PI,
            Amount = 123.45m, Id = Guid.NewGuid(), Duration = TimeSpan.FromDays(-5),
            Time = new DateTime(2026, 12, 31), Stamp = DateTimeOffset.UtcNow, Clock = TimeOnly.MaxValue,
            Url = new Uri("file.bin", UriKind.Relative), Version = new Version(4, 0)
        };
        void Check<T>(string field, T value)
        {
            edit.Root[field].Set(value);
            Assert.AreEqual(value, edit.Root[field].Read<T>());
        }
        Check("Flag", expected.Flag);
        Check("Letter", expected.Letter);
        Check("Byte", expected.Byte);
        Check("Signed", expected.Signed);
        Check("Short", expected.Short);
        Check("UShort", expected.UShort);
        Check("UInt", expected.UInt);
        Check("Long", expected.Long);
        Check("ULong", expected.ULong);
        Check("Int", expected.Int);
        Check("Big", expected.Big);
        Check("Half", expected.Half);
        Check("Real", expected.Real);
        Check("Amount", expected.Amount);
        Check("Id", expected.Id);
        Check("Duration", expected.Duration);
        Check("Time", expected.Time);
        Check("Stamp", expected.Stamp);
        Check("Clock", expected.Clock);
        Check("Url", expected.Url);
        Check("Version", expected.Version);
        CollectionAssert.AreEqual(codec.Pack(expected), edit.Commit());
    }

    [TestMethod]
    public void CompareCyclesCollectionsAndRawValues()
    {
        var graph = new DocGraphs { Links = [], Grid = new int[1, 2][], Memory = new byte[] { 9, 8, 7 } };
        graph.Links.Add("cycle", graph);
        graph.Grid[0, 0] = [3];
        graph.Grid[0, 1] = graph.Grid[0, 0];
        using var doc = PackDocument.Open(SaveGraphs.Compatible.Pack(graph));
        CollectionAssert.AreEqual(new[] { 1, 2 }, doc.Root["Grid"].Dimensions);
        Assert.AreEqual(3, doc.Root["Grid"][1][0].Read<int>());
        Assert.AreEqual(3, doc.Root["Memory"].Count);
        Assert.AreEqual((byte)7, doc.Root["Memory"][2].Read<byte>());
        Assert.IsFalse(doc.Compare(doc).Any());
        using var edit = doc.BeginEdit();
        edit.Root["Grid"][1][0].Set(-5);
        using var changed = PackDocument.Open(edit.Commit());
        var difference = doc.Compare(changed).Single();
        Assert.AreEqual("$.Grid[0][0]", difference.Path);
        Assert.AreEqual(DifferenceKind.Value, difference.Kind);
        Assert.AreEqual(-5, difference.After!.Value.Read<int>());
        Assert.AreEqual(-5, changed.Root["Grid"][1][0].Read<int>());
    }

    [TestMethod]
    public void UnknownDefinitionCycleAndExternalIdSurviveVariableLengthEdits()
    {
        var player = new SaveA { Name = "Alex", HP = 12f };
        player.Next = player;
        var model = new OldParent { Abandoned = player, Inner = player, Players = [player, player], OldIds = [4, -1] };
        var packed = Parent1.Compatible.PackWithReferences(model);
        var exports = new Dictionary<ulong, int> { [8172] = packed.GetReferenceId(player) };
        Assert.ThrowsException<KeyNotFoundException>(() => packed.GetReferenceId(new SaveA()));
        using var doc = PackDocument.Open(packed.Bytes);
        Assert.AreEqual("document.v1", doc.Schema.Types[0].Name);
        var node = doc.Root["Inner"].Resolve();
        Assert.AreEqual(doc.GetObject(exports[8172]), node);
        Assert.AreEqual(node, node["Next"].Resolve());
        Assert.AreEqual(node, doc.Root["Players"].Elements.Last().Resolve());
        Assert.AreEqual(-1, doc.Root["OldIds"].Elements.Last().Read<int>());
        Assert.ThrowsException<InvalidOperationException>(() => node["HP"].Set(10f));
        using var edit = doc.BeginEdit();
        edit.Root["Inner"]["HP"].Set(150f);
        edit.GetObject(exports[8172])["Name"].Set("Павел и команда");
        Assert.AreEqual("Павел и команда", edit.Root["Abandoned"]["Name"].Read<string>());
        Assert.AreEqual("Alex", node["Name"].Read<string>());
        var bytes = edit.Commit();
        Assert.ThrowsException<ObjectDisposedException>(() => edit.Root["Inner"].Resolve());
        var loaded = Parent2.Compatible.UnpackWithReferences(bytes);
        var restored = loaded.Resolve<SaveB>(exports[8172]);
        Assert.AreSame(loaded.Root.Inner, restored);
        Assert.AreSame(restored, restored.Next);
        Assert.AreSame(restored, loaded.Root.Players![0]);
        Assert.AreEqual(150f, restored.Health);
        Assert.AreEqual("Павел и команда", restored.Name);
        Assert.ThrowsException<InvalidCastException>(() => loaded.Resolve<OldParent>(exports[8172]));
        var original = Parent1.Compatible.Unpack(bytes);
        Assert.AreSame(original.Abandoned, original.Inner);
        CollectionAssert.AreEqual(model.OldIds, original.OldIds);
        player.HP = 150;
        player.Name = restored.Name;
        CollectionAssert.AreEqual(Parent1.Compatible.Pack(model), bytes);
    }

    [TestMethod]
    public void OpaqueBodyIsNeverExecutedByTheView()
    {
        var first = SavedBody.Compatible.Pack(new BodyNode { Id = 1 });
        var next = new BodyNode { Id = 2 };
        next.Edges.Add(next);
        var second = SavedBody.Compatible.Pack(next);
        BodyNode.Created = 0;
        using var doc = PackDocument.Open(first);
        using var other = PackDocument.Open(second);
        using var change = doc.BeginEdit();
        var raw = other.Root.ReadRaw();
        var layout = new AtomLayout(other.Root.Type.Name, new AtomPart("Header", 0, 4));
        CollectionAssert.AreEqual(raw[..4], layout.Read(other.Root, "Header"));
        Assert.AreEqual(raw.Length, other.Root.PayloadLength);
        Assert.AreEqual(DifferenceKind.Value, doc.Compare(other).Single().Kind);
        change.Root.SetRaw(raw);
        CollectionAssert.AreEqual(raw, change.Root.ReadRaw());
        CollectionAssert.AreEqual(second, change.Commit());
        Assert.AreEqual(0, BodyNode.Created);
    }

    [TestMethod]
    public void NullableUnionAndArray()
    {
        var spell = new Wand();
        spell.Next = spell;
        DocInventory value = new([], [spell, new Blade(3), null!], new(42), new(1,2), new(2022,2,2));
        using var doc = PackDocument.Open(SaveInventory.Compatible.Pack(value));
        var spells = doc.Root["Spells"].Elements.ToArray();
        Assert.AreEqual(spells[0].Resolve(), spells[0]["Next"].Resolve());
        Assert.IsTrue(spells[2].IsNull);
        Assert.AreEqual(value.Date, doc.Root["Date"].Read<DateOnly>());
        using var edit = doc.BeginEdit();
        edit.Root["Point"]["X"].Set(3f);
        Assert.AreEqual(3f, SaveInventory.Compatible.Unpack(edit.Commit()).Point!.Value.X);
    }

    [TestMethod]
    public void DeterministicSortingPrecedesGraphNumbering()
    {
        DocGraphs Create(bool reverse)
        {
            var graph = new DocGraphs { Links = new(StringComparer.Ordinal), Set = [] };
            foreach (var key in reverse ? new[] { "я", "Z" } : new[] { "Z", "я" })
            {
                graph.Links.Add(key, key == "я" ? graph : new DocGraphs());
                graph.Set.Add(key[0]);
            }
            return graph;
        }
        var a = Create(false);
        var b = Create(true);
        var codec = SaveGraphs.Compatible;
        Assert.IsFalse(codec.Pack(a).SequenceEqual(codec.Pack(b)));
        var options = new CompatibleOptions { Deterministic = true };
        var bytes = codec.Pack(a, options);
        CollectionAssert.AreEqual(bytes, codec.Pack(b, options));
        using var doc = PackDocument.Open(bytes);
        var entries = doc.Root["Links"].Entries.ToArray();
        Assert.AreEqual("Z", entries[0].Key.Read<string>());
        Assert.AreEqual(doc.Root, entries[1].Value.Resolve());
        Assert.AreEqual(90, doc.Root["Set"].Elements.First().Read<int>());
    }

    [TestMethod]
    public void FileExportsUseIdentityAndFailedExportKeepsOriginal()
    {
        string path = Path.GetTempFileName();
        try
        {
            var a = new SaveA { Name = "Alex" };
            var b = new SaveA { Name = "Alex" };
            var model = new OldParent { Abandoned = a, Inner = b, Players = [a, b] };
            var codec = Parent1.Compatible;
            var exports = new Dictionary<ulong, SaveA> { [8172] = a, [9137] = b };
            var ids = codec.SaveWithReferences(path, model, exports);
            Assert.AreNotEqual(ids[8172], ids[9137]);
            exports[8172] = new SaveA();
            a.Name = "unsaved";
            Assert.ThrowsException<KeyNotFoundException>(() => codec.SaveWithReferences(path, model, exports));
            var loaded = codec.LoadWithReferences(path);
            Assert.AreEqual("Alex", loaded.Root.Abandoned!.Name);
            Assert.AreSame(loaded.Root.Players![0], loaded.Resolve<SaveA>(ids[8172]));
            Assert.AreSame(loaded.Root.Inner, loaded.Resolve<SaveA>(ids[9137]));
        }
        finally { File.Delete(path); }
    }

    [TestMethod]
    public void FileSaveMappedReadAndSamePathCommit()
    {
        string path = Path.GetTempFileName();
        try
        {
            var codec = Save1.Compatible;
            var model = new SaveA { Name = new string('x', 100000), Next = new() { Name = "short" } };
            using var stream = new MemoryStream();
            stream.WriteByte(9);
            codec.Write(model, stream);
            CollectionAssert.AreEqual(codec.Pack(model), stream.ToArray()[1..]);
            codec.Save(path, model);
            using var doc = PackDocument.Open(path);
            Assert.AreEqual(0, doc.Root["Level"].Read<int>());
            using var edit = doc.BeginEdit();
            edit.Root["Name"].Set<string?>(null);
            edit.Root["Next"]["Name"].Set("Имя подлиннее");
            edit.Commit(path);
            Assert.AreEqual(model.Name, doc.Root["Name"].Read<string>());
            var saved = codec.Load(path);
            Assert.IsNull(saved.Name);
            Assert.AreEqual("Имя подлиннее", saved.Next!.Name);
            Assert.ThrowsException<InvalidDataException>(() =>
                codec.Save(path, model, new() { Limits = new() { MaxDocumentBytes = 100 } }));
            Assert.AreEqual(saved.Next.Name, codec.Load(path).Next!.Name);
        }
        finally { File.Delete(path); }
    }

    [TestMethod]
    public void MultipleOutputsLimitsAndRollback()
    {
        var bytes = SaveText.Compatible.Pack("a");
        using var doc = PackDocument.Open(bytes, new() { MaxDocumentBytes = bytes.Length });
        using var change = doc.BeginEdit();
        change.Root.Set("oversize");
        Assert.ThrowsException<InvalidDataException>(() => change.Commit());
        change.Root.Set("b");
        var target = new ArrayBufferWriter<byte>();
        change.Commit(target);
        CollectionAssert.AreEqual(SaveText.Compatible.Pack("b"), target.WrittenSpan.ToArray());
        using var copy = doc.BeginEdit();
        var dest = new byte[bytes.Length];
        Assert.ThrowsException<ArgumentException>(() => copy.Commit(bytes));
        Assert.AreEqual(bytes.Length, copy.Commit(dest));
        CollectionAssert.AreEqual(bytes, dest);
        using var discarded = doc.BeginEdit();
        discarded.Root.Set("c");
        discarded.Dispose();
        Assert.AreEqual("a", doc.Root.Read<string>());
        Assert.ThrowsException<InvalidCastException>(() => doc.Root.Read<int>());
        Assert.ThrowsException<InvalidDataException>(() => PackDocument.Open(bytes, new() { MaxSchemaBytes = 1 }));
        Assert.ThrowsException<InvalidDataException>(() => SaveText.Compatible.Unpack(bytes, new DocumentLimits { MaxTypes = 0 }));
        Assert.ThrowsException<InvalidDataException>(() => Save1.Compatible.Pack(new(), new CompatibleOptions { Limits = new() { MaxFields = 1 } }));
    }

    [TestMethod]
    public void ValidationIsDeferredAndCommitRejectsMalformedStructure()
    {
        byte[] bytes = Save1.Compatible.Pack(new() { HP = 11 });
        using var truncated = PackDocument.Open(bytes.AsMemory(0, bytes.Length - 1));
        Assert.ThrowsException<InvalidDataException>(() => truncated.Validate());
        Assert.ThrowsException<InvalidDataException>(() => truncated.BeginEdit());
        int body = 8 + BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(4));
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(body), -2);
        using var doc = PackDocument.Open(bytes);
        Assert.AreEqual(11f, doc.Root["HP"].Read<float>());
        Assert.ThrowsException<InvalidDataException>(() => doc.Validate());
        doc.Dispose();
        Assert.ThrowsException<ObjectDisposedException>(() => doc.Root["HP"].Read<float>());
    }
}
