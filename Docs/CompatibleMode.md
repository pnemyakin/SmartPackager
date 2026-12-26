> **3.1 archive.** For the current release see [SmartPackager 4.0](../README.md) and its [wire format](Format4.md).

# SmartPackager — Backward-Compatible Mode

## Overview

The compatible mode extends SmartPackager with self-describing binary packages that survive schema evolution — ideal for save games, configuration snapshots, and any long-lived persisted data.

**Fast path is untouched** — existing `PackUP`/`UnPack` methods work exactly as before with zero performance impact. Compatible methods are separate entry points: `PackUP_Compatible`, `UnPack_Compatible`, `CheckCompatibility`.

---

## Quick start

```csharp
using SmartPackager;
using SmartPackager.Compatible;

var packer = Packager.Create<PlayerData>();

// ── WRITE: pack with metadata ──────────────────────
var player = new PlayerData { Name = "Alex", Level = 5, Health = 100.0f };
byte[] bytes = packer.PackUP_Compatible(player);
File.WriteAllBytes("save.bin", bytes);

// ── CHECK: inspect compatibility without unpacking ──
var report = packer.CheckCompatibility(bytes);
Console.WriteLine(report.Status);  // Compatible / CompatibleWithWarnings / Incompatible
foreach (var w in report.Warnings)
    Console.WriteLine($"  - {w.FieldName}: {w.Description}");

// ── READ: unpack (auto-selects best strategy) ─────
packer.UnPack_Compatible(bytes, 0, out PlayerData restored);
```

---

## How it works

### Three strategies at read time

```
┌─────────────────────────────────────────┐
│  1. Read header + metadata              │
│  2. Compare old schema vs current type   │
│  3. Choose strategy:                     │
│                                          │
│  ▸ 100% match  → Strategy 1 (FastPath)  │
│    Same as existing fast UnPack          │
│                                          │
│  ▸ Partial match → Strategy 2 (FieldByField)│
│    Reads field-by-field using metadata   │
│    Skips removed fields, defaults new ones│
│                                          │
│  ▸ Critical mismatch → IncompatibleDataException │
└─────────────────────────────────────────┘
```

### Package format

```
┌────────────────────────────────────────────────────┐
│ HEADER (16 bytes)                                  │
│   [4] "SPMC" signature                             │
│   [4] format version (1)                           │
│   [4] offset to StringTable                        │
│   [4] offset to Payload                            │
├────────────────────────────────────────────────────┤
│ STRING TABLE (all field & type names, UTF-8)       │
│   [4] count                                        │
│   for each: [4] byteLength [N] UTF-8 bytes         │
├────────────────────────────────────────────────────┤
│ TYPE DEFINITIONS (one per type in the package)     │
│   [4] count                                        │
│   for each type:                                   │
│     [4] type name index                            │
│     [4] structure version (hash of fields)         │
│     [4] field count                                │
│     [1] isReferenceType                            │
│     [4] payload offset                             │
│     [4] total size                                 │
│     for each field:                                │
│       [4] name index                               │
│       [4] type name index                          │
│       [4] packer class name index (-1 = default)   │
│       [4] packer format version                    │
│       [4] byte offset                              │
│       [4] byte size                                │
│       [1] flags (IsFixed, IsValueType, etc.)       │
├────────────────────────────────────────────────────┤
│ PAYLOAD — same binary data as fast PackUP          │
└────────────────────────────────────────────────────┘
```

The metadata is **self-documenting** — field names, type names, and packer class names are stored as real UTF-8 strings (not hashes). You can dump a package to see its structure without access to the original source code.

---

## Schema evolution scenarios

### Adding a field

```csharp
// v1
class Player { public string Name; public int Level; }

// v2 — added Mana
class Player { public string Name; public int Level; public float Mana; }
```

v1 data read by v2: `Mana` gets `default(float) = 0` or a custom value via `[DefaultWhenMissing]`.  
Status: `CompatibleWithWarnings` — warning: "Field 'Mana' is new".

### Removing a field

```csharp
// v1
class Player { public string Name; public int Level; public float HP; }

// v2 — removed HP
class Player { public string Name; public int Level; }
```

v1 data read by v2: `HP` bytes are skipped using the size recorded in metadata.  
Status: `CompatibleWithWarnings` — warning: "Field 'HP' no longer exists".

### Renaming a field

```csharp
// v1
class Player { public float HP; }

// v2 — renamed HP → Health
class Player { [FormerlyNamed("HP")] public float Health; }
```

v1 data read by v2: `HP` bytes are read into `Health` because `[FormerlyNamed]` maps the old name.  
Status: `Compatible` (if only names changed).

### Changing a field type

