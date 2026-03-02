# SmartPackager — API Reference

## Contents

- [Packager (static)](#packager)
- [Packager.M&lt;T1, ...&gt; (packer bundle)](#packagerm)
- [IPackagerMethod&lt;T&gt;](#ipackagermethodt)
- [IPackagerMethodGeneric](#ipackagermethodgeneric)
- [StackWriter](#stackwriter)
- [StackReader](#stackreader)
- [StackMeter](#stackmeter)
- [Attributes](#attributes)

---

## Packager

Static factory class. All expensive work (reflection, code generation) happens during `Create` or `GetMethod`. Keep the returned instances and reuse them.

### `Packager.Create<T1[, T2, ..., T15]>()`

Creates a packer bundle for one to fifteen types. The types do not need to be related.

```csharp
var single = Packager.Create<PlayerData>();
var multi  = Packager.Create<int, string, float>();
```

Returns a `Packager.M<T1>` or `Packager.M<T1, T2>` (etc.) value struct.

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

`Packager.M<T1>`, `Packager.M<T1, T2>`, ... up to `Packager.M<T1, ..., T15>` are value structs returned by `Packager.Create`. Each variant exposes the same methods, overloaded for the number of types.

The examples below use `M<T>` (single type) but the signatures for multi-type variants follow the same pattern with additional parameters.

### `PackUP(T1 value) → byte[]`

Packs the value into a new byte array and returns it.

```csharp
byte[] bytes = packer.PackUP(player);
```

### `PackUP(T1 value, byte[] buffer, int offset)`

Packs the value into an existing buffer starting at `offset`. The buffer must be large enough; use `CalcNeedSize` first.

```csharp
int size = packer.CalcNeedSize(player);
byte[] buf = new byte[size];
packer.PackUP(player, buf, 0);
```

### `UnPack(byte[] buffer, int offset, out T1 result)`

Unpacks from `buffer` starting at `offset`.

```csharp
packer.UnPack(bytes, 0, out PlayerData player);
```

### `UnPack(Stream stream, int offset, out T1 result)`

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
}
```

| Member | Description |
|---|---|
| `TargetType` | The type this packer handles |
| `IsFixedSize` | `true` if every value of this type serializes to the same byte count |

---

## StackWriter

A `ref struct` that writes into either a `byte[]` or a `Stream` without boxing. Obtained internally; you interact with it only when writing a custom packer.

```csharp
public void Write<T>(T value) where T : unmanaged
```

Writes an unmanaged value at the current position and advances by `sizeof(T)`.

```csharp
public unsafe void Write(IntPtr* pointer, int length)
```

Writes `length` bytes from the memory pointed to by `pointer`.

### WriteLength / WriteReferenceOrNull helpers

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
public T Read<T>(int count) where T : unmanaged
```

Reads `count` elements of type `T` and returns them as `T[]`.

```csharp
public unsafe void ReadUnsafeArray(IntPtr* destination, int length)
```

Copies `length` bytes into the memory at `destination`.

---

## StackMeter

Accumulates the total byte count without writing anything. Used in `GetSize` implementations.

```csharp
public void Add<T>(int count = 1) where T : unmanaged
```

Adds `count * sizeof(T)` to the running total.

```csharp
public void AddLength()
```

Adds `sizeof(int)` — the size of a length prefix.

---

## Attributes

All attributes live in the `SmartPackager.Automatic` namespace.

### `[NotPack]`

Targets: field, property.

Excludes the decorated member from automatic pack/unpack. The member is completely ignored as if it did not exist on the type.

```csharp
[NotPack]
public int RuntimeId;
```

### `[SearchPrivateFields]`

Targets: class, struct.

Instructs the automatic packer to include private and internal instance fields in addition to public ones. Does not affect properties; only fields are searched by this flag.

```csharp
[SearchPrivateFields]
public class Credentials
{
    private byte[] _hash;
    public  string Username;
}
```
