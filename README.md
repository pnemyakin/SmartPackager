# SmartPackager 4.0

SmartPackager serializes typed values into a span or a new byte array. A Roslyn generator follows explicit roots at build time and emits size, write and read methods. The same code runs under the .NET 10 JIT and NativeAOT. A standalone application needs no engine, network library, registration phase or assembly scan.

[Wire format and limits](Docs/Format4.md) · [Examples and custom codecs](Docs/Using4.md) · [Measurements on .NET 10](Docs/ShortNames.md) · [Generated code](Docs/StaticGeneration.md) · [Design](Docs/SmartPackager-4.md)

## Serialize a vector

Build the package from the checkout with `dotnet pack SmartPackager/SmartPackager.csproj -c Release`. Reference `SmartPackager` version `4.0.0` from the resulting local feed. The package includes the analyzer. For project references see [source setup](Docs/Using4.md#source-setup).

With an application named `Game.Client` targeting `net10.0`, this is a complete `Program.cs`.

```csharp
using System;
using SmartPackager;
using SmartPackager.Generated;

[assembly: PackRoot(typeof(Position), "Point")]

var codec = Game_ClientPacks.Point;
var value = new Position { X = 1, Y = -2, Z = 3 };
Span<byte> destination = stackalloc byte[codec.Size(value)];
int written = codec.Pack(value, destination);
Position restored = codec.Unpack(destination[..written]);
Console.WriteLine($"{written} bytes, Z = {restored.Z}");

public struct Position
{
    public float X, Y, Z;
}
```

`Point.FixedSize` is 12. The payload is `0000803F000000C000004040`. To allocate the output use `byte[] bytes = codec.Pack(value)`. When using pooled memory pass the **logical message slice** to `Unpack`. Trailing data is rejected.

The generator computes the vector's field offsets 0, 4 and 8. Its standalone entry points check the span once and access the fields directly. For a variable message the generator also checks whether any two values could share an identity. See [generated entry points](Docs/Using4.md#generated-entry-points) for how this works and how to rebuild an earlier 4.0 development build.

## What ships

- The runtime targets `net10.0`. The generator targets `netstandard2.0` for the Roslyn host. The packages use the .NET 10 SDK.
- `[assembly: PackRoot(typeof(T), "Name")]` publishes a sealed, typed implementation of `WireCodec<T>`. Keep the concrete type with `var` at a hot call site. Use the module named after the assembly with punctuation replaced by underscores and the suffix `Packs`. Referencing an assembly does not select all its roots.
- Supported graphs include scalars, UTF-8 strings, nullable values, writable structs and classes, arrays, rectangular and jagged arrays, and `List<T>`. Shared references and cycles survive a single operation. Unsupported types can declare a [custom format](Docs/Using4.md#custom-codecs).
- A `byte[]` owns its data. A `BorrowedBytes` value is a stack-only view of a validated input slice. Private fields require explicit selection and are accessed with statically generated `UnsafeAccessor` declarations.

## NativeAOT performance

Set `<OptimizationPreference>Speed</OptimizationPreference>` in the **final executable project** when publishing for speed. The SmartPackager library and its NuGet package do not choose this setting for an application. [SP.Measure](SP.Measure/SP.Measure.csproj) uses it for the [NativeAOT measurements](Docs/StaticGeneration.md). See [application setup](Docs/Using4.md#nativeaot-publishing).

## Build and verify

```powershell
dotnet build SmartPackager.sln -c Release
dotnet test SmartPackager.sln -c Release --no-build
dotnet SP.Diagnostics/bin/Release/net10.0/SP.Diagnostics.dll
dotnet SP.Probe/bin/Release/net10.0/SP.Probe.dll ru-RU Docs/fixtures-v4.hex
dotnet publish SP.Probe/SP.Probe.csproj -c Release -r win-x64 -p:PublishAot=true
./SP.Probe/bin/Release/net10.0/win-x64/publish/SP.Probe.exe tr-TR Docs/fixtures-v4.hex
```

The native example requires the Windows x64 NativeAOT build tools. To run the cross-process check in both directions, execute `./SP.Probe/Test-Wire.ps1`. It writes fresh JIT and native fixtures under the build directory, reads them with the other host and compares both builds to the checked-in messages. `SP.Diagnostics` compiles positive and negative consumer projects. `SP.Probe` checks [fixed bytes](Docs/fixtures-v4.hex), bounds, borrowed data, private fields in a separate assembly and warm vector allocations. [SP.WireTests](SP.WireTests) exercises 4.0. The independent `SP.Tests` suite targets the 3.1 reference library.

## Moving from 3.1

4.0 changes the API and wire representation. Use matching schemas on both ends. Retain the old reader for existing 3.x saves. There is no 4.0 compatible-save reader or migration tool. Older Unity players, IL2CPP and .NET Framework are outside this release's tested targets.

The [3.1 source](https://github.com/pnemyakin/SmartPackager/tree/v3.1.0), [published .NET 9 measurements](Docs/Measurements-3.1.md), [3.1 API](Docs/API.md), [compatible mode](Docs/CompatibleMode.md) and [original Word document](Docs/SmartPackager.docx) remain available for reference. `SmartPackager.Legacy` compiles the older sources only for tests and comparisons. The .NET 10 build handles partial stream reads with `ReadExactly` and checks `NonSerializedAttribute` without the obsolete formatter API. The 4.0 runtime project explicitly selects its own sources.

[MIT license](LICENSE.txt)
