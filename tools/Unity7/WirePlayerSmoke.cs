using System;
using System.Collections.Generic;
using System.IO;
using InventoryExample;
using SmartPackager;
using SmartPackager.Compatible;
using UnityEngine;
using static SmartPackager.Generated.Assembly_CSharpPacks;

[assembly: PackRoot(typeof(UnitySave), "Player", Compatible = true)]
[assembly: PackRoot(typeof(UnitySaveV2), "NewPlayer", Compatible = true)]
[assembly: PackRoot(typeof(UnityTransform), "TransformCodec")]
[assembly: PackGroup("Pair", typeof(int), typeof(string), Compatible = true)]

[PackContract("unity.player")]
public sealed class UnitySave
{
    [PackVarInt] public int[] Inventory;
    public Dictionary<string, UnitySave> Friends;
    public int Level;
}

[PackContract("unity.player", 2)]
public sealed class UnitySaveV2
{
    public int[] Inventory;
    public Dictionary<string, UnitySaveV2> Friends;
    [FormerlyNamed("Level")] public long Xp;
    [DefaultWhenMissing(100)] public int Health;
}

public sealed class UnityTransform
{
    public float[] Positions;
    public int Id;
}

[SmartPackager.Automatic.SearchPrivateFields]
public sealed class PrivatePosition
{
    private int code;
    public void Set(int n) => code = n;
    public int Get() => code;
}

// The counter belongs to one isolated player process.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
[PackWithoutConstructor]
public sealed class TickData
{
    public static int Calls;
    public int Tick;
    public TickData(string context) { Calls++; Tick = context.Length; }
}

public readonly struct Slot
{
    public readonly int Index;
    public Slot(int index) => Index = index;
}

[PackAs<Slot, ushort>]
public static class SlotAdapter
{
    public static ushort ToWire(Slot v) => checked((ushort)v.Index);
    public static Slot FromWire(ushort index) => new Slot(index);
}

public static class WirePlayerSmoke
{
    // Do not request Vector3 directly anywhere in either build. A second root
    // would mask a failure to follow the generic write or read call chain.
#if UNITY_SERVER
    private static T Receive<T>(byte[] bytes) => Decode<T>(bytes);
    private static U Decode<U>(byte[] bytes) => Packager.Unpack<U>(bytes);

    private static void RejectLength(int length)
    {
        try { Receive<Vector3>(new byte[length]); }
        catch (InvalidDataException) { return; }
        throw new InvalidDataException("Accepted " + length + " bytes");
    }
#else
    private static byte[] Send<T>(T value) => Encode(value);
    private static byte[] Encode<U>(U value)
    {
        var bytes = Packager.Pack(value);
        var buffer = new byte[bytes.Length + 5];
        int written = Packager.Pack(value, buffer.AsSpan(3));
        Require(written == bytes.Length && bytes.AsSpan().SequenceEqual(buffer.AsSpan(3, written)));
        return bytes;
    }
#endif

    private static string Coordinates()
    {
        var obj = new GameObject("Coordinate test");
        var file = Path.Combine(Application.dataPath, "..", "coords.bin");
#if UNITY_SERVER
        var bytes = File.ReadAllBytes(file);
        obj.transform.position = Receive<Vector3>(bytes);
        var p = obj.transform.position;
        Require(p.x == 1f && p.y == -2f && p.z == 3f);
        RejectLength(11);
        RejectLength(13);
#else
        obj.transform.position = new Vector3(1f, -2f, 3f);
        var bytes = Send(obj.transform.position);
        File.WriteAllBytes(file, bytes);
#endif
        string hex = BitConverter.ToString(bytes).Replace("-", "");
        Require(hex == "0000803F000000C000004040");
        return hex;
    }
    private static string ExchangeInventory()
    {
        var file = Path.Combine(Application.dataPath, "..", "inventory.bin");
#if UNITY_SERVER
        var bytes = File.ReadAllBytes(file);
        var bag = Receive<Inventory>(bytes);
        Require(bag.Name == "Bag" && bag.Locked && bag.Items.Count == 2);
        Require(bag.Items[0].Id == 42 && bag.Items[0].Quantity == 3);
        Require(bag.Items[1].Id == ushort.MaxValue && bag.Items[1].Quantity == 1);
#else
        var bag = new Inventory { Name = "Bag", Locked = true };
        bag.Items.Add(new Item { Id = 42, Quantity = 3 });
        bag.Items.Add(new Item { Id = ushort.MaxValue, Quantity = 1 });
        var bytes = Send(bag);
        File.WriteAllBytes(file, bytes);
#endif
        string hex = BitConverter.ToString(bytes).Replace("-", "");
        Require(hex == "0103000000426167822A0003FFFF01");
        return hex;
    }

