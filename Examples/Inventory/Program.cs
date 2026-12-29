using InventoryExample;
using SmartPackager;

var bag = new Inventory { Name = "Bag", Locked = true };
bag.Items.Add(new Item { Id = 42, Quantity = 3 });
bag.Items.Add(new Item { Id = ushort.MaxValue, Quantity = 1 });

byte[] data = Packager.Pack(bag);
Inventory copy = Packager.Unpack<Inventory>(data);
Console.WriteLine(Convert.ToHexString(data));

if (Convert.ToHexString(data) != "0103000000426167822A0003FFFF01" ||
    copy.Name != bag.Name || !copy.Locked || !copy.Items.SequenceEqual(bag.Items))
    throw new InvalidDataException("Inventory round trip failed.");

var pair = Packager.Unpack<Inventory[]>(Packager.Pack(new[] { bag, bag }));
if (!ReferenceEquals(pair[0], pair[1]))
    throw new InvalidDataException("Shared inventory lost.");

Console.WriteLine($"PASS {copy.Name}, {copy.Items.Count} items, {data.Length} bytes, shared reference.");
