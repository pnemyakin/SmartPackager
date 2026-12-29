using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using SmartPackager.Compatible;
using SmartPackager.Documents;
using static SmartPackager.Generated.SP_WireTestsPacks;

namespace SP.WireTests;

[TestClass]
public sealed class StructuralSafetyTests
{
    [TestMethod]
    public void ClearingAnEditedCollectionDoesNotDiscardItsSharedBody()
    {
        var items = new List<SaveA> { new() { Name = "old" } };
        using var doc = PackDocument.Open(Parent1.Compatible.Pack(new OldParent { Players = items }));
        using var edit = doc.BeginEdit();
        var slot = edit.Root["Players"];
        var body = slot.Resolve();
        slot.AddNew()["Name"].Set("added");
        slot.SetNull();
        Assert.IsTrue(slot.IsNull);
        Assert.AreEqual(0, slot.Count);
        Assert.AreEqual(0, slot.Elements.Count());
        Assert.AreEqual(2, body.Count);
        slot.AddNew()["Name"].Set("temporary");
        Assert.AreEqual(1, slot.Count);
        slot.SetReference(body);
        var loaded = Parent1.Compatible.Unpack(edit.Commit());
        CollectionAssert.AreEqual(new[] { "old", "added" }, loaded.Players!.Select(p => p.Name).ToArray());
    }

    [TestMethod]
    public void RemovingTheRootOrRestoringADetachedCycleUsesExactReachability()
    {
        var model = new SaveA { Name = "root" };
        model.Next = model;
        using var doc = PackDocument.Open(Save1.Compatible.Pack(model));
        using var clear = doc.BeginEdit();
        clear.Root.SetNull();
        var bytes = clear.CommitWithReferences(out var ids);
        Assert.AreEqual(0, ids.ReferenceCount);
        Assert.IsFalse(ids.TryRemap(1, out _));
        Assert.IsNull(Save1.Compatible.Unpack(bytes));

        using var replace = doc.BeginEdit();
        var old = replace.Root.Resolve();
        var next = replace.Root.SetNew();
        next["Name"].Set("new");
        next["Next"].SetReference(old);
        int nextId = next.ReferenceId;
        var copy = Save1.Compatible.Unpack(replace.CommitWithReferences(out var mapping));
        Assert.AreEqual(1, mapping.Remap(nextId));
        Assert.AreEqual(2, mapping.Remap(1));
        Assert.AreEqual("root", copy.Next!.Name);
        Assert.AreSame(copy.Next, copy.Next.Next);
    }

    [TestMethod]
    public void UnionSequenceCanChangeCasesShareAnInstanceAndClearIt()
    {
        var a = new Wand();
        a.Next = a;
        DocInventory model = new([], [a, new Blade(2), a], new(5), null, default);
        using var doc = PackDocument.Open(SaveInventory.Compatible.Pack(model));
        using var edit = doc.BeginEdit();
        var spells = edit.Root["Spells"];
        spells[0].SetCase("Blade")["Id"].Set(7);
        spells[1].SetNull();
        spells.Add(spells[2]);
        spells.AddNew("Blade")["Id"].Set(42);
        spells.InsertNew(1).SetCase(1)["Next"].SetReference(spells[0]);
        Assert.AreEqual(42, spells[5]["Id"].Read<int>());
        var result = SaveInventory.Compatible.Unpack(edit.Commit());
        Assert.AreEqual(new Blade(7), result.Spells[0]);
        Assert.AreSame(result.Spells[0], ((Wand)result.Spells[1]).Next);
        Assert.IsNull(result.Spells[2]);
        Assert.AreSame(result.Spells[3], result.Spells[4]);
        Assert.AreSame(result.Spells[3], ((Wand)result.Spells[3]).Next);
        Assert.AreEqual(new Blade(42), result.Spells[5]);
    }

    [TestMethod]
    public void OpaqueDefinitionsRequireExplicitBytesAndNeverInvokeTheCodec()
    {
        var bytes = SavedBody.Compatible.Pack(new BodyNode { Id = 42 });
        BodyNode.Created = 0;
        using var doc = PackDocument.Open(bytes);
        using var edit = doc.BeginEdit();
        var unknown = edit.Root.SetNew();
        using var output = new MemoryStream();
        Assert.ThrowsException<InvalidOperationException>(() => edit.Commit(output));
        Assert.AreEqual(0L, output.Length);
        unknown.SetRaw(doc.Root.ReadRaw());
        edit.Commit(output);
        Assert.AreEqual(0, BodyNode.Created);
        CollectionAssert.AreEqual(bytes, output.ToArray());
    }

