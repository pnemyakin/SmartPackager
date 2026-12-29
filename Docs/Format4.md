# SmartPackager wire format 4

A message is a sequence of values described by the selected codec. The root payload has no type name, version byte, length prefix or alignment gap. The application stores or negotiates the schema separately. The [short API](Using4.md#automatic-type-discovery) and an equivalent explicit `[PackRoot]` use the same Fast payload.

## Scalars

| C# type | Bytes | Representation |
| --- | ---: | --- |
| `bool` | 1 | `00` or `01` |
| `byte`, `sbyte` | 1 | All eight bits |
| `char` | 2 | One UTF-16 code unit |
| `short`, `ushort` | 2 | Little endian |
| `int`, `uint` | 4 | Little endian |
| `long`, `ulong` | 8 | Little endian |
| `Half` | 2 | IEEE 754 binary16 bits, little endian |
| `Int128`, `UInt128` | 16 | Little endian |
| `decimal` | 16 | Four little-endian words in `decimal.GetBits` order, including scale and sign |
| `DateTimeOffset` | 10 | Local clock ticks followed by a signed little-endian Int16 offset in minutes |
| `DateOnly` | 4 | Day number |
| `TimeOnly` | 8 | Ticks since midnight |
| `Uri` | 4 + data | Nullable UTF-8 string. A non-null value starts with `A` for absolute or `R` for relative followed by `OriginalString` |
| `Version` | 4 + data | Nullable UTF-8 string from `Version.ToString()` retaining two, three or four components |
| `float`, `double` | 4, 8 | IEEE 754 bits in little endian, including signed zero and NaN payloads |
| `enum` | underlying width | The underlying integer representation |
| `DateTime` | 8 | Ticks. Reads as `DateTimeKind.Unspecified` |
| `TimeSpan` | 8 | Signed tick count |
| `Guid` | 16 | Big-endian field order matching the 32 hexadecimal digits in text |
| `T?` for value types | 1 + value | `00` for absent, `01` followed by `T` for present |
| `string` | 4 + data | Signed little-endian UTF-8 byte count. `-1` means null, zero means empty. Strict encoding without a BOM |
| `BorrowedBytes` | 4 + data | Nonnegative signed 32-bit little-endian byte count followed by the bytes |

Signed integers use two's complement. Strings and borrowed views use value semantics. Invalid Boolean and nullable tags, malformed UTF-8 and unpaired input surrogates fail.

## Structures, collections and identity

Write the [selected members](Using4.md#choosing-members) consecutively. A struct has no object tag. The layout of a CLR struct, padding, native pointer width and the ordering of declarations do not determine the wire representation. A field named `A` of type `byte` followed by `Z` of type `int` uses five bytes even with `Pack = 8`. The generator folds constant-size regions. On little-endian machines it may copy a contiguous numeric array after validating its element type and extent. There is no general raw struct copy.

Both `UnityEngine.Vector3` and `System.Numerics.Vector3` store the three components in X, Y, Z order as little-endian floats. Their type names remain distinct in schemas. Indexers are never fields. A few engine structs have writable properties that describe the same state several ways. The [component rules](../SmartPackager.Schema/Schema.Components.cs) select one set and check its shape. The table shows default Fast sizes without custom codecs.

| Type | Selected members in wire order | Bytes |
| --- | --- | ---: |
| `System.Numerics.Vector2` | `X, Y` | 8 |
| `System.Numerics.Vector4`, `System.Numerics.Quaternion` | `W, X, Y, Z` | 16 |
| `UnityEngine.Quaternion` | `w, x, y, z` | 16 |
| `UnityEngine.Rect`, `UnityEngine.RectInt` | `height, width, x, y` | 16 |
| `UnityEngine.Bounds` | `center, extents` | 24 |
| `UnityEngine.BoundsInt` | `position, size` | 24 |

An [adapter](Using4.md#value-adapters) writes only the target scalar or string. Its type name and version participate in the schema. A change to an adapter or selected fields requires reviewing the baseline and rebuilding matching endpoints. The [constructor policy](Using4.md#explicit-construction-bypass) does not change object tags.

Each automatically encoded class, array and supported reference collection begins with one of these tags.

| Tag | What follows |
| --- | --- |
| `00` | Nothing. The value is null. |
| `01` | A new instance. Assign its next one-based index before reading its children. |
| `02` | A four-byte signed little-endian index of a previously registered compatible instance. |

For a new array write one nonnegative signed 32-bit length per dimension in declaration order. The rank is in the schema. Lower bounds must be zero. Values follow in row-major order with the last index changing fastest. A jagged array recursively encodes each inner array including its tag. A new list uses one count and the elements in enumeration order. A `byte[]` has the same array header, including the identity tag, and owns its decoded bytes.

For example `[a, a]` with `a = new byte[] { 7, 8 }` is encoded as follows.

```text
01 02 00 00 00          new outer array, index 1, two elements
01 02 00 00 00 07 08    new byte array, index 2, two bytes
02 02 00 00 00          reference to index 2
```

An independent message starts with no previously registered instances. When the [generator proves](Using4.md#generated-entry-points) that a back reference is impossible, it omits the map and still writes the same `00` and `01` tags. In this case `02` is invalid. A caller-supplied context can already contain instances and retains reference tracking. The generator supplies these tags for `PackBody<T>`. A raw `PackCodec` owns the whole representation, including any null or reference markers.

### Custom class bodies

For [`PackBody<T>`](Using4.md#class-bodies), only tag `01` is followed by the user-defined contents. A declared `fixedSize` applies to those contents. A filling reader receives an already registered instance. A factory reader reserves an index first and publishes its result when it returns. A reference to a reserved but unfinished index fails. Nested codecs use the same context.

The [inventory example](../Examples/Inventory/InventoryCodec.cs) produces these 15 bytes.

```text
01                       new inventory, index 1
03 00 00 00 42 61 67     UTF-8 name "Bag"
82                       locked (bit 7), two items (bits 0–6)
2A 00 03                 id 42, quantity 3
FF FF 01                 id 65535, quantity 1
```

The `Items` helpers contribute only the last six bytes. They add no count or list tag. Each element keeps its own wire representation. A second occurrence of the inventory in this context is `02 01 00 00 00`.

### Collection rules

A new `Dictionary<K,V>`, `SortedDictionary<K,V>`, `HashSet<T>` or `SortedSet<T>` carries one comparer byte before its signed 32-bit count. Tag 0 selects the corresponding .NET default, 1 selects `StringComparer.Ordinal` and 2 selects `StringComparer.OrdinalIgnoreCase`. Tags 1 and 2 require string keys or elements. Use an ordinal comparer explicitly for culture-independent string ordering. The default ordering for strings follows the local culture. Unknown comparer objects or tags, duplicate keys, null keys and duplicate set entries fail. For a custom comparison policy supply a versioned codec.

Each map entry writes the key and then the value. Sets, maps and queues use enumeration order. The format does not sort an unordered set or dictionary for you. A queue is first-in first-out. A stack is written top first. Reading registers the stack before decoding its entries, buffers them and pushes them in reverse order. A queue and a stack each use one signed 32-bit count. All of these reference collections participate in the message identity map.

`Memory<T>` and `ReadOnlyMemory<T>` write a count followed by the logical slice. The reader allocates independent element storage. A zero-length slice and the default value have the same encoding. References inside the elements still participate in the surrounding graph. The original owner, backing-array identity and unused data outside the slice are omitted.

The reader charges arrays, lists and memory slices by the storage of their elements. A stack additionally pays for its temporary array. Index structures use a conservative allowance. For an entry of storage size `s` bytes, a sorted index costs `s + 64` per element, and a hash index costs `3 * (s + 32)`. A dictionary entry uses the storage of `KeyValuePair<K,V>`. These are local accounting rules. Object headers, user constructors and strings can consume extra memory.

### Groups and union tags

A group concatenates the selected arguments with one shared reference context and one read budget. A tuple uses logical item order, including tuples of more than seven values. An explicitly declared union writes a little-endian unsigned 16-bit case number. Zero denotes null. A positive tag precedes the exact concrete representation, including its ordinary object tag. The concrete instance may be shared with another field. The reader rejects unknown tags and nonzero cases with a null or mismatched body. A constructor-bound object reserves its index before reading its members. An edge back to its unfinished constructor is invalid.

### Optional integer representations

| Attribute | Accepted member | Encoding |
| --- | --- | --- |
| `[PackVarInt]` | `int`, `uint`, `long`, `ulong` and their one-dimensional arrays | Unsigned LEB128 of the original 32 or 64 bits. Negative signed numbers use their two's-complement bits |
| `[PackZigZag]` | `int`, `long` and their one-dimensional arrays | ZigZag then unsigned LEB128. The sequence 0, -1, 1, -2 maps to 0, 1, 2, 3 |
| `[PackRange(min, max)]` | `int` or `long` | Inclusive interval. Little-endian unsigned offset from the minimum in the smallest whole byte width from 1 through 8 |
| `[PackBits]` | `bool[]` | Eight elements per byte, low bit first. Unused high bits of the last byte must be zero |

Each member may select one encoding. Fixed-width integers remain the default. The array header and reference markers are unchanged. The reader rejects noncanonical, overflowed and truncated variable integers, invalid padding and values outside the declared interval. `Size` may return the constant width before a range check. Actual writes and reads enforce that interval.

### Framing

A raw record on a stream has the ordinary payload bytes. Its offset is a signed 64-bit position and its byte length must be known to read it. A frame adds one signed little-endian 32-bit nonnegative payload length before the ordinary payload. The default frame limit is 64 MiB per message, independent of the total file size. The caller can set a lower or higher limit within the supported array size.

See [buffer, stream and pipe examples](Using4.md#streams-and-pipes) and [the separate SPC4 document format](Documents4.md).

## Schema text

`WireCodec<T>.Schema` starts with `SP4/LE/UTF8/ref012 `, the C# type name in Roslyn's fully qualified display form, and an LF. The rest is an ordinally sorted set of distinct type records joined with LF. Each record describes a scalar, a container edge, the members with their exact declaring types and target types, or a custom codec's type, version and fixed size. A `body` record identifies the class, codec, version, construction mode, optional fixed width and ordered child types. Each injected child contributes its own records. A recursive edge names its target. An imported root contributes its published records. No machine paths, runtime hash codes, local root aliases or process cultures are used.

A field rename, a changed nested wire type, an enum name or value change, a compact representation, a new union tag or a changed custom version changes the schema. The separate [build baseline](Verification4.md) can enforce the reviewed version. Ordinary messages carry the bytes alone. Keep `Schema` alongside any application's long-lived format identifier if you need to detect a mismatch. Matching labels cannot verify that two hand-written codecs implement the same representation. Switching from `PackCodec` to `PackBody` changes the contract even when the messages match byte for byte. Update both peers and review their baselines together.

## Bounds

- `Unpack` consumes exactly the supplied span. `WireReader.Take` and `WireWriter.Take` validate lengths before advancing. Check the message envelope separately before passing bytes to an untrusted-input reader.
- Counts and dimensions are signed 32-bit values. The code checks rectangular products and byte sizes before materializing the collection. One message may contain at most `2^24` collection elements in total, `2^20` reference definitions and 128 simultaneously open reference definitions. Back references cannot point forward.
- The default collection backing storage budget is 256 MiB per reader. Pass a smaller or larger local limit to `codec.Unpack(message, maxCollectionBytes)` or the `WireReader` constructor. The reader charges each new collection using its element storage size, even if a custom codec encodes each value in zero bytes. Exceeding the local budget raises `CollectionLimitException`.
- These limits concern the generated grammar. Application constructors, property setters and custom codecs execute user code and must enforce their own resource limits. The stream and file size limits of a higher-level protocol are separate.
- A truncated payload, unknown tag or invalid reference fails with `InvalidDataException`. Checked overflow, invalid UTF-8 and an out-of-range scalar can also raise the corresponding .NET exceptions. Treat a failed read as failure of the complete message.

## Fixtures

[fixtures-v4.hex](fixtures-v4.hex) contains one uppercase hexadecimal message per line. [SP.Probe](../SP.Probe/Program.cs) is the executable definition of the data. In order the 18 cases are Int32, vector, one-byte custom color, null text, empty text, Unicode text, player, chunk, nullable array, jagged array, imported private base and derived fields, private struct, imported generic box, cyclic graph, GUID, empty rectangular array, nested custom value and owned byte array. A process creates a missing fixture file. If the file exists it decodes that file, checks values and compares all locally generated bytes.

[Additional features](fixtures-features-v4.hex) cover a cyclic dictionary, an evolving document, a polymorphic chest, scalar and memory formats, compact numbers, both group formats and a framed message.

[Automatic discovery](fixtures-discovery-v4.hex) adds a `System.Numerics.Vector3`, an adapter published by a model DLL, a UTF-8 string adapter and a cyclic class with explicit constructor bypass. The values are defined in [Discovery.cs](../SP.Probe/Discovery.cs).

[Usage](Using4.md) · [.NET 10 measurements](ReleaseMeasurements.md) · [Overview](../README.md)
