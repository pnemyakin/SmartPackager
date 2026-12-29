using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using SmartPackager.Automatic;
using SP.WireTests;
using System.Numerics;
using static SmartPackager.Generated.SP_WireTestsPacks;
using P = SmartPackager.Packager;

[assembly: PackRoot(typeof(MappedValues), "Mapped", Compatible = true)]
[assembly: PackRoot(typeof(SessionNode), "SavedSession", Compatible = true)]
[assembly: PackRoot(typeof(SlotId), "Slot")]

namespace SP.WireTests;

public struct Coordinates
{
    public float x, y, z;
    public float this[int i] { get => throw new Exception(); set => throw new Exception(); }
    public Coordinates Normalized => throw new Exception();
}

public sealed class NamedState
{
    public string Name { get; }
    public int this[int index] { get => throw new Exception(); set => throw new Exception(); }
    public NamedState() => Name = "";
    public NamedState(string name) => Name = name;
}

public sealed class PlayerRecord
{
    public int Id { get; }
    public List<Coordinates> History { get; set; } = [];
    [NotPack] public int Local;
    [PackRange(0, 100)] public int Health;
    public PlayerRecord(int id) => Id = id;
}

public readonly record struct SlotId(int Number);
public readonly record struct Nick(string Text);
public readonly record struct BinaryFlag(bool On);

[PackAs<BinaryFlag, bool>]
internal static class FlagFormat
{
    public static bool ToWire(BinaryFlag value) => value.On;
    public static BinaryFlag FromWire(bool value) => new(value);
}

[PackAs<SlotId, ushort>(version: 2)]
internal static class SlotFormat
{
    public static ushort ToWire(SlotId value) => checked((ushort)value.Number);
    public static SlotId FromWire(ushort value) => new(value);
}

[PackAs<Nick, string>]
internal static class NickFormat
{
    public static string ToWire(Nick value) => value.Text;
    public static Nick FromWire(string? name) => new(name ?? throw new InvalidDataException());
}

public sealed record MappedValues(Nick Name, List<SlotId> Slots, Nick[] Names, SlotId? Optional);

[PackWithoutConstructor]
public sealed class SessionNode
{
    public static int Calls;
    public int Id;
    public SessionNode? Next;
    [NotPack] public int Local = 99;
    public SessionNode(string context) { Calls++; Id = context.Length; }
}

[PackWithoutConstructor]
public sealed class SimpleSnapshot
{
    public static int Calls;
    public int[] Values;
    [NotPack] public int Local = 55;
    public SimpleSnapshot(string context) { Calls++; Values = [context.Length, 27]; }
}

internal static class MessageOperations
{
    internal static byte[] Serialize<T>(this T arg) => Packager.Pack(arg);
}

internal sealed class AutomaticSlot<T>
{
    public WireCodec<T> Codec { get; } = Packager.Create<T>();
    public T Copy(T v) => Codec.Unpack(Codec.Pack(v));
}

internal static class Slots<T>
{
    public static readonly WireCodec<T> Codec = Packager.Create<T>();
    public static WireCodec<T> Property => Packager.Create<T>();
    public static T Copy(T v) => Packager.Unpack<T>(Packager.Pack(v));
    public static (T, U) Pair<U>(T key, U item) => Packager.Unpack<(T, U)>(Packager.Pack((key, item)));
}

public class Outer<T>
{
    public sealed class Inside<U> { public T First = default!; public U Second = default!; }
}

[TestClass]
public sealed class DiscoveryTests
{
    private static byte[] Send<T>(T value) => Encode(value);
    private static byte[] Encode<U>(U value) => P.Pack(value);
    private static T Receive<T>(byte[] bytes) => Read<T>(bytes);
    private static U Read<U>(byte[] bytes) => P.Unpack<U>(bytes);

    [TestMethod]
    public void AutomaticRootsMatchTheWireAndCheckTheMessageBoundary()
    {
        var xyz = new Coordinates { x = 1, y = -2, z = 3 };
        var vector = new Vector3(1, -2, 3);
        byte[] expected = Convert.FromHexString("0000803F000000C000004040");
        var packet = Send(xyz);
        CollectionAssert.AreEqual(expected, packet);
        Assert.AreEqual(xyz, Receive<Coordinates>(packet));
        Assert.AreEqual(vector, Receive<Vector3>(packet));
        var buffer = Enumerable.Repeat((byte)77, 32).ToArray();
        int length = Packager.Pack(vector, buffer.AsSpan(3));
        Assert.AreEqual(12, length);
        Assert.AreEqual((byte)77, buffer[2]);
        Assert.AreEqual((byte)77, buffer[15]);
        Assert.AreEqual(vector, Packager.Unpack<Vector3>(buffer.AsSpan(3, length)));
        CollectionAssert.AreEqual(expected, buffer[3..15]);
        Assert.ThrowsException<InvalidDataException>(() => SendToShortBuffer(xyz));
        Assert.ThrowsException<InvalidDataException>(() => Receive<Coordinates>(packet[..11]));
        Assert.ThrowsException<InvalidDataException>(() => Receive<Coordinates>([.. packet, 0]));
        Assert.AreEqual("hello", Receive<NamedState>(Send(new NamedState("hello"))).Name);
        static void SendToShortBuffer(Coordinates pt) => Packager.Pack(pt, new byte[11]);
    }

