using System.Buffers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager.Compatible;
using SmartPackager.Documents;
using static SmartPackager.Generated.SP_WireTestsPacks;

namespace SP.WireTests;

[TestClass]
public sealed class CollectionEditTests
{
    [TestMethod]
    public void EditsAcrossRunsMatchTypedSerialization()
    {
        var random = new Random(420);
        for (int run = 0; run < 40; ++run)
        {
            var values = Enumerable.Range(1, random.Next(40)).ToList();
            var model = new OldParent { OldIds = values.ToArray() };
            using var doc = PackDocument.Open(Parent1.Compatible.Pack(model));
            using var edit = doc.BeginEdit();
            var array = edit.Root["OldIds"];
            for (int step = 0; step < 100; step++)
            {
                int index = random.Next(values.Count);
                int number = random.Next();
                switch (values.Count == 0 ? 0 : random.Next(6))
                {
                    case 0:
                        index = random.Next(values.Count + 1);
                        values.Insert(index, number);
                        array.Insert(index, number);
                        break;
                    case 1:
                        int to = random.Next(values.Count);
                        int current = values[index];
                        values.RemoveAt(index);
                        values.Insert(to, current);
                        array.Move(index, to);
                        break;
                    case 2:
                        values.RemoveAt(index);
                        array.RemoveAt(index);
                        break;
                    case 3:
                        values[index] = number;
                        array[index].Set(number);
                        break;
                    case 4:
                        values.Add(number);
                        array.Add(number);
                        break;
                    default:
                        values.Insert(index, number);
                        array.InsertNew(index).Set(number);
                        break;
                }
                Assert.AreEqual(values.Count, array.Count);
                if (values.Count > 0)
                {
                    int check = random.Next(values.Count);
                    Assert.AreEqual(values[check], array[check].Read<int>());
                }
            }
            CollectionAssert.AreEqual(values.ToArray(), array.Elements.Select(n => n.Read<int>()).ToArray());
            CollectionAssert.AreEqual(new[] { values.Count }, array.Dimensions);
            model.OldIds = values.ToArray();
            CollectionAssert.AreEqual(Parent1.Compatible.Pack(model), edit.Commit());
        }
    }

    [TestMethod]
    public void LargeFixedArraysKeepUntouchedRunsAndScalarPatches()
    {
        var input = Enumerable.Range(0, 1_000_000).ToArray();
        byte[] source = Parent1.Compatible.Pack(new OldParent { OldIds = input });
        using var doc = PackDocument.Open(source);
        using var edit = doc.BeginEdit();
        var ids = edit.Root["OldIds"];
        var output = new byte[source.Length];
        long start = GC.GetAllocatedBytesForCurrentThread();
        ids[287].Set(-1);
        ids[100000].Set(0);
        ids.Move(287, 800000);
        ids.RemoveAt(0);
        ids.Add(12);
        Assert.AreEqual(output.Length, edit.Commit(output));
        long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
        Assert.IsTrue(allocated < 256 * 1024, $"Allocated {allocated} bytes");
        var expected = input.ToList();
        expected[100000] = 0;
        expected.RemoveAt(287);
        expected.Insert(800000, -1);
        expected.RemoveAt(0);
        expected.Add(12);
        CollectionAssert.AreEqual(expected.ToArray(), Parent1.Compatible.Unpack(output).OldIds!);
    }