```csharp
// v1: int Level
// v2: long Level
```

v1 data read by v2: `int` value is auto-converted to `long`.  
Supported safe conversions: `byte→int`, `int→long`, `float→double`, etc.  
Lossy conversions (e.g., `long→int`) work but generate a warning.

### Renaming a type or moving namespace

```csharp
// v1: namespace OldGame { class Player { ... } }
// v2: namespace NewGame { 
[TypeAlias("OldGame:Player")]
class Player { ... }
```

### Critical data dependency

```csharp
class Player
{
    public string Name;
    [CriticalForCompatibility]
    public InventoryData Inventory;  // without this, data is INVALID
}
```

If `Inventory` cannot be read, the package is `Incompatible` — not just a warning.

---

## Attributes reference

All in `SmartPackager.Compatible` namespace.

| Attribute | Target | Purpose |
|-----------|--------|---------|
| `[FormerlyNamed("oldName")]` | field, property | Maps old field name to current field. `AllowMultiple`. |
| `[TypeAlias("OldNamespace:OldType")]` | class, struct | Maps old type full name to current type. `AllowMultiple`. |
| `[DefaultWhenMissing(value)]` | field, property | Default value when field is new (not in old data). |
| `[CriticalForCompatibility]` | field, property, class, struct | If this field/type can't be read, the entire package is Incompatible. |
| `[TypeConverter(typeof(MyConverter))]` | field, property | The compatibility checker recognizes the attribute. The current reader applies only built-in conversions. For a custom conversion, unpack the original type and migrate the value in application code. |

---

## API: compatibility methods

### `PackUP_Compatible(T value) → byte[]`

Packs the value with full metadata. Slower than `PackUP` because it builds a schema (type names, field offsets, sizes) and writes a StringTable + TypeDefs header.

### `PackUP_Compatible(Stream destination, long offset, T value)`

Writes metadata + payload directly to a stream.

### `UnPack_Compatible(byte[] source, int offset, out T result)`

Reads metadata, checks compatibility, then unpacks using the best strategy. Throws `IncompatibleDataException` if the package is incompatible.

### `UnPack_Compatible(Stream source, long offset, out T result)`

Stream-backed version. Reads payload into a buffer for the FieldByField strategy.

### `CheckCompatibility(byte[] source, int offset = 0) → CompatibilityReport`

Reads ONLY the metadata, compares with the current type, returns a report. Does NOT read the payload. Fast (~3 µs for typical types).

### `CheckCompatibility(Stream source, long offset = 0) → CompatibilityReport`

Stream-backed compatibility check.

### `CompatibilityReport`

| Property | Description |
|----------|-------------|
| `Status` | `Compatible`, `CompatibleWithWarnings`, or `Incompatible` |
| `CanUnpack` | `true` for Compatible and CompatibleWithWarnings |
| `Warnings` | List of `FieldWarning` for added/removed/changed fields |
| `Errors` | List of `FieldWarning` for critical failures (only when Incompatible) |
| `PayloadOffset` | Byte offset to the payload data |
| `Schema` | Parsed `TypeDefinition[]` from the package metadata |

---

## Custom packers and FormatVersion

If your custom packer changes its internal binary format between versions, increment `FormatVersion`:

```csharp
public class PackMyType : IPackagerMethod<MyType>
{
    public int FormatVersion => 2;  // was 1, format changed — bump it

    // ...
}
```

When the metadata reader sees a `FormatVersion` mismatch for a field, it reports `PackerMismatch`. If the field is `[CriticalForCompatibility]`, the package becomes Incompatible. Otherwise, the field is skipped (set to default).

---

## Performance

Benchmarks on .NET 9, x64 (short run, 1 warmup + 2 iterations):

| Operation | Fast | Compatible | Overhead |
|-----------|------|------------|----------|
| Pack int | 6.8 ns | 1,679 ns | ×247 |
| Unpack int | 3.5 ns | 746 ns | ×213 |
| Pack int[1000] | 242 ns | 1,585 ns | ×6.5 |
| Unpack PlayerData | 208 ns | 3,930 ns | ×19 |

The overhead is concentrated in **metadata reading** (StringTable + TypeDefs parsing), which happens **once per package**, not per object. For save games with hundreds of objects in one package, the amortized overhead approaches zero. Packing small individual values (like single ints) in compatible mode is not recommended — use the fast path instead.

---

## Limitations (current version)

- Multi-type bundles (`M<T1,T2,T3>`) pack only the first type in compatible mode. Pack each type separately.
- FieldByField strategy relies on reflection for UnPack delegates (cached after first use). For extreme hot paths, consider hand-written migration code.
- Stream-based compatible unpack reads the full payload into memory for FieldByField strategy.
