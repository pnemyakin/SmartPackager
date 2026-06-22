# SmartPackager — Binary Format

This document describes the on-wire layout produced and consumed by each built-in packer. All values are written in the native byte order of the host (little-endian on x86/x64).

There are **two format modes**:

- **Fast format** — no header, no metadata. The caller must know the exact type layout. Used by `PackUP` / `UnPack`.
- **Compatible format** — self-describing with a header, StringTable, and TypeDefs before the payload. Used by `PackUP_Compatible` / `UnPack_Compatible`.

---

## Fast format (original)

There is no file header, version marker, or type tag — the caller is responsible for knowing which types are in a given buffer and in what order.

---

## Conventions

**Length prefix** — a signed 32-bit integer (`int`, 4 bytes) that precedes variable-length data.

- `−1` means the value is `null`.
- `0` means the collection or string is empty but not null.
- Any positive value is the element or character count.

**Fixed vs variable size** — packers where `IsFixedSize = true` always write the same number of bytes regardless of the value. Packers where `IsFixedSize = false` write a variable amount and must use `GetSize` / `CalcNeedSize` before packing into a pre-allocated buffer.

---

## Primitive and unmanaged value types

Any C# unmanaged type (`int`, `float`, `bool`, `Guid`, plain structs, etc.) is written as its raw in-memory representation using `sizeof(T)` bytes.

```
[ sizeof(T) bytes — raw memory copy ]
```

`IsFixedSize = true`.

Examples:

| Type | Size | Notes |
|---|---|---|
| `bool` | 1 byte | `0x00` = false, `0x01` = true |
| `byte` | 1 byte | |
| `int` | 4 bytes | |
| `long` | 8 bytes | |
| `float` | 4 bytes | IEEE 754 |
| `double` | 8 bytes | IEEE 754 |
| `Guid` | 16 bytes | |
| unmanaged struct | `sizeof(T)` bytes | all fields as raw memory |

---

## string

```
[ int length (4 bytes) ]
[ char[] — length × 2 bytes (UTF-16) ]
```

Null: `length = −1`, no character data follows.  
Empty string: `length = 0`, no character data follows.

`char` is a 2-byte UTF-16 code unit. A 30-character string occupies `4 + 30 × 2 = 64` bytes.

`IsFixedSize = false`.

---

## DateTime

```
[ long Ticks (8 bytes) ]
```

Stored as `DateTime.Ticks`. `Kind` is not preserved — restored `DateTime` has `Kind = Unspecified`.

`IsFixedSize = true`.

---

## TimeSpan

```
[ long Ticks (8 bytes) ]
```

Stored as `TimeSpan.Ticks`.

`IsFixedSize = true`.

---

## T[] (one-dimensional array)

```
[ int count (4 bytes) ]
[ element × count ]
```

Null: `count = −1`, no element data follows.  
Empty array: `count = 0`, no element data follows.

For unmanaged element types the elements are written as a single raw memory block (`count × sizeof(T)` bytes). For managed element types each element is packed recursively.

`IsFixedSize = false`.

### Multi-dimensional arrays (rank ≥ 2)

```
[ int rank (4 bytes) ]
[ int length_dim0 (4 bytes) ]
[ int length_dim1 (4 bytes) ]
...
[ int length_dimN (4 bytes) ]
[ element × total_count ]
```

