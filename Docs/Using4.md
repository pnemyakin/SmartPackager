# Using SmartPackager 4.0

## Local package

Run these commands from the parent directory of the SmartPackager repository with the .NET 10 SDK. The package includes the generator. Use an empty local package cache for the demo if you already installed another build with the same version.

```powershell
dotnet pack SmartPackager/SmartPackager/SmartPackager.csproj -c Release -o ./feed
dotnet new console -f net10.0 -o PackDemo
dotnet add PackDemo/PackDemo.csproj package SmartPackager --version 4.0.0 --source ./feed
```

Replace `PackDemo/Program.cs` with any [complete example](../README.md#1-упаковать-значение) and run `dotnet run -c Release --project PackDemo`.

## Source setup

With `SmartPackager` and the application as sibling directories use these references. The runtime package already supplies the analyzer when installed through NuGet.

```xml
<ItemGroup>
  <ProjectReference Include="../SmartPackager/SmartPackager/SmartPackager.csproj" />
  <ProjectReference Include="../SmartPackager/SmartPackager.Generator/SmartPackager.Generator.csproj"
                    OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
</ItemGroup>
```

## Automatic type discovery

Use the [short API](../README.md#1-упаковать-значение) in any project that references the analyzer. The sender and receiver can be built separately. Either a write or a read is enough to request the complete Fast codec. The first use of a closed type selects its codec once in that assembly. The generated `SmartPackager.Packager` class is internal to the compilation.

```csharp
using System;
using SmartPackager;
using SmartPackager.Automatic;

var player = new Player(7) { Health = 95, Local = 42 };
byte[] bytes = Send(player);
Player copy = Receive<Player>(bytes);
Console.WriteLine($"{copy.Id} {copy.Health} {copy.Local}"); // 7 95 0

static byte[] Send<T>(T value) => Encode(value);
static byte[] Encode<U>(U value) => Packager.Pack(value);
static T Receive<T>(byte[] bytes) => Packager.Unpack<T>(bytes);

public sealed class Player
{
    public int Id { get; }
    [PackRange(0, 100)] public int Health;
    [NotPack] public int Local;
    public Player(int id) => Id = id;
}
```

Roslyn binds `Send(player)` to `Send<Player>`. Following the call to `Encode` gives the generator the concrete type for `Packager.Pack(value)`. Repeated calls and aliases of the same type share a codec. A helper may receive several concrete types. The generator follows statically bound methods, local functions, constructors, generic owners and nested type arguments in this compilation. A closed generic call in another assembly cannot supply missing type arguments when this one builds.

For a reusable helper in another DLL, accept a `WireCodec<T>` argument and pass `Packager.Create<Player>()` from the application. See [CodecConsumer](../SP.Contracts/Equipment.cs). A caller that has only `object`, `dynamic` or an unresolvable open type needs a concrete contract, a [union](#declaring-groups-records-and-unions) or an explicit codec. Unresolved paths, generic dispatch through an interface or virtual method and unbounded expansion produce `SP4001`. No types are discovered at runtime.

### Results from another source generator

A call such as `var reply = await proxy.Load(); Packager.Pack(reply)` can depend on a proxy generated in the same project. Roslyn supplies each generator with the original compilation. If the argument is still unresolved, SmartPackager also makes locally declared `PackRoot`, `PackBody`, `PackAs` and closed `PackCodec` types available to the short API. The [analyzer](../SmartPackager.Generator/LateCallAnalyzer.cs) then checks the actual calls after generation. It reports `SP4001` for a missing codec. Keep analyzers enabled for this build-time check.

For an ordinary type defined in your sources, either give the local an explicit type, such as `Inventory reply = await proxy.Load()`, or use `Packager.Pack<Inventory>(reply)`. A separate `Packager.Create<Inventory>()` also requests the codec. A type definition itself emitted by another generator must be visible to SmartPackager in advance, for example through a referenced assembly.

## Explicit roots

Use `[assembly: PackRoot(typeof(Position), "Point")]` to publish a named entry point, request Compatible documents or retain the concrete generated type. Give each root a unique C# identifier and a closed type. An equivalent local call reuses the explicit root. An automatic request alone never publishes a codec to other assemblies. The generator traverses reachable members, element types and base types. It caches the symbol before following recursive edges. The generated module is a static class under `SmartPackager.Generated`. A type available only within the assembly gets an internal codec.

A public root emits `PackExport` metadata. When the type's defining DLL publishes a root, a consuming generated codec uses the exported operations and schema. Open [SP.Contracts](../SP.Contracts) and [SP.Probe](../SP.Probe/Program.cs) for a closed generic and two private fields named `key` in different declaring types. An assembly can also explicitly call a dependency's public codec. Including an unrelated reference leaves the selected roots unchanged.

The EMI and SmartPackager generators compile the same [symbol analysis and code emitter](../SmartPackager.Schema) into their analyzers. Neither generator reads files emitted by the other. Packaging a standalone codec does not require the EMI runtime.

## Generated entry points

`var codec = Game_ClientPacks.Point` retains the generated, sealed codec type. Assigning the same object to `WireCodec<Position>` is useful in generic code. Both call the specialized root implementation. Keeping the concrete type also makes the target known at the call site. The compiler can then inline small operations. See [the .NET 10 measurements](ReleaseMeasurements.md) for the short API, concrete codec, base class and direct calls.

`Size`, both `Pack` overloads and both `Unpack` overloads start an independent message. For built-in fixed-width structs, the generator knows the size, field order and byte offsets. It emits little-endian operations on a validated span. Nested fields use their encoded widths, independent of CLR alignment. A fixed-size custom codec still runs its own code and has its byte count checked.

A complete message with no possible shared instances can omit identity bookkeeping. For example, a player with one inventory array and a name needs only the null and new-instance tags. Strings are values in this format. Two inventory fields could be the same array, so that message uses a shared map. Cycles, opaque codecs, imported formats and collections of potentially shared references also keep the general path. These choices leave the schema and bytes unchanged.

The lower-level `Measure`, `Write` and `Read` operations always honor the caller's context. A previous value in that context can be the target of a reference. Use these operations to [compose messages](#ownership-and-message-boundaries).

**Upgrading an earlier 4.0 development build.** Rebuild the runtime, generators, assemblies publishing roots and their consumers together. The generated property now returns the concrete codec subtype, and the standalone methods on `WireCodec<T>` are virtual. Existing assignments to the base type remain valid. A binary compiled against the older property signature needs recompilation.

## NativeAOT publishing

The **application being published** chooses the optimization preference. Put the following property group in the executable project's `.csproj`. Referencing SmartPackager as a package or project does not set the preference in the consuming application.

```xml
<PropertyGroup>
  <OptimizationPreference>Speed</OptimizationPreference>
</PropertyGroup>
```

Publish in Release with `dotnet publish -c Release -r win-x64 -p:PublishAot=true`, replacing the runtime identifier as appropriate. For a single publish you can instead pass `-p:OptimizationPreference=Speed` on that command. Apply it separately to every executable you ship. The setting does not enable NativeAOT on its own or change the wire format. Compare throughput and binary size on your target platform.

## Choosing members

1. Base declarations precede derived ones. At each level members use ordinal C# name order. A virtual property occupies its original slot. An intentionally hidden field has a separate slot qualified by its declaring type.
2. Select public instance fields and properties with a public getter and a setter. Skip indexers, unbound computed getters, static members, compiler-generated storage and explicitly excluded members. Indexers do not participate in constructor matching. A model with no selected data needs an explicit representation. Use `[NotPack]` or `[NonSerialized]` for fields that should stay local. `NotPack` also works on properties. Import `SmartPackager.Automatic` for `NotPack` and `SearchPrivateFields`. Attributes such as `PackRange` and `PackAs` belong to `SmartPackager`.
3. `[SearchPrivateFields]` opts in to non-public fields. Inaccessible fields use [UnsafeAccessor](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.unsafeaccessorattribute?view=net-10.0) with the original field name, declaring type and field type. Struct receivers pass by reference. For closed generic owners the generated accessor mirrors the generic definition. Export the root from the defining DLL for private fields.
4. A mutable class starts with an accessible parameterless constructor. A plain struct starts as `default`. [Constructor binding](#declaring-groups-records-and-unions) also supports immutable values. Unbound selected readonly fields, fixed buffers, ref fields, inaccessible setters, unsupported generic private access and open or unbounded type graphs produce `SP4001`. Use a closed union or an explicit codec for polymorphic values.
5. Keep getters deterministic. For a variable-size Fast message, `Pack(value)` computes the size before it allocates an array and writes the value. `Pack(value, destination)` writes directly to the supplied buffer. Mutating a graph between the operations can invalidate the size or identity map.

## Value adapters

For a value type that maps to a built-in fixed scalar or a string, supply two ordinary static methods. The example uses two bytes per item. The same mapping applies to a single value, a field and elements in collections.

```csharp
using System;
using SmartPackager;

byte[] bytes = Packager.Pack(new ItemId(513));
ItemId copy = Packager.Unpack<ItemId>(bytes);
Console.WriteLine($"{Convert.ToHexString(bytes)} {copy.Value}"); // 0102 513

public readonly record struct ItemId(int Value);

[PackAs<ItemId, ushort>(version: 1)]
internal static class ItemFormat
{
    public static ushort ToWire(ItemId value) => checked((ushort)value.Value);
    public static ItemId FromWire(ushort value) => new(value);
}
```

Declare the adapter in the project using the type. The type itself may live in another DLL. Use an accessible, non-generic static class and accessible static methods with the exact parameter and return types shown. The source must be a non-stack-only value type. The wire type must be distinct and use its built-in representation. Validate application-specific limits in both conversions. A string conversion must handle or reject null. Keep conversions deterministic since sizing a string can call `ToWire` before writing.

The adapter type, its positive version (default 1) and the wire representation contribute to the schema. Increment the version when the meaning of the conversion changes. Duplicate adapters and a simultaneous closed `PackCodec` for the same type cause `SP4001`. A concrete mapping takes precedence over an open generic family. To share a mapping, publish a [named root](#explicit-roots) in the model's assembly. [EquipmentId](../SP.Contracts/Equipment.cs) shows how the adapter can stay internal.

## Class bodies

Use `[PackBody<T>]` when you want a custom layout inside a class and the usual [reference tags](Format4.md#structures-collections-and-identity). The generator calls your code once per new instance. It handles nulls, shared references, nesting and registration. Callers keep using `Packager.Pack` and `Packager.Unpack<T>`.

This example writes a four-byte body and calls the record's constructor on read. Run it in a .NET 10 console project with the SmartPackager package.

```csharp
using System;
using SmartPackager;

var score = new Score(42);
var bytes = Packager.Pack(score);
Console.WriteLine(Convert.ToHexString(bytes)); // 012A000000
Console.WriteLine(Packager.Unpack<Score>(bytes).Points); // 42

public sealed record Score(int Points);

[PackBody<Score>(fixedSize: 4)]
internal static class ScoreCodec
{
    public static void Write(ref WireWriter w, Score score) => w.Int32(score.Points);
    public static Score Read(ref WireReader r) => new(r.Int32());
}
```

`fixedSize` counts only the bytes you write for a new instance. The generator verifies the width on write and read. The whole class still has `FixedSize == -1`. Null takes one byte and a repeated reference takes five. With a variable body, omit `fixedSize` and implement `static int Measure(ref MeasureContext c, T value)`. Return a nonnegative byte count for the contents alone. Check your arithmetic. Packing directly into an existing buffer skips measurement, so enforce input limits on the write path too.

Choose one form of `Read` for the whole class.

| Method | When it runs | Reference behavior |
| --- | --- | --- |
| `static void Read(ref WireReader r, T value)` | The generator has created and registered the instance. Fill its members. | A child may refer to this object, even while you read it. |
| `static T Read(ref WireReader r)` | Read the contents and return a fresh instance of the declared type. | The generator reserves its index first. Sharing works after construction. A reference to the unfinished instance is invalid. |

Filling normally uses an accessible parameterless constructor, including its initializers. For a simple data class you can opt into [skipping the constructor](#explicit-construction-bypass). A factory can call any suitable constructor itself. Derived runtime values require a declared polymorphic representation.

### An inventory with a custom header

Run `dotnet run -c Release --project Examples/Inventory` from the repository. The [complete codec](../Examples/Inventory/InventoryCodec.cs) stores a UTF-8 name, one byte combining a lock flag with a seven-bit count, and up to 127 items. Each item occupies three bytes. The `int` identifier uses `[PackRange(0, ushort.MaxValue)]` and the quantity uses one byte. The [example program](../Examples/Inventory/Program.cs) checks the [15-byte packet](Format4.md#custom-class-bodies) and two references to one inventory.

The three methods receive an extra `WireCodec<Item> item` parameter. The generator supplies the item codec and includes the item schema in the parent contract. You can request several children this way. Append the same parameter types in the same order to each operation. A fixed body only accepts fixed-size children. Use the context passed into the method to preserve identity across nested values.

| Call in the inventory codec | Effect |
| --- | --- |
| `c.Items(bag.Items, item, 127)` | Check the count, charge the element budget and return the content size. A fixed width needs one multiplication. |
| `w.Items(bag.Items, item, 127)` | Check the count again for direct buffer writes and serialize each element. |
| `r.Items(bag.Items, header & 0x7F, item)` | Validate the count, minimum input and storage budget before growing the empty destination list. |

These helpers encode the elements in order. The caller supplies the count in its header. The list itself has no tag or identity. When the list can be null or shared, request `WireCodec<List<Item>>` and use its `Measure`, `Write` and `Read` operations instead. Use `WireCodec<T>.MinimumSize` as a lower bound when reserving storage for a custom collection.

Declare the codec on an accessible non-generic static class in the consuming project. A [published root](#explicit-roots) lets another assembly use the same code. The default `version` is 1. Increment it whenever your own byte layout or its meaning changes. The default `lifetime` is `Unknown`. Set `PayloadLifetime.Independent` only if decoded values own their data. Child lifetimes also participate. The [raw codec](#custom-codecs) remains available for full control of tags or an open generic family.

## Custom codecs

A raw `PackCodec` owns the whole representation, including any null and reference markers. A local `PackCodec` declaration takes precedence over built-in and automatic representations. Give the representation a positive integer version. The fully qualified codec name, version and fixed size participate in the schema. Increment the version whenever the meaning or encoding of the bytes changes.

```csharp
using SmartPackager;

[assembly: PackRoot(typeof(Color), "Pixel")]
[assembly: PackCodec(typeof(Color), typeof(ColorCodec), 1, 1, PayloadLifetime.Independent)]

public readonly record struct Color(byte Value);
public static class ColorCodec
{
    public static void Write(ref WireWriter writer, Color value)
        => writer.Take(1)[0] = value.Value;
    public static Color Read(scoped ref WireReader reader)
        => new(reader.Take(1)[0]);
}
```

For a variable size use `fixedSize: -1` and include `public static int Measure(ref MeasureContext context, T value)`. Return a nonnegative byte count. Negative measurements are rejected before adding other fields, and a total above `Int32.MaxValue` causes an overflow exception. For example, a string wrapper can use `MeasureContext.StringSize(value.Text)`, `writer.String(value.Text)` and `reader.String()`. When delegating to a generated child, pass along the current context, writer or reader. Calling `Pack` or `Unpack` inside a custom format starts a new graph.

Check arithmetic in user code and cap counts before allocation. The fixed-size adapter checks the number of bytes consumed and written. The generator cannot prove what a custom codec does internally. An omitted lifetime defaults to `Unknown`. Declare `Independent` only when the decoded value has no references to input storage. `Borrowed` requires a stack-only type. `Transferred` is a lifetime declaration for an adapter that implements ownership itself. A bare `WireReader` does not transfer a rented array.

## Ownership and message boundaries

```csharp
using System;
using SmartPackager;
using SmartPackager.Generated;

[assembly: PackRoot(typeof(BorrowedBytes), "View")]

static void Consume(scoped BorrowedBytes value)
{
    System.Console.WriteLine(value.Span.Length);
}

byte[] packet = [17, 18, 2, 0, 0, 0, 41, 42, 99];
Consume(Game_ClientPacks.View.Unpack(packet.AsSpan(2, 6)));
```

In this example the first two bytes and final byte belong to the enclosing packet. Only `41, 42` are visible. A borrowed view aliases input until the caller releases it. Use `value.Span.ToArray()` to keep it across an asynchronous boundary. A generated `byte[]` decoder always creates independent storage for the first occurrence of an array. A back reference within that read keeps the same instance.

For lower-level composition, create one `WireWriter` over a destination, call each codec's `Write(ref writer, value)` and record `writer.Position`. Use one `WireReader` over exactly that many bytes, call the matching `Read(ref reader)` operations, then `reader.Finish()`. Reuse a single `MeasureContext` when adding the measured sizes of values that may refer to each other. Use fresh contexts for independent messages.

## Declaring groups, records and unions

In a project named `Game`, the generated module is `SmartPackager.Generated.GamePacks`. Each declaration requests only the listed entry point. The examples below assume the application uses the SmartPackager package.

```csharp
using SmartPackager;
using static SmartPackager.Generated.GamePacks;

[assembly: PackGroup("State", typeof(int), typeof(string), typeof(float))]
[assembly: PackRoot(typeof(List<IItem>), "Inventory")]

var bytes = State.Pack(17, "Alex", 83f);
State.Unpack(bytes, out var id, out var name, out var health);
var buffer = new byte[State.Size(id, name, health)];
int used = State.Pack(buffer, id, name, health);

var items = Inventory.Unpack(Inventory.Pack([new Coin(10), new Tool(7)]));

[PackUnion(1, typeof(Coin)), PackUnion(2, typeof(Tool))]
public interface IItem { }
public sealed record Coin(decimal Amount) : IItem;
public sealed record Tool(int Id) : IItem;
```

A group takes at least two closed types. Arguments use a shared reference table. All output variables are assigned after the complete message has been validated. Groups containing ordinary values also expose the corresponding tuple through `WireCodec<(...)>`. The tuple form supports the same stream helpers as roots. A stack-only argument requires the direct group methods.

The generator uses the normal mutable path when available. It can select an unambiguous constructor for immutable data. Use `[PackConstructor]` to select one explicitly. Each parameter must match one selected member by exact type and case-insensitive name. Values are read in wire order and passed to the constructor in its declared order. Matching read-only fields, getter-only properties and init-only members are supported. Computed getters remain opt-in through constructor binding. A member marked `required` needs a constructor with `SetsRequiredMembers`. Use stable nonzero union tags from 1 to 65535 and an exact list of concrete classes.

### Explicit construction bypass

Use `[PackWithoutConstructor]` only for a simple data class whose invariants are completely restored by its serialized fields. A matching constructor is usually enough. If the class cannot be reconstructed normally and lacks this attribute, the generator reports `SP4001`.

```csharp
using System;
using SmartPackager;
using SmartPackager.Automatic;

var original = new Snapshot("game");
Snapshot copy = Packager.Unpack<Snapshot>(Packager.Pack(original));
Console.WriteLine($"{copy.Tick} {copy.Local}"); // 4 0

[PackWithoutConstructor]
public sealed class Snapshot
{
    public int Tick;
    [NotPack] public int Local = 99;
    public Snapshot(string context) => Tick = context.Length;
}
```

**Both the instance constructor and field initializers are skipped.** New instances start with zero or null in every field. The reader registers them before filling their selected fields so references and cycles work. An existing object reused by `UnpackInto` keeps its skipped fields. A newly allocated replacement follows the same rule as `Unpack`. The allocation policy is local and adds no wire bytes.

The defining project must generate this codec. Use a sealed, non-generic class deriving directly from `object`, with mutable public instance fields and no interfaces. Records, properties, events, finalizers, private instance storage, readonly or required fields and a simultaneous `[PackConstructor]` are rejected. The checks include skipped fields and reject known handles and disposable types. The generator cannot prove arbitrary user code safe. Avoid this attribute on classes that own resources, require validation or rely on constructor side effects. For a consumer in another assembly, publish a public `PackRoot` in the defining project.

## Updating an existing graph

```csharp
using SmartPackager;
using static SmartPackager.Generated.GamePacks;

[assembly: PackRoot(typeof(Player), "PlayerState")]

var current = new Player { Inventory = new int[50] };
byte[] payload = PlayerState.Pack(new Player { Inventory = new int[50] });
PlayerState.UnpackInto(payload, ref current, maxCollectionBytes: 4096);

public sealed class Player { public int[]? Inventory; }
```

`UnpackInto` validates the complete payload before writing to the destination. A read failure leaves the existing fields and collection elements intact. A null value replaces the destination with null. Give this call exclusive access to both input and destination. Other owners of reused buffers will see the update. Avoid mutating either one during decoding.

Inspect `codec.SupportsReuse` to determine whether the generator emitted a reuse path. It requires a proven tree with writable fields and no possible shared instances. Numeric primitive arrays retain their storage for an exact shape match. A list of those elements can reuse sufficient capacity. Nested objects can be retained when their exact runtime type matches. Slices that overlap the message use replacement storage. The current specialization requires little endian and a bounded plan of up to 256 values. Strings can still allocate. Cycles, arbitrary setters, immutable roots, opaque codecs and unsupported collection shapes use a successful complete decode followed by replacement. See [the PlayerData and WorldChunk tests](../SP.WireTests/ReuseTests.cs).

## Generic custom codecs

```csharp
using SmartPackager;

[assembly: PackCodec(typeof(Box<>), typeof(BoxCodec<>), 1,
    lifetime: PayloadLifetime.Independent)]
[assembly: PackRoot(typeof(Box<int>), "Item")]

public readonly record struct Box<T>(T Value);
public static class BoxCodec<T>
{
    public static int Measure(ref MeasureContext c, Box<T> v, WireCodec<T> item)
        => item.Measure(ref c, v.Value);
    public static void Write(ref WireWriter w, Box<T> v, WireCodec<T> item)
        => item.Write(ref w, v.Value);
    public static Box<T> Read(ref WireReader r, WireCodec<T> item)
        => new(item.Read(ref r));
}
```

The generator closes the codec with the family's type arguments. A specific closed registration wins. The simple calling convention remains available when the representation does not use a generated child. Alternatively, append one `WireCodec<TArg>` per type parameter to all required methods, in parameter order. The generator supplies the concrete operations and includes their schemas. Child operations must share the enclosing contexts for budgets, identity and cycles. See [an open collection and a two-argument codec](../SP.WireTests/GenericTests.cs).

## Streams and pipes

```csharp
using System.Buffers;
using SmartPackager;
using static SmartPackager.Generated.GamePacks;

[assembly: PackRoot(typeof(int[]), "Ids")]

using var file = new MemoryStream();
long offset = file.Position;
int size = Ids.Pack(file, offset, [4, 5]);
int[] first = Ids.Unpack(file, offset, size);
long next = file.Position;
await Ids.WriteFrameAsync(file, [6, 7]);
int[] second = await Ids.ReadFrameAsync(file, offset: next);

var destination = new ArrayBufferWriter<byte>();
Ids.WriteFrame(destination, first);
var input = new ReadOnlySequence<byte>(destination.WrittenMemory);
if (Ids.TryReadFrame(ref input, out var value)) Console.WriteLine(value[0]);
```

Use `Pack(value, IBufferWriter<byte>)` and `Unpack(in ReadOnlySequence<byte>)` for a single raw message. The writer reserves one contiguous span and advances only after a successful write. A sequence with one segment is read directly. Multiple segments use a rented buffer limited to one message. Buffered readers require `PayloadLifetime.Independent`.

`WriteFrame`, `ReadFrame` and their async variants work at the current position. An explicit offset requires a seekable stream. The stream stays open. Short reads are retried until the complete frame has arrived. Truncation raises `EndOfStreamException`. A failed or cancelled stream operation can consume a prefix. Seek again using a known offset or abandon the incomplete frame.

`TryReadFrame` returns false for an incomplete sequence. Success consumes one frame and leaves any tail in the sequence. Invalid input throws without consuming it. The `PipeReader` overload of `ReadFrameAsync` drains fragments while waiting for the remainder. The `PipeWriter` overload of `WriteFrameAsync` flushes the frame. The caller owns completion. Set a cancellation token for a slow or disconnected peer.

Large files use many bounded records. Each record must fit a contiguous payload. The [large-file test](../SP.ParityTests/LargeDataStreamTests.cs) writes 220 records with 10,000,000 data bytes each and verifies every byte in a second pass.

[Optional field encodings](Format4.md#optional-integer-representations) · [Versioned documents](Documents4.md) · [Build-time baselines](Verification4.md)
