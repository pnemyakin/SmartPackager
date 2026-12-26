> **3.1 archive.** For the current release see [SmartPackager 4.0](../README.md) and its [wire format](Format4.md).

# SmartPackager — API Reference

## Contents

- [Packager (static)](#packager)
- [Packager.M&lt;T1, ...&gt; (packer bundle)](#packagerm)
- [Compatible mode API](#compatible-mode-api)
- [CompatibilityReport](#compatibilityreport)
- [IPackagerMethod&lt;T&gt;](#ipackagermethodt)
- [IPackagerMethodGeneric](#ipackagermethodgeneric)
- [StackWriter](#stackwriter)
- [StackReader](#stackreader)
- [StackMeter](#stackmeter)
- [Attributes](#attributes)

---

## Packager

Static factory class. The first call to `GetMethod`, directly or through `Create`, scans the loaded assemblies for packers. SmartPackager caches the resolved packer for each type.

### `Packager.Create<T1[, T2, ..., T100]>()`

Creates a packer bundle for one to 100 types. The types can be unrelated.

```csharp
var single = Packager.Create<PlayerData>();
var multi  = Packager.Create<int, string, float>();
```

Returns an instance of the corresponding `Packager.M<...>` class.

### `Packager.GetMethod<T>()`

Returns the `IPackagerMethod<T>` for a single type. Use this when writing a custom packer that needs to delegate to another type's packer.

```csharp
IPackagerMethod<string> stringPacker = Packager.GetMethod<string>();
```

The first call for a given type triggers discovery and caching. Thread-safe.

### `Packager.IsFixedType<T>()`

Returns `true` if the serialized size of `T` is always the same regardless of the value. For unmanaged types this is always true. For strings, arrays, and collections it is false.

---

## Packager.M

The `Packager.M<...>` classes expose fast packing and unpacking methods for one to 100 values in type-argument order. For compatible packages, use a single-type bundle for each value. The multi-type compatible writer stores only the first value.

The examples below use `M<T>` (single type) but the signatures for multi-type variants follow the same pattern with additional parameters.

### `PackUP(T1 value) → byte[]`

Packs the value into a new byte array and returns it.

```csharp
byte[] bytes = packer.PackUP(player);
```

### `PackUP(byte[] destination, int offset, T1 t1)`

Packs the value into an existing buffer starting at `offset`. The buffer must be large enough; use `CalcNeedSize` first.

```csharp
int size = packer.CalcNeedSize(player);
byte[] buf = new byte[size];
packer.PackUP(buf, 0, player);
```

### `UnPack(byte[] buffer, int offset, out T1 result)`

Unpacks from `buffer` starting at `offset`.

```csharp
packer.UnPack(bytes, 0, out PlayerData player);
```

### `UnPack(Stream source, long offset, out T1 t1)`

Unpacks from a `Stream`. Stream-backed unpacking is useful when you do not want to materialize the full buffer in memory.

```csharp
using var fs = File.OpenRead("save.bin");
packer.UnPack(fs, 0, out PlayerData player);
```

### `CalcNeedSize(T1 value) → int`

Returns the exact number of bytes that `PackUP` will write for the given value. Use this to size a pre-allocated buffer.

```csharp
int size = packer.CalcNeedSize(player);
```

---

## Compatible mode API

Compatible methods are on the same `M<T>` instances alongside the fast methods. All compatible types live in `SmartPackager.Compatible` namespace.

### `PackUP_Compatible(T1 value) → byte[]`

Packs the value with full metadata (header, StringTable, TypeDefs). The payload uses the same binary format as `PackUP`.

```csharp
byte[] bytes = packer.PackUP_Compatible(player);
```

### `PackUP_Compatible(Stream destination, long offset, T1 value)`

Stream-backed version. Writes metadata + payload directly to the stream.

### `UnPack_Compatible(byte[] source, int offset, out T1 result)`

Reads metadata, checks compatibility, then unpacks using the best strategy. Throws `IncompatibleDataException` if the package is incompatible.

```csharp
packer.UnPack_Compatible(bytes, 0, out PlayerData restored);
```

### `UnPack_Compatible(Stream source, long offset, out T1 result)`

Stream-backed compatible unpack.

### `CheckCompatibility(byte[] source, int offset = 0) → CompatibilityReport`

Reads ONLY the metadata — does not touch the payload. Returns a report describing the compatibility status.

```csharp
var report = packer.CheckCompatibility(bytes);
Console.WriteLine(report.Status); // Compatible / CompatibleWithWarnings / Incompatible
```

### `CheckCompatibility(Stream source, long offset = 0) → CompatibilityReport`

Stream-backed compatibility check.

### CompatibilityReport

| Property | Type | Description |
|----------|------|-------------|
| `Status` | `CompatibilityStatus` | `Compatible`, `CompatibleWithWarnings`, `Incompatible` |
| `CanUnpack` | `bool` | `true` unless `Incompatible` |
| `Warnings` | `IReadOnlyList<FieldWarning>` | Non-critical warnings |
| `Errors` | `IReadOnlyList<FieldWarning>` | Critical errors (only when Incompatible) |
| `PayloadOffset` | `int` | Byte offset to the payload data |
| `Schema` | `TypeDefinition[]` | Parsed metadata from the package |

### CompatibilityStatus enum

| Value | Meaning |
|-------|---------|
| `Compatible` | 100% match — FastPath used |
| `CompatibleWithWarnings` | Partial match — FieldByField used |
| `Incompatible` | Cannot unpack |

### WarningReason enum

`FieldAdded`, `FieldRemoved`, `TypeChanged`, `TypeIncompatible`, `PackerMismatch`, `TypeNotFound`, `CriticalFieldUnavailable`.

---

## IPackagerMethod&lt;T&gt;

The interface that every packer — built-in and custom — implements. Inherits from `IPackagerMethodGeneric`.

```csharp
public interface IPackagerMethod<T> : IPackagerMethodGeneric
{
    void PackUP(ref StackWriter writer, T source);
    void UnPack(ref StackReader reader, out T destination);
    void GetSize(ref StackMeter meter, T source);
}
```

| Member | Description |
|---|---|
| `PackUP` | Writes `source` into `writer` at the current position |
| `UnPack` | Reads from `reader` at the current position and writes to `destination` |
| `GetSize` | Accumulates the byte count that `PackUP` would write into `meter` |

---

## IPackagerMethodGeneric

Base interface. Carries the type identity of a packer.

```csharp
public interface IPackagerMethodGeneric
{
    Type TargetType  { get; }
    bool IsFixedSize { get; }
    int  FormatVersion => 0;  // optional: bump when internal format changes
}
```

| Member | Description |
|---|---|
| `TargetType` | The type this packer handles |
| `IsFixedSize` | `true` if every value of this type serializes to the same byte count |
| `FormatVersion` | Version of the packer's binary format. Default 0. Increment when the format changes; used by compatible mode to detect packer mismatches. |

---

## StackWriter

A struct that writes to a buffer or stream. Custom packers receive it by reference.

```csharp
public void Write<T>(T value) where T : unmanaged
```

Writes an unmanaged value at the current position and advances by `sizeof(T)`.

```csharp
public unsafe void Write(IntPtr* pointer, int length)
```

Writes `length` bytes from the memory pointed to by `pointer`.

### Lengths and arrays

The built-in packers use two higher-level conventions that you can follow in custom packers:

- **`writer.WriteLength(int count)`** — writes a 4-byte signed int. By convention, `−1` means null, `≥ 0` means the element count.
- For unmanaged arrays, the raw bytes are written via `Write(IntPtr*, int)`.

---

## StackReader

The read-side counterpart to `StackWriter`.

```csharp
public T Read<T>() where T : unmanaged
```

Reads an unmanaged value from the current position and advances by `sizeof(T)`.

```csharp
public T[] Read<T>(int length) where T : unmanaged
```

Reads `length` elements of type `T` and returns them as `T[]`.

```csharp
public unsafe void Read(IntPtr* point, int length)
```

Copies `length` bytes into the memory at `point`.

---

## StackMeter

Accumulates the total byte count without writing anything. Used in `GetSize` implementations.

```csharp
public void Add<T>() where T : unmanaged
public void Add<T>(long count) where T : unmanaged
```

Adds `sizeof(T)` or `count * sizeof(T)` to the running total.

```csharp
public void AddLength()
```

Adds `sizeof(int)` — the size of a length prefix.

---

## Attributes

### `[NotPack]` (SmartPackager.Automatic)

Targets: field, property.

Excludes the decorated member from automatic pack/unpack. The member is completely ignored as if it did not exist on the type.

```csharp
[NotPack]
public int RuntimeId;
```

### `[SearchPrivateFields]` (SmartPackager.Automatic)

Targets: class, struct.

Instructs the automatic packer to include private and internal instance fields in addition to public ones. Does not affect properties.

```csharp
[SearchPrivateFields]
public class Credentials
{
    private byte[] _hash;
    public  string Username;
}
```

### Compatible mode attributes (SmartPackager.Compatible)

### `[FormerlyNamed("oldName")]`

Targets: field, property. `AllowMultiple`.

Maps an old field name to the current one. During compatible unpack, the library looks for the old name in the metadata.

```csharp
[FormerlyNamed("HP"), FormerlyNamed("HitPoints")]
public float Health;
```

### `[TypeAlias("OldNamespace:OldType")]`

Targets: class, struct. `AllowMultiple`.

Maps an old type full name to the current type. Allows reading data packed under a previous type name.

```csharp
[TypeAlias("MyGame.OldNamespace:PlayerData")]
public class PlayerData { }
```

### `[DefaultWhenMissing(value)]`

Targets: field, property.

Specifies a default value when the field is new (not present in the old data).

```csharp
[DefaultWhenMissing(100.0f)]
public float Mana;
```

### `[CriticalForCompatibility]`

Targets: field, property, class, struct.

If this field/type cannot be deserialized, the entire package is marked Incompatible (not just a warning).

```csharp
[CriticalForCompatibility]
public InventoryData Inventory;
```

### `[TypeConverter(typeof(MyConverter))]`

Targets: field, property. `AllowMultiple`.

The compatibility checker recognizes this attribute. The current field-by-field reader applies only built-in conversions. For a change that requires `ITypeConverter.Convert`, unpack into the original type and migrate the value in application code.
