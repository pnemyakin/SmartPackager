# SmartPackager

[SmartPackager 4.0 development specification](Docs/SmartPackager-4.md) · [Stable 3.1.0 source](https://github.com/pnemyakin/SmartPackager/tree/v3.1.0)

SmartPackager is a binary serialization library for .NET. It packs objects, structs, classes, and arrays into byte sequences and reconstructs them on the other end. SmartPackager resolves and caches packing methods on first use.

The library targets **netstandard2.1**. The project builds an x64 assembly by default.

Save games and other long-lived data can include schema metadata for migration. See [backward-compatible mode](Docs/CompatibleMode.md).

Detailed docs: [API reference](Docs/API.md) | [Binary format](Docs/BinaryFormat.md) | [Custom packers](Docs/CustomPackers.md) | [Compatible mode](Docs/CompatibleMode.md) | [Original Word document](Docs/SmartPackager.docx)

---

## Requirements

- A runtime that supports .NET Standard 2.1 and the target architecture of the DLL.
- To build from source, use a compiler that supports C# 12 collection expressions. The project sets `LangVersion` to `latest`.
- The library enables unsafe code internally. Consumers can use its public packing APIs with their default compiler settings.

---

## Unity and IL2CPP

By default, the automatic packer compiles getter and setter delegates for members of classes and managed structs. For IL2CPP, define `UNITY` when compiling SmartPackager. This switches each member access to reflection through `FieldInfo` or `PropertyInfo`.

When compiling the source inside Unity, add `UNITY` to **Player Settings → Other Settings → Scripting Define Symbols**. When importing a prebuilt DLL, build that DLL with `UNITY` defined and the target architecture set for your player.

---

## Quick start

Reuse a packer when reading and writing the same type or sequence of types.

```csharp
using SmartPackager;

var packer = Packager.Create<string>();
byte[] bytes = packer.PackUP("hello");
packer.UnPack(bytes, 0, out string restored);
```

Multiple types packed into one buffer:

```csharp
var packer = Packager.Create<int, string, float>();

byte[] bytes = packer.PackUP(42, "hello", 3.14f);
packer.UnPack(bytes, 0, out int i, out string s, out float f);
```

Writing into a pre-allocated buffer (eliminates the output array allocation):

```csharp
var packer = Packager.Create<int>();

int needed = packer.CalcNeedSize(42);
byte[] buffer = new byte[needed];

packer.PackUP(buffer, 0, 42);
packer.UnPack(buffer, 0, out int value);
```

---

## Supported types

### Unmanaged value types

The default packer copies primitives and enums as raw memory. It also copies a non-generic struct when every field recursively meets the same rules or is a pointer. Examples include `int`, `float`, and `Guid`. A registered packer for a type takes precedence.

### Built-in managed and collection types

| Type | Notes |
|---|---|
| `string` | A 32-bit count followed by UTF-16 code units (2 bytes each). A count of `-1` represents `null`. |
| Arrays | One-dimensional `T[]` and rectangular arrays of ranks 2 through 10, with a supported element type. |
| `List<T>` | Null and empty safe |
| `Dictionary<TKey, TValue>` | Restored with `EqualityComparer<TKey>.Default` |
| `SortedDictionary<TKey, TValue>` | Restored with `Comparer<TKey>.Default` |
| `HashSet<T>` | Restored with `EqualityComparer<T>.Default` |
| `SortedSet<T>` | Restored with `Comparer<T>.Default` |
| `Queue<T>` | FIFO order preserved |
| `Stack<T>` | Top-of-stack order preserved |
| `Nullable<T>` / `T?` | Any struct `T` |
| `DateTime` | Stored as ticks and restored with `DateTimeKind.Unspecified` |
| `TimeSpan` | Stored as ticks |
| `Uri` | Stored as `OriginalString` |
| `Version` | Stored as `ToString()` |

### Automatic packing for classes and structs

For a class or managed struct without a registered packer, SmartPackager discovers the following instance members on first use.

- Public writable fields, plus non-public fields when the type has `[SearchPrivateFields]`. It skips constants, read-only fields, auto-property backing fields, and fields marked `[NonSerialized]` or `[NotPack]`.
- Writable properties with a public getter, including properties with hand-written accessors. Use `[NotPack]` to exclude a property or indexer.

The type needs at least one eligible member. Classes also need a public parameterless constructor. SmartPackager resolves a packer for each member type.

```csharp
using SmartPackager;

var player = new PlayerData { Id = 42, Name = "Alex", Inventory = new[] { 7, 12 } };
var packer = Packager.Create<PlayerData>();
byte[] bytes = packer.PackUP(player);
packer.UnPack(bytes, 0, out PlayerData restored);

public class PlayerData
{
    public int Id;
    public string Name = "";
    public int[] Inventory = System.Array.Empty<int>();
}
```

---

## Attributes

### `[NotPack]`

Excludes a field or property from automatic packing.

```csharp
using SmartPackager.Automatic;

public class Entity
{
    public int Id;

    [NotPack]
    public int RuntimeCacheSlot;   // not written to the buffer
}
```

### `[SearchPrivateFields]`

Includes non-public instance fields in the automatic packer's search. Properties still require a public getter.

```csharp
using SmartPackager.Automatic;

[SearchPrivateFields]
public class SecretStore
{
    private int _secret;
    public  int Public;
}
```

---

## Custom packers

Implement `IPackagerMethod<T>` to control how a specific type is packed. On the first packer lookup, SmartPackager scans the assemblies loaded in the current application domain. If an assembly containing a custom packer loads later, call `PackMethods.SetupAgainPackMethods()` before creating the packer.

```csharp
using System;
using System.Drawing;
using SmartPackager;
using SmartPackager.ByteStack;

public class PackColor : IPackagerMethod<Color>
{
    public Type TargetType  => typeof(Color);
    public bool IsFixedSize => true;   // always 4 bytes

    public void GetSize(ref StackMeter meter, Color source)
        => meter.Add<int>(1);   // 4 bytes

    public void PackUP(ref StackWriter writer, Color source)
        => writer.Write(source.ToArgb());

    public void UnPack(ref StackReader reader, out Color destination)
        => destination = Color.FromArgb(reader.Read<int>());
}
```

See [Docs/CustomPackers.md](Docs/CustomPackers.md) for the full guide, including open generic packers.

---

## Backward-compatible mode

Use `Packager.Create<T>()` for compatible packages. The multi-type `PackUP_Compatible` overloads write only their first argument. To persist several values in one compatible package, put them in a single class.

Each package contains type names, member names and byte offsets. `UnPack_Compatible` checks the stored schema and uses the reported status to read the payload.

- **Compatible** uses the ordinary unpacker after the schema check.
- **CompatibleWithWarnings** reads matching members individually and applies supported migrations.
- **Incompatible** raises `IncompatibleDataException`.

```csharp
using System;
using SmartPackager;

var packer = Packager.Create<PlayerData>();

// Pack with metadata
byte[] bytes = packer.PackUP_Compatible(player);

// Inspect the schema before reading the payload
var report = packer.CheckCompatibility(bytes);
Console.WriteLine(report.Status);  // Compatible / CompatibleWithWarnings / Incompatible

// Unpack (auto-strategy)
packer.UnPack_Compatible(bytes, 0, out PlayerData restored);
```

`[FormerlyNamed]` and `[TypeAlias]` let the schema checker match old names. `[DefaultWhenMissing]` supplies a value for a missing member, and `[CriticalForCompatibility]` identifies required data. The checker recognizes `[TypeConverter]`. Field-by-field unpacking currently applies only built-in type conversions.

See [Docs/CompatibleMode.md](Docs/CompatibleMode.md) for the full guide.

---

## Performance

Benchmarks run on .NET 9.0, Intel Xeon w5-2455X, BenchmarkDotNet 0.14.0, Release build.

| Operation | Mean | Allocated |
|---|---:|---:|
| Pack `int` | 6.06 ns | 32 B |
| Pack `string` (~30 chars) | 21.1 ns | 176 B |
| Pack `int[1000]` | 250 ns | 4 952 B |
| Pack `PlayerData` | 248 ns | 1 328 B |
| Pack `WorldChunk` (16×16 heightmap + float[256]) | 391 ns | 3 160 B |
| Pack `M<int, string, float>` | 19.8 ns | 88 B |
| Unpack `int` | 3.50 ns | — |
| Unpack `string` (~30 chars) | 25.0 ns | 168 B |
| Unpack `int[1000]` | 505 ns | 8 504 B |
| Unpack `PlayerData` | 214 ns | 1 136 B |
| Unpack `WorldChunk` | 360 ns | 3 824 B |
| Roundtrip `int` (pack + unpack) | 11.0 ns | 32 B |
| Pack `int`, pre-allocated buffer | **2.26 ns** | **—** |
| Unpack `int`, pre-allocated buffer | **3.01 ns** | **—** |
| Pack `PlayerData`, pre-allocated buffer | 169 ns | 584 B |
| Unpack `PlayerData`, pre-allocated buffer | 217 ns | 1 136 B |

**Compatible mode**

| Operation | Mean | Allocated |
|---|---:|---:|
| Pack `int` + metadata | 1,679 ns | 3 346 B |
| Unpack `int` + metadata check | 746 ns | 576 B |
| Pack `int[1000]` + metadata | 1,585 ns | 12 848 B |
| Unpack `PlayerData` compatible (100% match, FastPath) | 3,930 ns | 3.82 KB |

Packing an `int` into an existing buffer avoids allocating the output array. Packing `PlayerData` into an existing buffer still allocates a character array for the string field and storage for tracking object references.

Run the benchmarks:

```
dotnet run -c Release --project SP.Benchmarks -- --job short
```

Benchmark source for [ordinary packing](SP.Benchmarks/PackBenchmarks.cs) and [compatible mode](SP.Benchmarks/PackBenchmarks_Compatible.cs).

---

## License

See [LICENSE.txt](LICENSE.txt).