Elements are written in row-major order (last index varies fastest, matching C# `Array.GetValue` order).

---

## Nullable&lt;T&gt; / T?

```
[ byte hasValue (1 byte) ]   — 0x00 = null, 0x01 = has value
[ T value ]                  — present only when hasValue = 1
```

`IsFixedSize = false` (even if `T` is fixed-size, the flag adds 1 byte).

---

## List&lt;T&gt;

```
[ int count (4 bytes) ]
[ T element × count ]
```

Null: `count = −1`.

`IsFixedSize = false`.

---

## Dictionary&lt;TKey, TValue&gt;

```
[ int count (4 bytes) ]
[ TKey key, TValue value ] × count
```

Null: `count = −1`. Iteration order is not guaranteed; on restore a new dictionary is populated in read order.

`IsFixedSize = false`.

---

## SortedDictionary&lt;TKey, TValue&gt;

Same layout as `Dictionary<TKey, TValue>`. Restored with `Comparer<TKey>.Default`; the restored object will iterate keys in sorted order regardless of the order they were written.

`IsFixedSize = false`.

---

## HashSet&lt;T&gt;

```
[ int count (4 bytes) ]
[ T element × count ]
```

Null: `count = −1`. Element order on restore follows insertion order in the new set.

`IsFixedSize = false`.

---

## SortedSet&lt;T&gt;

Same layout as `HashSet<T>`. Restored with `Comparer<T>.Default`; the restored set iterates in sorted order.

`IsFixedSize = false`.

---

## Queue&lt;T&gt;

```
[ int count (4 bytes) ]
[ T element × count ]
```

Elements are written front-to-back (dequeue order). On restore, elements are enqueued in the same order, so `Dequeue()` returns the same sequence.

`IsFixedSize = false`.

---

## Stack&lt;T&gt;

```
[ int count (4 bytes) ]
[ T element × count ]
```

Elements are written top-to-bottom (pop order). On restore, elements are pushed in reverse read order so that `Pop()` returns the same sequence.

`IsFixedSize = false`.

---

## Uri

```
[ int length (4 bytes) ]
[ char[] — length × 2 bytes (UTF-16) ]
```

Stored as `Uri.OriginalString`. Restored with `new Uri(s, UriKind.RelativeOrAbsolute)`.  
Null: `length = −1`.

`IsFixedSize = false`.

---

## Version

```
[ int length (4 bytes) ]
[ char[] — length × 2 bytes (UTF-16) ]
```

Stored as `version.ToString()`, e.g. `"1.2.3.4"`. Restored with `Version.Parse(s)`.  
Null: `length = −1`.

`IsFixedSize = false`.

---

## Automatic packer for classes and structs

There is no separate envelope around class fields. Each field or property is written one after the other in the order the packer discovered them (public instance fields first, then public instance auto-properties, in the order `Type.GetFields` / `Type.GetProperties` returns them).

```
[ field_0 ]
[ field_1 ]
...
[ field_N ]
```

The packer for a class does not write any null marker for the class instance itself. Null class references are currently not supported by the automatic packer; pass a default-constructed instance if this matters. Nested types follow their own format recursively.

`IsFixedSize = true` only if every discovered field has `IsFixedSize = true`.

---

## Compatible format

Used by `PackUP_Compatible` / `UnPack_Compatible`. A self-describing envelope that wraps the fast-format payload with a header, StringTable, and TypeDefs.

### Package layout

```
┌──────────────────────────────────────────────────┐
│ HEADER (16 bytes)                                │
│   [4] Signature: "SPMC" (0x434D5053)             │
│   [4] Format version: 1                          │
│   [4] Offset to StringTable                      │
│   [4] Offset to Payload                          │
├──────────────────────────────────────────────────┤
│ STRING TABLE                                     │
│   [4] String count                               │
│   For each: [4] byte length [N] UTF-8 bytes      │
├──────────────────────────────────────────────────┤
│ TYPE DEFINITIONS                                 │
│   [4] Type count                                 │
│   For each type:                                 │
│     [4] Name index (into StringTable)            │
│     [4] Structure version (FNV-1a hash)          │
│     [4] Field count                              │
│     [1] IsReferenceType flag                     │
│     [4] Payload offset (relative to payload start)│
│     [4] Total size in bytes                      │
│     For each field:                              │
│       [4] Name index                             │
│       [4] Type name index                        │
│       [4] Packer class name index (-1 = default) │
│       [4] Packer format version                  │
│       [4] Byte offset in type                    │
│       [4] Byte size                              │
│       [1] Flags:                                 │
│           bit0: IsFixedSize                      │
│           bit1: IsValueType                      │
│           bit2: IsNullable                       │
│           bit3: IsCritical                       │
├──────────────────────────────────────────────────┤
│ PAYLOAD                                          │
│   Same binary data as the fast format            │
└──────────────────────────────────────────────────┘
```

### How payload offsets work

Each `TypeDefinition` has a `PayloadOffset` — the byte offset from the start of the Payload section to the start of that type's data. For a reference type, bytes 0–7 are the RefPoint marker; actual field data starts at offset 8.

Field `ByteOffset` values are relative to the start of their owning type's data. To read a specific field: `absoluteOffset = payloadOffset + typeDef.PayloadOffset + field.ByteOffset`.

### StringTable

All type names, field names, and packer class names are stored once in a deduplicated StringTable as UTF-8 strings. The format stores indices into this table, not hashes — making the package self-documenting and immune to hash collisions.

### Structure version

A 32-bit FNV-1a hash of `(fieldName + fieldTypeName)` for all fields in alphabetical order. The compatibility checker compares this hash: if it matches, the type is 100% compatible and the FastPath is used without reading the full TypeDef details.
