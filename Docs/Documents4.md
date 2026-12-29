# Compatible documents in SmartPackager 4.2

Use the ordinary `Pack` and `Unpack` methods when both sides agree on the [Fast format](Format4.md). For an evolving save file, request an additional document codec with `Compatible = true`. The two representations have independent entry points. Enabling documents adds no header or field metadata to Fast packets.

## A migration you can run

In a console project with assembly name `Game` and a SmartPackager reference, put the following in `Program.cs`.

```csharp
using SmartPackager;
using SmartPackager.Compatible;
using static SmartPackager.Generated.GamePacks;

[assembly: PackRoot(typeof(PlayerV1), "Old", Compatible = true)]
[assembly: PackRoot(typeof(PlayerV2), "Current", Compatible = true)]

byte[] bytes = Old.Compatible.Pack(new PlayerV1("Alex", 5, 75f));
var saves = Current.Compatible;
var report = saves.CheckCompatibility(bytes);
foreach (var warning in report.Warnings)
    Console.WriteLine($"{warning.Path} {warning.Reason} {warning.Message}");

if (report.CanUnpack)
{
    var player = saves.Unpack(bytes);
    Console.WriteLine($"{player.Name} {player.Experience} {player.Health} {player.Mana}");
}

[PackContract("game.player", 1)]
public sealed record PlayerV1(string Name, [property: PackField(8)] int Level, float HP);

[PackContract("game.player", 2)]
public sealed record PlayerV2(string Name,
    [property: PackField(8)] long Experience,
    [property: FormerlyNamed("HP")] float Health,
    [property: DefaultWhenMissing(100)] int Mana);
```

The result is `Alex 5 75 100`. The generated reader can widen the old level and apply the declared default even though constructor parameter order differs from serialized field order.

## Matching policy

- `[PackContract("game.player", 2)]` fixes the type identity and positive revision. The default identity is the qualified C# type name. A version change appears in the report. Compatibility also depends on the fields and representations.
- `[TypeAlias("old.type")]` accepts a previous type identity. Existing aliases in the 3.1 spelling `Namespace:Type` also work for the corresponding qualified type name.
- Prefer an explicit, permanent, positive `[PackField(id)]` for persisted members. Retire a deleted number permanently. Use `[property: PackField(...)]` on positional record properties. Unnumbered fields match by ordinal name. `[FormerlyNamed("old")]` can be repeated. Conflicting numbers, ambiguous aliases and attempts to map two fields into one fail.
- New fields get `default(T)` unless `[DefaultWhenMissing(value)]` supplies an assignable constant. Missing and stored null have distinct meanings. Extra saved fields are skipped. A removed field may still define a shared object reached by a retained field.
- Mark a member or its declared type `[CriticalForCompatibility]` when loss of the field must block loading. The flag is recorded in the document. The generated plan protects required members on both sides. Set `Message` on this attribute to explain a missing required field in the local report. A field message takes precedence over the type message. These messages stay in the receiving program.
- The built-in conversions cover lossless integral widening among 8-, 16-, 32- and 64-bit types and `float` to `double`. Signed-to-unsigned, narrowing and an unknown union case fail compatibility. A changed enum mapping or opaque codec signature requires an explicit migration. Automatic matching preserves shared instances and cycles of mutable objects.
- Use `[PackConvert(typeof(int), typeof(LevelConverter))]` on a target field for a specific prior scalar or string. Provide an accessible `public static Target Convert(int value)` method on the converter. The generator binds it at build time. An exception from the converter, a setter, constructor or codec propagates to the caller.
- Groups opt in with `[assembly: PackGroup("Pair", typeof(int), typeof(string), Compatible = true)]`. Use `Pair.Compatible.Pack((42, "hello"))` and deconstruct the result of `Pair.Compatible.Unpack(bytes)`. The group name is its stable document identity, and fields are positional. Use a named record for a model whose members can change positions.
- Documents store ordinary numeric fields and collections regardless of the Fast-only VarInt, ZigZag and boolean packing hints. An inclusive `PackRange` remains validated and participates in the document representation. Imported exports and custom codecs form opaque, independently encoded submessages. They must be `Independent`. Data inside an opaque boundary has its own identity context. To evolve its fields, generate a document root in the defining assembly or supply a migration.

