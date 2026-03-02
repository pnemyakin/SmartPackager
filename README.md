# SmartPackager

SmartPackager is a binary serialization library for .NET. It packs objects, structs, classes, and arrays into compact byte sequences and reconstructs them on the other end. Packers are resolved once on first use then cached, so repeated pack/unpack calls pay no reflection cost.

Targets **netstandard2.1**, compatible with .NET 5 through 9 and Unity 2021+.

Detailed docs: [API reference](Docs/API.md) | [Binary format](Docs/BinaryFormat.md) | [Custom packers](Docs/CustomPackers.md) | [Original Word document](Docs/SmartPackager.docx)

---

## Requirements

- .NET Standard 2.1 or later (.NET 5/6/7/8/9, Unity 2021+)
- C# 8 or later
- The core library uses unsafe code internally; consuming projects do not need `AllowUnsafeBlocks`

---

## Unity and IL2CPP

The automatic packer for classes and structs uses `System.Linq.Expressions` to compile fast typed getter/setter delegates at runtime. This works on Mono and all standard .NET runtimes, but IL2CPP (the Unity ahead-of-time compiler) does not support runtime code generation, so `Expression.Lambda(...).Compile()` throws at runtime.

To work around this, build the library with the `UNITY` preprocessor symbol defined. Under that symbol, the getter/setter compilation path is replaced with plain `FieldInfo.GetValue` / `FieldInfo.SetValue` reflection calls, which IL2CPP can handle. Packing of plain unmanaged structs and all built-in collection types is unaffected; only the automatic packer for classes and managed structs becomes slower.

In the Unity project add `UNITY` to **Player Settings → Other Settings → Scripting Define Symbols**, or pass `-define:UNITY` when building the DLL outside Unity.

Performance impact: field access through `FieldInfo` is roughly 10× slower than the compiled-expression path. For most game data structures packed once per frame or on save/load, this is not significant, but pack-heavy hot paths may need hand-written custom packers to avoid the overhead.

---

## Quick start

Create a packer once and keep the instance. Creating it is the expensive step (reflection happens here); Pack/Unpack calls are fast.

```csharp
// Single type
var packer = Packager.Create<PlayerData>();

byte[] bytes = packer.PackUP(player);
packer.UnPack(bytes, 0, out PlayerData restored);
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

packer.PackUP(42, buffer, 0);
packer.UnPack(buffer, 0, out int value);
```

---

## Supported types

### Unmanaged value types

Any C# unmanaged type — plain structs containing only unmanaged fields (`int`, `float`, `bool`, `Guid`, enum, nested unmanaged structs, etc.) — is handled automatically. The struct is copied as raw memory, which is the fastest possible path.

### Built-in managed and collection types

| Type | Notes |
|---|---|
| `string` | UTF-8 encoded; null-safe |
| `T[]` | Any element type; multi-dimensional arrays up to rank N supported |
| `List<T>` | Null and empty safe |
| `Dictionary<TKey, TValue>` | Null and empty safe |
| `SortedDictionary<TKey, TValue>` | Restored with `Comparer<TKey>.Default` |
| `HashSet<T>` | Null and empty safe |
| `SortedSet<T>` | Sorted order preserved on restore |
| `Queue<T>` | FIFO order preserved |
| `Stack<T>` | Top-of-stack order preserved |
| `Nullable<T>` / `T?` | Any struct `T` |
| `DateTime` | |
| `TimeSpan` | |
| `Uri` | Stored as `OriginalString` |
| `Version` | Stored as `ToString()` |

### Automatic packing for classes and structs

Any type not listed above is handled by the automatic packer. It walks the type via reflection and collects:

- All public instance fields that are not `readonly`, `const`, or backing fields of auto-properties
- All public instance auto-properties that have both a getter and a setter
- Private fields too, when the type is marked `[SearchPrivateFields]`

Each field or property is packed recursively using the same rules, so nested types with any combination of the above are fully supported.

```csharp
public class PlayerData
{
    public int Id;
    public string Name;
    public Vec3 Position;   // unmanaged struct, copied as raw memory
    public float Health;
    public int[] Inventory;
}

var packer = Packager.Create<PlayerData>();
byte[] bytes = packer.PackUP(player);
packer.UnPack(bytes, 0, out PlayerData restored);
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

Tells the automatic packer to include private instance fields in addition to public ones. This does not affect properties.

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

Implement `IPackagerMethod<T>` to control how a specific type is packed. No registration is needed — the class is discovered automatically at startup by scanning all loaded assemblies.

```csharp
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

The 32 B on `Pack int` is the returned `byte[]`. Pass in a pre-allocated buffer and both the array allocation and the infrastructure overhead disappear: 2.26 ns with zero allocations.

The remaining allocations in `Pack PlayerData` with a pre-allocated buffer (584 B) come from encoding the string field inside `PlayerData`, not from the serialization infrastructure itself.

Run the benchmarks:

```
dotnet run -c Release --project SP.Benchmarks -- --job short
```

Benchmark source: [SP.Benchmarks/PackBenchmarks.cs](SP.Benchmarks/PackBenchmarks.cs)

---

## License

See [LICENSE.txt](LICENSE.txt).