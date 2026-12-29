#nullable enable
using System.Collections.Generic;
using SmartPackager;

namespace InventoryExample;

public struct Item
{
    [PackRange(0, ushort.MaxValue)]
    public int Id;

    public byte Quantity;
}

public sealed class Inventory
{
    public string? Name;
    public bool Locked;
    public List<Item> Items { get; } = new();
}

[PackBody<Inventory>(version: 1, lifetime: PayloadLifetime.Independent)]
public static class InventoryCodec
{
    private const int MaxItems = 0x7F;
    private const int LockedBit = 0x80;

    public static int Measure(ref MeasureContext c, Inventory bag, WireCodec<Item> item) =>
        checked(MeasureContext.StringSize(bag.Name) + 1 + c.Items(bag.Items, item, MaxItems));

    public static void Write(ref WireWriter w, Inventory bag, WireCodec<Item> item)
    {
        w.String(bag.Name);
        w.Take(1)[0] = (byte)(bag.Items.Count | (bag.Locked ? LockedBit : 0));
        w.Items(bag.Items, item, MaxItems);
    }

    public static void Read(ref WireReader r, Inventory bag, WireCodec<Item> item)
    {
        bag.Name = r.String();
        byte header = r.Take(1)[0];
        bag.Locked = (header & LockedBit) != 0;
        r.Items(bag.Items, header & MaxItems, item);
    }
}