`CheckCompatibility` checks the metadata, the structure of the data and the migration rules. It indexes references and lengths without constructing application values. A report contains the source type table, revisions, field numbers, warnings and errors with paths. `CanUnpack` means the schema can be mapped. Reading still validates the contents of individual scalars, comparers, dictionary entries and user code. Malformed input can throw before a report is available. An incompatible plan throws `IncompatibleDataException` with its `Report` from `Unpack`. Keep the old file until the new document has been read and validated.

## SPC4 version 1

All integer lengths are signed little-endian 32-bit values unless specified otherwise. The envelope is the four ASCII bytes `SPC4`, the schema byte length, the schema, and exactly one root value. The schema contains a type count and a table. Entry zero is the root. All indices into this table are zero-based. Type and field names use strict UTF-8 preceded by their byte count.

Each type entry contains a one-byte [kind](../SmartPackager/Wire/Compatible/DocumentSchema.cs), name, revision, width, field count and fields. Width is the fixed byte width of a scalar, -1 for a variable scalar, the rank of an array or zero for other shapes. Each field contains its number, name and type index. Zero means no explicit number. The high bit of the kind and of the field number carries the required flag. Aliases, defaults and converters belong to the receiving program.

Class, array, collection and reference-atom values start with a signed identity. Zero denotes null. A negative number defines the next one-based slot and is followed by the body. A positive number references a prior definition of exactly that source type. An unfinished constructor cannot be read through a cycle. Record bodies give the length and payload of each field in schema order. Nullable values use a presence byte. Unions use a UInt16 tag. Collections keep the corresponding Fast comparer, dimension and iteration rules. A fixed atom has its declared width. A variable atom prefixes its encoded byte count. Custom or published atoms use their own Fast representation in that boundary.

The default document limit is 256 MiB. The default schema limits are 4 MiB, 8,192 types and 65,536 field entries. In 4.1.0, [DocumentLimits](Documents.md) lets tools adjust these budgets and inspect or edit SPC4 without application types. The reader bounds traversal, nesting, references, element counts and aggregate collection storage. You can lower the input and collection limits with `maxDocumentBytes` and `maxCollectionBytes`. These limits do not account for every CLR allocation, application callback or string. In 4.2 the optional [Documents API](Documents.md) also supports graph edits, ID remapping and memory-mapped payloads inside containers. Keep the input immutable throughout a read. The format does not load a CLR type or converter by name from the file.

## Moving a trusted 3.1 save

[SP.Migrate31](../SP.Migrate31) is a separate offline .NET 10 console project. The tool references the original reflection-based library through an assembly alias. The 4.0 runtime and its generator have no dependency on that reader. The supplied profiles cover the original example `SP.Tests.DataClasses.PlayerV1`, `int` and `string`.

```powershell
dotnet run -c Release --project SP.Migrate31 -- --self-test
dotnet run -c Release --project SP.Migrate31 -- player-v1 old.spmc new.spc4
```

See the [3.1 Compatible format](https://github.com/pnemyakin/SmartPackager/blob/v3.1.0/Docs/CompatibleMode.md) and [custom packer API](https://github.com/pnemyakin/SmartPackager/blob/v3.1.0/Docs/CustomPackers.md) when reconstructing the legacy model.

Use a trusted backup. For your own data, preserve the original namespace, type, fields and 3.1 packers. Add the target root in [Profiles.cs](../SP.Migrate31/Profiles.cs) and a typed mapping and value check in [Program.cs](../SP.Migrate31/Program.cs). The command accepts a single-root SPMC version 1 save up to 256 MiB. It requires a warning-free legacy match, reproduces the original bytes with the old writer, creates a new SPC4 document and reads it back through the generated codec. Only then does it publish a new output file. Existing paths are protected against overwrite.

Legacy multi-argument saves can be missing arguments in the original file. The tool cannot reconstruct those values. Unframed Fast files and custom nondeterministic formats need their own reader and validation policy.

[Migration tests](../SP.WireTests/CompatibleTests.cs) · [Verification](Verification4.md) · [Overview](../README.md)
