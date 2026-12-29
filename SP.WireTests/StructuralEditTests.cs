using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using SmartPackager.Compatible;
using SmartPackager.Documents;
using SP.WireTests;
using static SmartPackager.Generated.SP_WireTestsPacks;

[assembly: PackRoot(typeof(Asset), "Prefab", Compatible = true)]

namespace SP.WireTests;

public sealed class Asset
{
    public List<AudioSource>? Components;
    public AudioSource? Target;
    public AudioSource? PreviousTarget;
    public IItem? Weapon;
    public DocPoint? Point;
}

public sealed class AudioSource
{
    public string? Name;
    public float Volume;
    public bool Loop;
    public AudioSource? Next;
}

[TestClass]
public sealed class StructuralEditTests
{
    [TestMethod]
    public void ReorderRemoveCreateAndRetargetLikeAnAssetEditor()
    {
        var a = new AudioSource { Name = "a" };
        var b = new AudioSource { Name = "b" };
        var c = new AudioSource { Name = "c" };
        var d = new AudioSource { Name = "d" };
        var model = new Asset { Components = [a, b, c, d], PreviousTarget = d };
        var packed = Prefab.Compatible.PackWithReferences(model);
        using var doc = PackDocument.Open(packed.Bytes);
        using var edit = doc.BeginEdit();
        var components = edit.Root["Components"];
        var oldB = components[1];
        oldB["Name"].Set("longer before move");
        components.Move(2, 1);
        components.RemoveAt(3);
        edit.Root["Target"].SetReference(components[1]);
        edit.Root["PreviousTarget"].SetNull();
        var audio = edit.Create("AudioSource");
        audio["Volume"].Set(0.8f);
        audio["Loop"].Set(true);
        components.Add(audio);
        oldB["Volume"].Set(0.5f);
        Assert.AreEqual(0.5f, components[2]["Volume"].Read<float>());
        Assert.AreEqual(4, components.Count);
        Assert.IsNull(components[3]["Name"].Read<string>());
        Assert.AreEqual(audio.ReferenceId, components[3].ReferenceId);
        Assert.AreEqual("c", edit.Root["Target"]["Name"].Read<string>());
        int newObject = audio.ReferenceId;

        b.Name = "longer before move";
        b.Volume = 0.5f;
        model.Components = [a, c, b, new AudioSource { Volume = 0.8f, Loop = true }];
        model.Target = c;
        model.PreviousTarget = null;
        byte[] expected = Prefab.Compatible.Pack(model);
        Assert.AreEqual(expected.Length, edit.Length);
        byte[] actual = edit.CommitWithReferences(out var ids);
        CollectionAssert.AreEqual(expected, actual);
        Assert.IsFalse(ids.TryRemap(packed.GetReferenceId(d), out int removed));
        Assert.AreEqual(0, removed);
        Assert.ThrowsException<KeyNotFoundException>(() => ids.Remap(packed.GetReferenceId(d)));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => ids.Remap(0));
        Assert.AreEqual(packed.GetReferenceId(d), ids.Remap(newObject));
        var loaded = Prefab.Compatible.UnpackWithReferences(actual);
        Assert.AreSame(loaded.Root.Target, loaded.Root.Components![1]);
        Assert.AreSame(loaded.Root.Target, loaded.Resolve<AudioSource>(ids.Remap(packed.GetReferenceId(c))));
        Assert.AreSame(loaded.Root.Components[3], loaded.Resolve<AudioSource>(ids.Remap(newObject)));
        Assert.AreEqual(4, doc.Root["Components"].Count);
        Assert.AreEqual("b", doc.Root["Components"][1]["Name"].Read<string>());
        Assert.ThrowsException<ObjectDisposedException>(() => oldB["Volume"].Read<float>());
    }

    [TestMethod]
    public void RemovingADefinitionPromotesAnAliasEvenAcrossAnUnknownField()
    {
        var a = new SaveA { Name = "definition" };
        var b = new SaveA { Name = "alias", Next = a };
        a.Next = b;
        var model = new OldParent { Abandoned = a, Inner = b, Players = [a, b, a] };
        var packed = Parent1.Compatible.PackWithReferences(model);
        using var doc = PackDocument.Open(packed.Bytes);
        using var edit = doc.BeginEdit();
        var definition = edit.Root["Abandoned"].Resolve();
        edit.Root["Abandoned"].SetNull();
        edit.Root["Players"].RemoveAt(0);
        definition["Name"].Set("survives");
        Assert.AreEqual("survives", edit.Root["Inner"]["Next"]["Name"].Read<string>());
        Assert.AreEqual("survives", edit.GetObject(packed.GetReferenceId(a))["Name"].Read<string>());
        using var output = new MemoryStream();
        var ids = edit.CommitWithReferences(output);

        model.Abandoned = null;
        model.Players.RemoveAt(0);
        a.Name = "survives";
        CollectionAssert.AreEqual(Parent1.Compatible.Pack(model), output.ToArray());
        var loaded = Parent2.Compatible.UnpackWithReferences(output.ToArray());
        Assert.AreSame(loaded.Root.Inner, loaded.Root.Inner!.Next!.Next);
        Assert.AreSame(loaded.Root.Inner.Next, loaded.Root.Players![1]);
        Assert.AreSame(loaded.Root.Inner.Next, loaded.Resolve<SaveB>(ids.Remap(packed.GetReferenceId(a))));
        Assert.AreNotEqual(packed.GetReferenceId(a), ids.Remap(packed.GetReferenceId(a)));
    }

    [TestMethod]
    public void OnlyTheSkippedFieldKeepsTheOldDefinitionAlive()
    {
        var a = new SaveA { Name = "kept" };
        var model = new OldParent { Abandoned = a, Inner = a, Players = [a] };
        using var doc = PackDocument.Open(Parent1.Compatible.Pack(model));
        using var edit = doc.BeginEdit();
        int oldId = edit.Root["Inner"].ReferenceId;
        edit.Root["Inner"].SetNew()["Name"].Set("replacement");
        edit.Root["Players"].RemoveAt(0);
        edit.GetObject(oldId)["HP"].Set(41.5f);
        var bytes = edit.CommitWithReferences(out var ids);
        var old = Parent1.Compatible.Unpack(bytes);
        Assert.AreEqual("kept", old.Abandoned!.Name);
        Assert.AreEqual(41.5f, old.Abandoned.HP);
        Assert.AreEqual("replacement", old.Inner!.Name);
        var migrated = Parent2.Compatible.UnpackWithReferences(bytes);
        Assert.IsFalse(migrated.TryResolve<SaveB>(ids.Remap(oldId), out _, out var reason));
        Assert.AreEqual(ReferenceResolutionError.Skipped, reason);
    }

    [TestMethod]
    public void NewCyclesNullableAndUnionUseOnlySavedTypes()
    {
        using var doc = PackDocument.Open(Prefab.Compatible.Pack(new Asset()));
        using var edit = doc.BeginEdit();
        var components = edit.Root["Components"];
        var a = components.AddNew();
        var b = edit.Create(a.TypeIndex);
        a["Next"].SetReference(b);
        b["Next"].SetReference(a);
        components.Insert(0, b);
        edit.Root["Target"].SetReference(a);
        var weapon = edit.Root["Weapon"].SetCase("Wand");
        weapon["Next"].SetReference(weapon);
        var point = edit.Root["Point"].SetNew();
        point["Y"].Set(42f);
        Assert.AreEqual(0f, point["X"].Read<float>());
        Assert.AreEqual(a.ReferenceId, b["Next"].ReferenceId);
        Assert.AreEqual(weapon.ReferenceId, edit.Root["Weapon"]["Next"].Resolve().ReferenceId);
        var model = Prefab.Compatible.Unpack(edit.Commit());
        Assert.AreSame(model.Target, model.Components![1]);
        Assert.AreSame(model.Components[0], model.Target!.Next);
        Assert.AreSame(model.Target, model.Target.Next!.Next);
        Assert.AreSame(model.Weapon, ((Wand)model.Weapon!).Next);
        Assert.AreEqual(new DocPoint(0, 42), model.Point);

        using var second = PackDocument.Open(Prefab.Compatible.Pack(model));
        using var next = second.BeginEdit();
        next.Root["Weapon"].SetCase(400)["Id"].Set(150);
        next.Root["Point"].SetNull();
        model.Weapon = new Blade(150);
        model.Point = null;
        CollectionAssert.AreEqual(Prefab.Compatible.Pack(model), next.Commit());
    }

    [TestMethod]
    public void ExportsAreCheckedBeforeWritingAndFailedCommitsCanBeRetried()
    {
        var model = new Asset { Components = [new(), new(), new()] };
        var packed = Prefab.Compatible.PackWithReferences(model);
        var exports = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["gone"] = packed.GetReferenceId(model.Components[0]),
            ["kept"] = packed.GetReferenceId(model.Components[2])
        };
        using var doc = PackDocument.Open(packed.Bytes);
        using var edit = doc.BeginEdit();
        var list = edit.Root["Components"];
        list.RemoveAt(0);
        int created = list.AddNew().ReferenceId;
        using var output = new MemoryStream();
        output.WriteByte(42);
        Assert.ThrowsException<KeyNotFoundException>(() => edit.CommitWithReferences(output, exports));
        Assert.AreEqual(1L, output.Length);
        exports["gone"] = created;
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => edit.CommitWithReferences(output, exports));
        Assert.AreEqual(1L, output.Length);
        exports.Remove("gone");
        var updated = edit.CommitWithReferences(output, exports);
        Assert.AreNotEqual(exports["kept"], updated["KEPT"]);
        var loaded = Prefab.Compatible.UnpackWithReferences(output.ToArray().AsSpan(1));
        Assert.AreSame(loaded.Root.Components![1], loaded.Resolve<AudioSource>(updated["kept"]));
    }

    [TestMethod]
    public void PathCommitIsAtomicForMissingExportsAndIdentityEdits()
    {
        string path = Path.GetTempFileName();
        try
        {
            var model = new Asset { Target = new() };
            var exports = Prefab.Compatible.SaveWithReferences(path, model,
                new Dictionary<ulong, AudioSource> { [928174] = model.Target });
            byte[] before = File.ReadAllBytes(path);
            using var doc = PackDocument.Open(path);
            using var edit = doc.BeginEdit();
            edit.Root["Target"].SetNull();
            Assert.ThrowsException<KeyNotFoundException>(() => edit.CommitWithReferences(path, exports));
            CollectionAssert.AreEqual(before, File.ReadAllBytes(path));
            using var scalar = doc.BeginEdit();
            scalar.Root["Target"]["Name"].Set("edited");
            var ids = scalar.CommitWithReferences(path, exports);
            Assert.AreEqual(exports[928174], ids[928174]);
            Assert.AreEqual("edited", Prefab.Compatible.LoadWithReferences(path).Resolve<AudioSource>(ids[928174]).Name);
        }
        finally { File.Delete(path); }
    }

    [TestMethod]
    public void InvalidStructuralOperationsDoNotMutateTheDocument()
    {
        var bytes = Prefab.Compatible.Pack(new Asset { Components = [new()], Weapon = new Wand() });
        using var doc = PackDocument.Open(bytes);
        using var edit = doc.BeginEdit();
        using var other = doc.BeginEdit();
        var list = edit.Root["Components"];
        Assert.ThrowsException<InvalidOperationException>(() => doc.Root["Components"].RemoveAt(0));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => list.Move(-1, 0));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => list.RemoveAt(1));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => list.InsertNew(2));
        Assert.ThrowsException<InvalidOperationException>(() => list[0].Resolve().SetNull());
        Assert.ThrowsException<InvalidCastException>(() => list[0].SetReference(edit.Root));
        Assert.ThrowsException<InvalidCastException>(() => edit.Root["Weapon"].SetReference(list[0]));
        Assert.ThrowsException<ArgumentException>(() => list.Add(other.Root["Components"][0]));
        Assert.ThrowsException<ArgumentException>(() => list.Add(doc.Root["Components"][0]));
        Assert.ThrowsException<InvalidOperationException>(() => list.Add(edit.Root["Target"]));
        Assert.ThrowsException<KeyNotFoundException>(() => edit.Create("Unregistered"));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => edit.Create(-1));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => edit.Root["Weapon"].SetCase(42));
        Assert.ThrowsException<KeyNotFoundException>(() => edit.Root["Weapon"].SetCase("AudioSource"));
        Assert.ThrowsException<InvalidOperationException>(() => list[0]["Loop"].SetNull());
        CollectionAssert.AreEqual(bytes, edit.Commit());
    }
}