    [TestMethod]
    public void NumericsUseOrdinaryOrdinalFieldOrder()
    {
        static void Check<T>(T value, params float[] components)
        {
            var bytes = Packager.Pack(value);
            Assert.AreEqual(components.Length * sizeof(float), bytes.Length);
            for (int i = 0; i < components.Length; i++)
                Assert.AreEqual(components[i], System.Buffers.Binary.BinaryPrimitives.ReadSingleLittleEndian(bytes.AsSpan(i * 4)));
            Assert.AreEqual(value, Packager.Unpack<T>(bytes));
        }

        Check(new Vector2(1, -2), 1, -2);
        Check(new Vector4(1, -2, 3, 4), 4, 1, -2, 3);
        Check(new Quaternion(1, -2, 3, 4), 4, 1, -2, 3);
    }

    [TestMethod]
    public void MemberRulesAndConstructorsAreSharedWithInferredRoots()
    {
        var value = new PlayerRecord(2) { Local = 12, Health = 99, History = [new Coordinates { x = 4 }] };
        var copy = P.Unpack<PlayerRecord>(P.Pack(value));
        Assert.AreEqual((2, 0, 99, 4f), (copy.Id, copy.Local, copy.Health, copy.History[0].x));
        var invalid = P.Pack(value);
        Assert.AreEqual((byte)99, invalid[1]); // class tag, then Health in ordinal member order
        invalid[1] = 101;
        Assert.ThrowsException<InvalidDataException>(() => P.Unpack<PlayerRecord>(invalid));
        value.Health = 101;
        Assert.ThrowsException<InvalidDataException>(() => P.Pack(value));
        Assert.AreSame(P.Create<PlayerRecord>(), P.Create<PlayerRecord>());
        Assert.IsNull(P.Unpack<string?>(P.Pack<string?>(null)));
    }

    [TestMethod]
    public void CallsCloseGenericOwnersExtensionsAndNestedTypes()
    {
        Assert.AreEqual(31L, Slots<long>.Copy(31));
        Assert.AreEqual((4L, "ok"), Slots<long>.Pair(4L, "ok"));
        Assert.AreEqual(1, Slots<byte>.Codec.FixedSize);
        Assert.AreEqual(2, Slots<ushort>.Property.FixedSize);
        CollectionAssert.AreEqual(new byte[] { 17, 0 }, ((short)17).Serialize());
        Func<uint, byte[]> asMethod = Send;
        CollectionAssert.AreEqual(new byte[] { 1, 0, 0, 0 }, asMethod(1));
        Func<double, byte[]> direct = P.Pack;
        Assert.AreEqual(8, direct(1).Length);
        Assert.AreEqual(19, Recurse(19, 3));
        Assert.AreEqual(33, CopyThroughLambda((sbyte)33));
        var pair = Nested(31UL, "entry");
        Assert.AreEqual((31UL, "entry"), (pair.First, pair.Second));
        Assert.AreEqual(33, CopyList(33));
        static T Recurse<T>(T v, int n) => n > 0 ? Recurse(v, n-1) : P.Unpack<T>(P.Pack(v));
        static T CopyThroughLambda<T>(T v)
        {
            Func<T, byte[]> write = x => P.Pack(x);
            return P.Unpack<T>(write(v));
        }
        static Outer<T>.Inside<U> Nested<T,U>(T first, U second)
        {
            var v = new Outer<T>.Inside<U> { First = first, Second = second };
            return P.Unpack<Outer<T>.Inside<U>>(P.Pack(v));
        }
        static T CopyList<T>(T value)
        {
            var codec = P.Create<List<T[]>>();
            return codec.Unpack(codec.Pack([new T[] { value }]))[0][0];
        }
    }

    [TestMethod]
    public void ConstructorRequestsCoverAllClosedSlots()
    {
        var numbers = new AutomaticSlot<(byte, long)>();
        var text = new AutomaticSlot<(string, Guid)>();
        Assert.AreEqual(9, numbers.Codec.FixedSize);
        Assert.AreEqual(((byte)3, 5L), numbers.Copy((3, 5)));
        Assert.AreEqual(("ok", Guid.Empty), text.Copy(("ok", Guid.Empty)));
    }