    [TestMethod]
    public void NewGraphsRespectByteDepthAndDestinationLimitsBeforeWriting()
    {
        byte[] source = Save1.Compatible.Pack(new SaveA());
        using var limited = PackDocument.Open(source, new() { MaxDocumentBytes = source.Length });
        using var edit = limited.BeginEdit();
        edit.Root["Next"].SetNew();
        using var output = new MemoryStream();
        Assert.ThrowsException<InvalidDataException>(() => edit.Commit(output));
        Assert.AreEqual(0L, output.Length);
        edit.Root["Next"].SetNull();
        Assert.ThrowsException<ArgumentException>(() => edit.Commit(new byte[source.Length - 1]));
        Assert.ThrowsException<ArgumentException>(() => edit.Commit(source));
        CollectionAssert.AreEqual(source, edit.Commit());

        using var doc = PackDocument.Open(source);
        using var deep = doc.BeginEdit();
        var item = deep.Root;
        for (int i = 0; i < MeasureContext.MaxDepth; i++) item = item["Next"].SetNew();
        Assert.ThrowsException<InvalidDataException>(() => deep.CommitWithReferences(output));
        Assert.AreEqual(0L, output.Length);
        deep.Root["Next"].SetNull();
        CollectionAssert.AreEqual(source, deep.Commit());
    }

    [TestMethod]
    public void FailedStreamCommitCanBeRetriedWithoutReentrantWrites()
    {
        using var doc = PackDocument.Open(Parent1.Compatible.Pack(new()));
        using var edit = doc.BeginEdit();
        var target = edit.Root["Players"].AddNew();
        target["Name"].Set("alive");
        using var callback = new Callback(() =>
        {
            Assert.ThrowsException<InvalidOperationException>(() => target["Name"].Set("invalid"));
            Assert.ThrowsException<InvalidOperationException>(() => target["Level"].Read<int>());
            Assert.ThrowsException<InvalidOperationException>(() => edit.Root["Players"].AddNew());
            Assert.ThrowsException<InvalidOperationException>(() => edit.Create("player"));
            Assert.ThrowsException<InvalidOperationException>(() => edit.Commit());
            Assert.ThrowsException<InvalidOperationException>(edit.Dispose);
            throw new IOException("destination failed");
        });
        Assert.ThrowsException<IOException>(() => edit.Commit(callback));
        using var sequential = new Callback(() => { });
        var ids = edit.CommitWithReferences(sequential);
        Assert.AreEqual(3, ids.ReferenceCount);
        Assert.AreEqual("alive", Parent1.Compatible.Unpack(sequential.ToArray()).Players!.Single().Name);
    }

    [TestMethod]
    public void ImplicitNestedValuesDoNotAllocateOneOverlayEntryPerField()
    {
        const int levels = 15;
        var types = new DocType[levels + 1];
        for (int i = 0; i < levels; ++i)
            types[i] = new(i == 0 ? DocKind.Class : DocKind.Struct, $"Pair{i}", 1, 0,
                [new(1, "Left", i + 1), new(2, "Right", i + 1)]);
        types[levels] = new(DocKind.Atom, "int", 1, 4, []);
        var codec = new CompatibleCodec<object?>(types, (writer, _) => writer.Int(0),
            static (ref DocumentReader reader, int source) => null);
        using var doc = PackDocument.Open(codec.Pack(null));
        using var edit = doc.BeginEdit();
        var leaf = edit.Root.SetNew();
        for (int i = 0; i < levels; ++i) leaf = leaf["Right"];
        leaf.Set(42);
        byte[] destination = new byte[1 << 20];
        long start = GC.GetAllocatedBytesForCurrentThread();
        int length = edit.Commit(destination);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
        Assert.IsTrue(allocated < 256 * 1024, $"Allocated {allocated} bytes");
        using var updated = PackDocument.Open(destination.AsMemory(0, length));
        updated.Validate();
        var left = updated.Root;
        var right = updated.Root;
        for (int i = 0; i < levels; ++i)
        {
            left = left["Left"];
            right = right["Right"];
        }
        Assert.AreEqual(0, left.Read<int>());
        Assert.AreEqual(42, right.Read<int>());
    }

    private sealed class Callback(Action action) : MemoryStream
    {
        public override bool CanSeek => false;
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Write(ReadOnlySpan<byte> buffer)
        {
            action();
            base.Write(buffer);
        }
    }
}
