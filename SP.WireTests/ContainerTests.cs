using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager.Compatible;
using SmartPackager.Documents;
using static SmartPackager.Generated.SP_WireTestsPacks;

namespace SP.WireTests;

[TestClass]
public sealed class ContainerTests
{
    [TestMethod]
    public void ExportsInsideAnUnalignedRegionHavePayloadRelativeLocations()
    {
        var item = new SaveA { Name = "inside" };
        item.Next = item;
        var model = new OldParent { Inner = item, Players = [item] };
        var options = new CompatibleOptions { Deterministic = true };
        var exports = new Dictionary<string, SaveA>(StringComparer.OrdinalIgnoreCase) { ["voice"] = item };
        string path = Path.GetTempFileName();
        try
        {
            long offset, length;
            int id;
            byte[] expected = Parent1.Compatible.Pack(model, options);
            using (var stream = File.Create(path))
            {
                stream.Write(new byte[65539]);
                offset = stream.Position;
                var ids = Parent1.Compatible.WriteWithReferences(stream, model, exports, options);
                id = ids["VOICE"];
                length = stream.Position - offset;
                stream.Write("trailer"u8);
            }
            byte[] container = File.ReadAllBytes(path);
            Assert.AreEqual(expected.LongLength, length);
            CollectionAssert.AreEqual(expected, container.AsSpan((int)offset, (int)length).ToArray());
            using var whole = PackDocument.Open(expected);
            var limits = new DocumentLimits { MaxDocumentBytes = expected.Length };
            using var doc = PackDocument.Open(path, offset: offset, length: length, limits: limits);
            var location = doc.GetLocation(id);
            Assert.AreEqual(whole.GetLocation(id), location);
            Assert.AreEqual("inside", doc.GetObject(location)["Name"].Read<string>());
            Assert.AreEqual("inside", Parent1.Compatible.Load(path, offset, length, limits).Inner!.Name);
            var loaded = Parent1.Compatible.LoadWithReferences(path, offset, length, limits);
            Assert.IsTrue(loaded.TryResolve<SaveA>(id, out var sound));
            Assert.AreSame(loaded.Root.Inner, sound);
            Assert.AreSame(sound, sound!.Next);
            Assert.AreSame(sound, loaded.Root.Players![0]);

            using var edit = doc.BeginEdit();
            edit.Root["Inner"]["Name"].Set("edited");
            Assert.ThrowsException<InvalidOperationException>(() => edit.Commit(path));
            using var output = new MemoryStream();
            output.WriteByte(0x5a);
            edit.Commit(output);
            Assert.AreEqual("edited", Parent1.Compatible.Unpack(output.ToArray().AsSpan(1)).Inner!.Name);
            CollectionAssert.AreEqual(container, File.ReadAllBytes(path));
        }
        finally { File.Delete(path); }
    }

    [TestMethod]
    public void RegionBoundsLimitsAndTruncationAreChecked()
    {
        string path = Path.GetTempFileName();
        try
        {
            byte[] bytes = Save1.Compatible.Pack(new SaveA { Name = "Paul" });
            File.WriteAllBytes(path, bytes);
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => PackDocument.Open(path, -1, 0));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => PackDocument.Open(path, 0, -1));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => PackDocument.Open(path, 1, long.MaxValue));
            Assert.ThrowsException<ArgumentOutOfRangeException>(() => Save1.Compatible.Load(path, long.MaxValue, 8));
            Assert.ThrowsException<InvalidDataException>(() => PackDocument.Open(path, 0, 0));
            Assert.ThrowsException<InvalidDataException>(() => PackDocument.Open(path, 0, bytes.Length,
                new DocumentLimits { MaxDocumentBytes = bytes.Length - 1 }));
            using var cut = PackDocument.Open(path, 0, bytes.Length - 1);
            Assert.ThrowsException<InvalidDataException>(cut.Validate);
            Assert.ThrowsException<InvalidDataException>(() => Save1.Compatible.LoadWithReferences(path, 0, bytes.Length - 1));
        }
        finally { File.Delete(path); }
    }

    [TestMethod]
    public void ReferenceResolutionDistinguishesSkippedMissingInvalidAndWrongType()
    {
        var source = new OldParent { Abandoned = new(), Inner = new() };
        var packed = Parent1.Compatible.PackWithReferences(source);
        var loaded = Parent2.Compatible.UnpackWithReferences(packed.Bytes);
        int kept = packed.GetReferenceId(source.Inner);
        int skipped = packed.GetReferenceId(source.Abandoned);
        Assert.IsTrue(loaded.TryResolve<SaveB>(kept, out var item, out var error));
        Assert.AreEqual(ReferenceResolutionError.None, error);
        Assert.AreSame(loaded.Root.Inner, item);
        Assert.IsFalse(loaded.TryResolve<SaveB>(skipped, out item, out error));
        Assert.AreEqual(ReferenceResolutionError.Skipped, error);
        Assert.IsNull(item);
        Assert.IsFalse(loaded.TryResolve<SaveA>(kept, out _, out error));
        Assert.AreEqual(ReferenceResolutionError.TypeMismatch, error);
        Assert.IsFalse(loaded.TryResolve<object>(int.MaxValue, out _, out error));
        Assert.AreEqual(ReferenceResolutionError.Missing, error);
        Assert.IsFalse(loaded.TryResolve<object>(0, out _, out error));
        Assert.AreEqual(ReferenceResolutionError.InvalidId, error);
        Assert.IsFalse(loaded.TryResolve<object>(int.MinValue, out _));
        Assert.ThrowsException<KeyNotFoundException>(() => loaded.Resolve<SaveB>(skipped));
        Assert.ThrowsException<InvalidCastException>(() => loaded.Resolve<SaveA>(kept));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => loaded.Resolve<object>(0));
    }
}
