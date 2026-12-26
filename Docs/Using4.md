# Using SmartPackager 4.0

## Source setup

With `SmartPackager` and the application as sibling directories use these references. The runtime package already supplies the analyzer when installed through NuGet.

```xml
<ItemGroup>
  <ProjectReference Include="../SmartPackager/SmartPackager/SmartPackager.csproj" />
  <ProjectReference Include="../SmartPackager/SmartPackager.Generator/SmartPackager.Generator.csproj"
                    OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
</ItemGroup>
```

A root name must be a unique C# identifier within the assembly. Select closed types, for example `typeof(Box<int>)`. Declare one root per independent entry point. The generator traverses reachable members, element types and base types. It caches the symbol before following recursive edges. The generated module is a static class under `SmartPackager.Generated`. A type available only within the assembly gets an internal codec.

A public root emits `PackExport` metadata. When the type's defining DLL publishes a root, a consuming generated codec uses the exported operations and schema. Open [SP.Contracts](../SP.Contracts) and [SP.Probe](../SP.Probe/Program.cs) for a closed generic and two private fields named `key` in different declaring types. An assembly can also explicitly call a dependency's public codec. Including an unrelated reference leaves the selected roots unchanged.

The EMI and SmartPackager generators compile the same [symbol analysis and code emitter](../SmartPackager.Schema) into their analyzers. Neither generator reads files emitted by the other. Packaging a standalone codec does not require the EMI runtime.

## Generated entry points

`var codec = Game_ClientPacks.Point` retains the generated, sealed codec type. Assigning the same object to `WireCodec<Position>` is useful in generic code. Both call the specialized root implementation. Keeping the concrete type also makes the target known at the call site. The compiler can then inline small operations. See [the comparison](StaticGeneration.md) for measurements of both forms.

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
2. Select public instance fields and properties with a public getter and a setter. Static, compiler-generated and explicitly skipped members are ignored. Use `[NotPack]` or `[NonSerialized]` for fields that should stay local. `NotPack` also works on properties. Use `SmartPackager.Automatic` for the SmartPackager attributes.
3. `[SearchPrivateFields]` opts in to non-public fields. Inaccessible fields use [UnsafeAccessor](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.unsafeaccessorattribute?view=net-10.0) with the original field name, declaring type and field type. Struct receivers pass by reference. For closed generic owners the generated accessor mirrors the generic definition. Export the root from the defining DLL for private fields.
4. A class needs an accessible parameterless constructor. A struct starts as `default`. Selected readonly fields, fixed buffers, ref fields, init-only or inaccessible setters, indexers, unsupported generic private access and open or unbounded type graphs produce `SP4001`. Supply a codec if automatic construction cannot preserve the invariants. A class supplied as a base type with a different concrete runtime type requires an explicit representation.
5. Keep getters deterministic. Variable-size packing measures and then writes the same value. Mutating a graph between the operations can invalidate the size or identity map.

## Custom codecs

A local `PackCodec` declaration takes precedence over built-in and automatic representations. Give the representation a positive integer version. The fully qualified codec name, version and fixed size participate in the schema. Increment the version whenever the meaning or encoding of the bytes changes.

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

[Format and bounds](Format4.md) · [Verification](StaticGeneration.md) · [Overview](../README.md)