    private static T Copy<T>(T value, int expectedSize)
    {
        var bytes = Packager.Pack(value);
        Require(bytes.Length == expectedSize);
        return Packager.Unpack<T>(bytes);
    }

    private static void CheckComponents()
    {
        var q = Copy(new Quaternion(1f, -2f, 3f, 4f), 16);
        Require(q.x == 1f && q.y == -2f && q.z == 3f && q.w == 4f);
        // Reconstructing width from xMax - xMin would lose the 1 at this magnitude.
        var r = Copy(new Rect(1e8f, -2f, 1f, -3f), 16);
        Require(r.x == 1e8f && r.y == -2f && r.width == 1f && r.height == -3f);
        var ri = Copy(new RectInt(17, -8, -3, 4), 16);
        Require(ri.x == 17 && ri.y == -8 && ri.width == -3 && ri.height == 4);
        var b = new Bounds(new Vector3(1e8f, 5f, -2f), new Vector3(2f, 3f, 4f));
        var b2 = Copy(b, 24);
        Require(b2.center.Equals(b.center) && b2.extents.Equals(b.extents));
        var bi = new BoundsInt(2, 3, 4, -1, 5, 6);
        var bi2 = Copy(bi, 24);
        Require(bi2.position.Equals(bi.position) && bi2.size.Equals(bi.size));
    }

    private static void Require(bool condition)
    {
        if (!condition) throw new InvalidDataException("SmartPackager player check failed");
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void Run()
    {
        if (Application.isEditor) return;
        try
        {
            string hex = Coordinates();
            string inventory = ExchangeInventory();
            CheckComponents();
            var slot = Packager.Pack(new Slot(513));
            Require(slot.Length == 2 && slot[0] == 1 && slot[1] == 2 && Packager.Unpack<Slot>(slot).Index == 513);
            var tick = new TickData("game");
            Require(Packager.Unpack<TickData>(Packager.Pack(tick)).Tick == 4 && TickData.Calls == 1);
            var hidden = new PrivatePosition();
            hidden.Set(7);
            Require(Packager.Unpack<PrivatePosition>(Packager.Pack(hidden)).Get() == 7);
            var value = new UnitySave
            {
                Inventory = new[] { 1, 128, 4096 }, Level = 7,
                Friends = new Dictionary<string, UnitySave>(StringComparer.OrdinalIgnoreCase)
            };
            value.Friends.Add("Me", value);
            byte[] packed = Player.Pack(value);
            Require(Player.Size(value) == packed.Length);
            var copy = Player.Unpack(packed);
            Require(ReferenceEquals(copy, copy.Friends["me"]) && copy.Inventory[1] == 128);
            byte[] doc = Player.Compatible.Pack(value);
            Require(NewPlayer.Compatible.CheckCompatibility(doc).CanUnpack);
            var current = NewPlayer.Compatible.Unpack(doc);
            Require(current.Health == 100 && current.Xp == 7 && ReferenceEquals(current, current.Friends["me"]));
            using (var stream = new MemoryStream())
            {
                Pair.WriteFrame(stream, (42, "мир"));
                Require(Pair.ReadFrame(stream, 0) == (42, "мир"));
            }
            var buffer = new float[3];
            var prior = new UnityTransform { Positions = buffer };
            var bytes = TransformCodec.Pack(new UnityTransform { Positions = new[] { 4f, 5f, 6f }, Id = 3 });
            TransformCodec.UnpackInto(bytes, ref prior);
            Require(ReferenceEquals(buffer, prior.Positions) && buffer[1] == 5f && prior.Id == 3);
#if ENABLE_IL2CPP && UNITY_SERVER
            const string backend = "IL2CPP server";
#elif !ENABLE_IL2CPP && !UNITY_SERVER
            const string backend = "CoreCLR player";
#else
            const string backend = "unexpected target";
#endif
            Debug.Log("PASS SmartPackager Unity player " + Application.unityVersion + " runtime " + Environment.Version + " " + backend + " Vector3=" + hex + " components=5 Inventory=" + inventory);
            Application.Quit(0);
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            Application.Quit(1);
        }
    }
}