    [TestMethod]
    public void RebuildMapsSetsSequencesAndNestedCollectionsInWireOrder()
    {
        var model = new DocGraphs
        {
            Links = new(StringComparer.OrdinalIgnoreCase),
            Map = new() { [1] = "one" },
            Sorted = new(StringComparer.OrdinalIgnoreCase) { "a" },
            Set = [2, 4], Queue = new([1, 2, 3]), Stack = new(),
            Read = new int[] { 1, 2, 3 }, Memory = new byte[] { 16, 17 },
            Grid = new int[1, 2][] { { [1], [2, 3] } }
        };
        model.Links.Add("cycle", model);
        model.Stack.Push(model);
        using var doc = PackDocument.Open(SaveGraphs.Compatible.Pack(model));
        using var edit = doc.BeginEdit();
        var root = edit.Root;
        var links = root["Links"];
        Assert.ThrowsException<ArgumentException>(() => links.AddEntry("CYCLE"));
        Assert.ThrowsException<InvalidOperationException>(() => links.Move(0, 0));
        Assert.ThrowsException<ArgumentException>(() => root["Sorted"].Add("A"));
        Assert.ThrowsException<ArgumentException>(() => root["Set"].Add(2));
        Assert.ThrowsException<InvalidOperationException>(() => root["Set"].Insert(0, 3));
        links.AddEntry("alias").SetReference(root);
        links.RemoveAt(0);
        root["Map"].AddEntry(2).Set("two");
        root["Sorted"].Add("b");
        root["Set"].RemoveAt(0);
        root["Set"].Add(6);
        root["Queue"].Move(1, 0);
        root["Queue"].Add(4);
        root["Stack"].InsertNew(0)["Links"].AddEntry("owner").SetReference(root);
        root["Read"].Move(2, 0);
        root["Memory"].Insert(1, (byte)99);
        Assert.ThrowsException<NotSupportedException>(() => root["Grid"].RemoveAt(0));
        root["Grid"][1].Add(4);
        Assert.AreEqual("alias", links.Entries.Single().Key.Read<string>());
        var buffer = new ArrayBufferWriter<byte>();
        edit.Commit(buffer);
        var loaded = SaveGraphs.Compatible.Unpack(buffer.WrittenSpan);
        Assert.AreSame(loaded, loaded.Links!["ALIAS"]);
        Assert.AreEqual(1, loaded.Links.Count);
        Assert.AreEqual("two", loaded.Map![2]);
        Assert.IsTrue(loaded.Sorted!.Contains("B"));
        Assert.IsTrue(loaded.Set!.SetEquals([4, 6]));
        CollectionAssert.AreEqual(new[] { 2, 1, 3, 4 }, loaded.Queue!.ToArray());
        Assert.AreSame(loaded, loaded.Stack!.Pop().Links!["owner"]);
        Assert.AreSame(loaded, loaded.Stack.Pop());
        CollectionAssert.AreEqual(new[] { 3, 1, 2 }, loaded.Read.ToArray());
        CollectionAssert.AreEqual(new byte[] { 16, 99, 17 }, loaded.Memory.ToArray());
        CollectionAssert.AreEqual(new[] { 2, 3, 4 }, loaded.Grid![0, 1]);
    }

    [TestMethod]
    public void RandomizedTopologyAndRemapsAgreeWithTheGeneratedWriter()
    {
        var random = new Random(421);
        for (int run = 0; run < 48; run++)
        {
            var nodes = Enumerable.Range(0, 12).Select(i => new SaveA { Name = $"P{i}" }).ToList();
            foreach (var item in nodes) item.Next = nodes[random.Next(nodes.Count)];
            var players = nodes.ToList();
            var model = new OldParent { Abandoned = nodes[2], Inner = nodes[1], Players = players };
            var packed = Parent1.Compatible.PackWithReferences(model);
            using var doc = PackDocument.Open(packed.Bytes);
            using var edit = doc.BeginEdit();
            var list = edit.Root["Players"];
            var handles = nodes.ToDictionary(n => n, n => edit.GetObject(packed.GetReferenceId(n)));
            for (int step = 0; step < 64; ++step)
            {
                int index = random.Next(players.Count);
                var target = nodes[random.Next(nodes.Count)];
                switch (players.Count == 0 ? 0 : random.Next(9))
                {
                    case 0:
                        index = random.Next(players.Count + 1);
                        players.Insert(index, target);
                        list.Insert(index, handles[target]);
                        break;
                    case 1:
                        players.RemoveAt(index);
                        list.RemoveAt(index);
                        break;
                    case 2:
                        int to = random.Next(players.Count);
                        var moved = players[index];
                        players.RemoveAt(index);
                        players.Insert(to, moved);
                        list.Move(index, to);
                        break;
                    case 3:
                        players[index] = target;
                        list[index].SetReference(handles[target]);
                        break;
                    case 4:
                        players[index].Next = target;
                        list[index]["Next"].SetReference(handles[target]);
                        break;
                    case 5:
                        players[index].Next = null;
                        list[index]["Next"].SetNull();
                        break;
                    case 6:
                        var added = new SaveA { Level = step };
                        var handle = list.AddNew();
                        handle["Level"].Set(step);
                        nodes.Add(added);
                        players.Add(added);
                        handles.Add(added, handle);
                        break;
                    case 7:
                        target.Name = step % 2 == 0 ? null : new string('Я', step);
                        handles[target]["Name"].Set(target.Name);
                        break;
                    default:
                        model.Abandoned = target;
                        edit.Root["Abandoned"].SetReference(handles[target]);
                        break;
                }
            }

            var originals = handles.ToDictionary(p => p.Key, p => p.Value.ReferenceId);
            var expected = Parent1.Compatible.PackWithReferences(model);
            var result = edit.CommitWithReferences(out var ids);
            CollectionAssert.AreEqual(expected.Bytes, result);
            using var updated = PackDocument.Open(result);
            Assert.AreEqual(updated.ReferenceCount, ids.ReferenceCount);
            var reachable = new HashSet<SaveA>();
            foreach (var start in players.Append(model.Abandoned!).Append(model.Inner!))
                for (var item = start; item != null && reachable.Add(item); item = item.Next) { }
            foreach (var (node, id) in originals)
            {
                Assert.AreEqual(reachable.Contains(node), ids.TryRemap(id, out int actual));
                if (actual > 0) Assert.AreEqual(expected.GetReferenceId(node), actual);
            }
        }
    }
}