    [TestMethod]
    public void ScalarAdapterRetainsChecksInsideAnArray()
    {
        BinaryFlag[] flags = [new(true), new(false)];
        var bytes = Packager.Pack(flags);
        CollectionAssert.AreEqual(new byte[] { 1, 2, 0, 0, 0, 1, 0 }, bytes);
        CollectionAssert.AreEqual(flags, Packager.Unpack<BinaryFlag[]>(bytes));
        bytes[^1] = 2;
        Assert.ThrowsException<InvalidDataException>(() => Packager.Unpack<BinaryFlag[]>(bytes));
        Assert.ThrowsException<InvalidDataException>(() => Packager.Unpack<BinaryFlag[]>(bytes[..^1]));
    }

    [TestMethod]
    public void AdaptersAreAppliedToRootsMembersNullableValuesAndCollections()
    {
        var slot = new SlotId(513);
        Assert.AreSame(Slot, P.Create<SlotId>());
        Assert.AreEqual(2, Slot.FixedSize);
        StringAssert.Contains(Slot.Schema, "SlotFormat:2:");
        CollectionAssert.AreEqual(new byte[] { 1, 2 }, P.Pack(slot));
        Assert.ThrowsException<OverflowException>(() => P.Pack(new SlotId(70000)));
        Assert.ThrowsException<InvalidDataException>(() => P.Unpack<Nick>([255, 255, 255, 255]));
        var value = new MappedValues(new("игрок"), [slot, new(7)], [new("ok")], slot);
        byte[] bytes = P.Pack(value);
        CollectionAssert.AreEqual(bytes, Mapped.Pack(value));
        Assert.AreEqual(bytes.Length, Mapped.Size(value));
        Assert.AreSame(Mapped, P.Create<MappedValues>());
        foreach (var copy in new[] { P.Unpack<MappedValues>(bytes), Mapped.Compatible.Unpack(Mapped.Compatible.Pack(value)) })
        {
            Assert.AreEqual(value.Name, copy.Name);
            CollectionAssert.AreEqual(value.Slots, copy.Slots);
            CollectionAssert.AreEqual(value.Names, copy.Names);
            Assert.AreEqual(slot, copy.Optional);
        }
    }

    [TestMethod]
    public void ConstructorBypassPreservesCyclesAndSkipsInitializersOnlyOnNewObjects()
    {
        var value = new SessionNode("game");
        value.Next = value;
        SessionNode.Calls = 0;
        var copy = P.Unpack<SessionNode>(P.Pack(value));
        var saved = SavedSession.Compatible.Unpack(SavedSession.Compatible.Pack(value));
        var shared = P.Unpack<SessionNode[]>(P.Pack(new[] { value, value }));
        Assert.AreSame(shared[0], shared[1]);
        foreach (var current in new[] { copy, saved, shared[0] })
        {
            Assert.AreSame(current, current.Next);
            Assert.AreEqual(4, current.Id);
            Assert.AreEqual(0, current.Local);
        }
        Assert.AreEqual(0, SessionNode.Calls);
    }

    [TestMethod]
    public void ConstructorBypassAndUnpackIntoUseTheSameAllocationRule()
    {
        var codec = P.Create<SimpleSnapshot>();
        var source = new SimpleSnapshot("session");
        var target = new SimpleSnapshot("x");
        var existing = target;
        SimpleSnapshot.Calls = 0;
        byte[] packet = codec.Pack(source);
        Assert.ThrowsException<InvalidDataException>(() => codec.UnpackInto(packet[..^1], ref target));
        Assert.AreEqual(1, target.Values[0]);
        codec.UnpackInto(packet, ref target);
        Assert.AreSame(existing, target);
        Assert.AreEqual(55, target.Local);
        CollectionAssert.AreEqual(source.Values, target.Values);
        target = null!;
        codec.UnpackInto(packet, ref target);
        Assert.AreEqual(0, target.Local);
        CollectionAssert.AreEqual(source.Values, target.Values);
        Assert.AreEqual(0, SimpleSnapshot.Calls);
    }

    [TestMethod]
    public void BorrowedPayloadsPreserveTheValidatedSlice()
    {
        var bytes = Packager.Pack(new BorrowedBytes([2, 4]));
        var view = Packager.Unpack<BorrowedBytes>(bytes);
        bytes[4] = 9;
        Assert.AreEqual((byte)9, view.Span[0]);
        Assert.AreEqual(PayloadLifetime.Borrowed, P.Create<BorrowedBytes>().Lifetime);
    }
}
