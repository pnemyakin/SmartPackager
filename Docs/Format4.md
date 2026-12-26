# SmartPackager wire format 4

A message is a sequence of values described by the selected codec. The root payload has no type name, version byte, length prefix or alignment gap. The application stores or negotiates the schema separately. `[PackRoot]` names the entry point in C#.

## Scalars

| C# type | Bytes | Representation |
| --- | ---: | --- |
| `bool` | 1 | `00` or `01` |
| `byte`, `sbyte` | 1 | All eight bits |
| `char` | 2 | One UTF-16 code unit |
| `short`, `ushort` | 2 | Little endian |
| `int`, `uint` | 4 | Little endian |
| `long`, `ulong` | 8 | Little endian |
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

Each class instance, array and `List<T>` begins with one of these tags.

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

An independent message starts with no previously registered instances. When the [generator proves](Using4.md#generated-entry-points) that a back reference is impossible, it omits the map and still writes the same `00` and `01` tags. In this case `02` is invalid. A caller-supplied context can already contain instances and retains reference tracking. A custom codec takes responsibility for its own representation, including any null or reference markers.

## Schema text

`WireCodec<T>.Schema` starts with `SP4/LE/UTF8/ref012 `, the C# type name in Roslyn's fully qualified display form, and an LF. The rest is an ordinally sorted set of distinct type records joined with LF. Each record describes a scalar, a container edge, the members with their exact declaring types and target types, or a custom codec's type, version and fixed size. A recursive edge names its target. An imported root contributes its published records. No machine paths, runtime hash codes, local root aliases or process cultures are used.

A field rename, a changed nested wire type or a changed custom version changes the schema. Ordinary messages carry the bytes alone. Keep `Schema` alongside any application's long-lived format identifier if you need to detect a mismatch. Matching labels cannot verify that two hand-written codecs implement the same representation.

## Bounds

- `Unpack` consumes exactly the supplied span. `WireReader.Take` and `WireWriter.Take` validate lengths before advancing. Check the message envelope separately before passing bytes to an untrusted-input reader.
- Counts and dimensions are signed 32-bit values. The code checks rectangular products and byte sizes before materializing the collection. One message may contain at most `2^24` collection elements in total, `2^20` reference definitions and 128 simultaneously open reference definitions. Back references cannot point forward.
- The default array and list backing storage budget is 256 MiB per reader. Pass a smaller or larger local limit to `codec.Unpack(message, maxCollectionBytes)` or the `WireReader` constructor. The reader charges each new collection using its element storage size, even if a custom codec encodes each value in zero bytes. Exceeding the local budget raises `CollectionLimitException`.
- These limits concern the generated grammar. Application constructors, property setters and custom codecs execute user code and must enforce their own resource limits. The stream and file size limits of a higher-level protocol are separate.
- A truncated payload, unknown tag or invalid reference fails with `InvalidDataException`. Checked overflow, invalid UTF-8 and an out-of-range scalar can also raise the corresponding .NET exceptions. Treat a failed read as failure of the complete message.

## Fixtures

[fixtures-v4.hex](fixtures-v4.hex) contains one uppercase hexadecimal message per line. [SP.Probe](../SP.Probe/Program.cs) is the executable definition of the data. In order the 18 cases are Int32, vector, one-byte custom color, null text, empty text, Unicode text, player, chunk, nullable array, jagged array, imported private base and derived fields, private struct, imported generic box, cyclic graph, GUID, empty rectangular array, nested custom value and owned byte array. A process creates a missing fixture file. If the file exists it decodes that file, checks values and compares all locally generated bytes.

[Usage](Using4.md) · [Measurements](Measurements.md) · [Overview](../README.md)
