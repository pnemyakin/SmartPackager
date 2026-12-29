# SmartPackager 4.0 development specification

**Goal.** Callers should be able to pack an ordinary value and read it back using only its static type. Preserve that convenience from [3.1.0](https://github.com/pnemyakin/SmartPackager/releases/tag/v3.1.0). Build the serialization graph at compile time so the same code works under JIT and NativeAOT.

## Status on develop

| State | Scope |
| --- | --- |
| Available in the development tree | The [short API](Using4.md#automatic-type-discovery), discovery through generic helpers, typed [value adapters](Using4.md#value-adapters), [custom class bodies](Using4.md#class-bodies), constructor binding and [explicit bypass](Using4.md#explicit-construction-bypass). Named `PackRoot` and `PackGroup` entries support [Fast](Format4.md) and opt-in [Compatible documents](Documents4.md). |
| Tested with the repository generator | [Independent consumers](../SP.Diagnostics/Discovery.cs), [runtime tests](../SP.WireTests/DiscoveryTests.cs), [JIT and NativeAOT exchange](../SP.Probe/Discovery.cs) and [Unity 7](Verification4.md#unity-7) CoreCLR Player to IL2CPP Dedicated Server on Windows x64. |
| Boundaries | Inference requires statically resolved calls in the current compilation. A generic library can take a codec from its caller. The Unity check covers payloads exchanged by file on the named targets. |

Keep this table and the corresponding acceptance case current when a requirement changes. The [verification guide](Verification4.md) lists the checks.

## Everyday API

The sender and receiver must compile independently.

```csharp
byte[] packet = Packager.Pack(transform.position);
target.position = Packager.Unpack<Vector3>(packet);
```

1. **Use defaults.** With the `SmartPackager` namespace imported, a single `Packager.Pack(value)`, `Packager.Pack(value, destination)`, `Packager.Unpack<T>(message)` or `Packager.Create<T>()` must select the complete Fast codec. Infer the write type from the argument. The buffer overload returns the byte count. `Create<T>()` returns a reusable typed codec. Ordinary classes, structs and their supported nested types require no attributes, registration, generated module names or handwritten packers.
2. **Adjust a model.** Keep the same calls. Honor member exclusions, private field selection, constructor choice and compact encodings. For example, `[PackRange(0, 100)]` on an integer health field must reject 101 on both write and read. A `[NotPack]` field contributes no bytes.
3. **Change a representation.** Allow a pair of typed conversions to and from a supported scalar or string, including for a type owned by another library. Use `[PackAs<T, TWire>]`, `ToWire` and `FromWire`. Apply the representation at the root and inside collections and models. Include its identity and version in the schema. Support [custom class bodies](Using4.md#class-bodies) with generated reference handling. Keep [raw codecs](Using4.md#custom-codecs) for complete wire layouts and [generic families](Using4.md#generic-custom-codecs). Resolve a specific codec before a generic one and diagnose conflicting rules.

Keep explicit roots for named entry points, published codecs, Compatible documents and direct calls to generated methods. Reuse an equivalent explicit codec. An inferred root stays local to the consumer. Adding a local pack call must leave public exports and the EMI contract set unchanged.

If an argument depends on another generator's output, retain explicit type arguments and support already requested codecs and closed local declarations. Validate unresolved calls against the final compilation. With the analyzer enabled, an uncovered result type must yield `SP4001` at the call site. Test the same [generated proxy result](Using4.md#results-from-another-source-generator) with both generator orders and through a generic helper.

## What 3.1 already does

In 3.1, [PackMethods](../SmartPackager/PackMethods.cs) discovers implementations among loaded assemblies. [Packager](../SmartPackager/Packager.cs) resolves and caches typed packers. A registered representation takes precedence over a raw memory copy. The [container builder](../SmartPackager/Automatic/PackManagedAutomaticExtension_Container.cs) combines constant sizes ahead of time and invokes member delegates on subsequent calls. [UNITY](../SmartPackager/Automatic/FastGetSetValue.cs) changes member access while retaining runtime discovery. The [fast format](https://github.com/pnemyakin/SmartPackager/blob/v3.1.0/Docs/BinaryFormat.md) assumes a shared layout. The [compatible format](https://github.com/pnemyakin/SmartPackager/blob/v3.1.0/Docs/CompatibleMode.md) also stores schema metadata for long-lived data.

## Why change it

A .NET 10 NativeAOT application using 3.1 can build successfully and fail on the first packer lookup. In a Windows x64 probe the JIT build found five built-in concrete packers and the native build found none. Explicitly preserving some types restored only part of the probe. Runtime code was still missing for specific member, collection and array operations. A successful publish alone cannot validate support.

Keep SmartPackager usable without EMI, an engine, a network connection or global registration. Target `net10.0` for the runtime and `netstandard2.0` for the current Roslyn generator. Test JIT and NativeAOT. Older Unity and .NET Framework builds remain outside the release scope.

## Build-time contract

1. Combine explicit roots and inferred requests. Traverse reachable types, including element types, inherited members and custom codecs. Terminate traversal on recursive types. Report a source location and a path from the root to an unsupported member. Emit a module per consuming assembly. Use published contracts from dependencies. Referencing a DLL alone must never select all its types.
2. Share a schema analysis library with the EMI generator. Both generators must work from source symbols and referenced contracts in the same compilation. Neither may depend on reading files emitted by the other in that pass.
3. Produce a deterministic description of each wire type. Specify field order, primitive widths, byte order, string encoding, null and reference markers, array ranks and custom format versions. Exclude machine paths, runtime hash codes and culture-sensitive ordering. Publish byte-level fixtures before freezing the format.
4. Emit typed size, write and read operations for every reachable closed type. Resolve custom packers first. Fold fixed sizes and offsets, combine fixed regions and use checked arithmetic for variable lengths. Avoid repeated graph walks for fixed-size values.
5. Keep private member access explicit. Use a statically compiled accessor where the target supports it. Otherwise require an accessible member or a supplied codec and report unsupported cases at build time. Never silently omit a selected member.

### Finding concrete types

Use the method and type symbols bound by Roslyn. Method names alone cannot distinguish overloads or unrelated APIs.

```csharp
static byte[] Send<T>(T value) => Encode(value);
static byte[] Encode<U>(U value) => Packager.Pack(value);
static T Receive<T>(byte[] bytes) => Decode<T>(bytes);
static U Decode<U>(byte[] bytes) => Packager.Unpack<U>(bytes);
```

At `Send(transform.position)` the compiler knows the argument type. Inside `Encode` it sees `U`. Follow statically resolved calls within the current compilation and substitute method and containing-type arguments until each requested type is closed. For `List<T[]>` and `T = Point`, generate a codec for `List<Point[]>`. Deduplicate equivalent requests. Terminate ordinary recursion and diagnose unbounded expansion such as `F<T> → F<List<T>>`.

A model defined in another DLL can expose public members or a published codec. A generic helper compiled into that DLL cannot see every future caller. Support passing a `WireCodec<T>` from the application at this boundary. Where only `object`, dynamic dispatch or an open parameter is known, require a declared set of variants or an explicit codec. Report unresolved paths at build time, including a helper with both resolved and unresolved uses. Do not silently fall back to runtime discovery.

### Member selection

Start with public instance fields and readable, writable properties in [deterministic order](Using4.md#choosing-members). Include read-only members bound to a constructor. Skip unbound computed getters. Exclude indexers from both member selection and constructor matching for all models. Diagnose a type left with no serializable members.

Select `x`, `y`, `z` on `UnityEngine.Vector3` and `X`, `Y`, `Z` on `System.Numerics.Vector3`. Verify each independently. For each, the default Fast representation is three little-endian floats at offsets 0, 4 and 8. CLR padding and native layout never define the format. Check [other component types](Format4.md#structures-collections-and-identity) against their own state. Preserve signed sizes and avoid writing a second view of a stored value.

### Construction

Honor an explicit `[PackConstructor]`. Otherwise use an accessible parameterless constructor for a mutable class or `default` for a plain struct when possible. Support an unambiguous parameterized constructor for a model without a usable default path. Match parameters to selected members by exact type and case-insensitive name. Read in wire order and invoke the constructor once in parameter order. Diagnose ambiguity or missing required arguments. A class with `Player(int id)` and a matching `Id` needs no custom codec.

Only an explicit `[PackWithoutConstructor]` on a simple data class permits allocation without an instance constructor or field initializers. Require a local sealed non-generic class with only mutable public instance fields, no base class other than `object`, no interfaces, events, properties, finalizer, known resource fields or explicit constructor selection. [Eligibility rules](Using4.md#explicit-construction-bypass) also apply to omitted fields. Publish a named root in the defining DLL before using this policy across assemblies.

A skipped field initialized to 99 must read back as zero on a new object. Reusing an existing instance preserves its skipped fields. Test Fast and Compatible reads, sharing, cycles, reuse and rejected combinations. Never bypass construction implicitly.

### Custom class bodies

Let an accessible static class declare `[PackBody<T>]` for a concrete class. Generate the same reference grammar as a normal class. Call the body only for new instances. A filling reader takes an instance that is already registered and supports cycles. A factory reader returns a new object, allowing a required constructor. Reserve its index before reading children and reject references to the unfinished instance. Apply the existing constructor bypass rules only to a filling reader.

Accept a measured body or a declared byte count excluding the tag. A fixed body omits measurement and checks its byte count in both directions. Infer child codecs from matching trailing `WireCodec<TChild>` parameters. Bind them statically in the same context. Propagate child schemas and lifetimes through recursion and exports. Reject conflicts, ambiguous operations and variable children of a fixed body. Preserve the existing raw `PackCodec` contract.

### Member access and generated code

Access ordinary fields directly. Omit identity tracking only when the schema rules out sharing and cycles. Cache any codec selection per closed type in its assembly. Avoid per-packet lookups, member delegates and repeated checks of a validated fixed region. Retain all [input bounds and value checks](Format4.md#bounds).

Use [UnsafeAccessor](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.unsafeaccessorattribute?view=net-10.0) as a required .NET 10 code generation path for supported private members. Bind the exact declaring type, name, field type and generic parameters. For types declared as [partial](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/partial-classes-and-methods) in the same compilation, the generator can also emit direct access inside the declaring type. Use a published accessor or custom codec when necessary. Report unsupported access at build time. Test private fields on classes and structs, a private base field, a closed generic type and a referenced assembly under JIT and NativeAOT. Verify equal bytes and correct reads, including cases with identically named fields on different declaring types.

Generated operations must run without assembly scanning, runtime generic construction, dynamic IL or per-member reflection. Keep the existing ability to write into a caller-owned buffer. Bound reads by the logical message length even when the rented array is larger.

Distinguish owned arrays from borrowed payloads in the generated reader. An ordinary `byte[]` can outlive the read. An explicitly borrowed synchronous view exposes a validated slice as `ReadOnlySpan<byte>`. Let callers enforce a scoped lifetime. Do not expose the backing array or implicitly turn a borrowed slice into storable memory. For async consumers that retain data, require a copy or explicit ownership transfer. Propagate lifetime requirements through nested types and custom codecs. A codec with unknown ownership must never silently enable early release. Test a nonzero offset, an oversized rented array, empty data and a nested borrowed view in a compatible stack-only type. Measure allocations and bytes copied separately.

## Implementation and acceptance tests

| Step | Evidence required |
| --- | --- |
| Short API | Compile write-only and read-only consumers independently, with no explicit roots. Test packing into a new array and a caller-owned buffer, repeated `Create<T>()`, an unannotated class containing a list of structs, an excluded field and an out-of-range value. |
| Generic calls | Use the same helper with several types, nested substitutions, a generic owner, overloads and unrelated methods named `Pack`. Verify ordinary recursion terminates and unresolved or growing chains fail during compilation. Compare [incremental results](Verification4.md#rebuilding-an-application) with clean builds after changing a different source file. |
| Representations | Exercise a scalar adapter alone and nested, an open generic codec and a specific override. Compare the same type's Fast bytes and schema through the short API, an explicit root and the EMI argument codec under matching rules, including a DLL export. Exclude transport framing. |
| Class bodies | Verify [the inventory](../Examples/Inventory/InventoryCodec.cs) against its exact 15 bytes. Test count and storage limits, fixed widths, recursive and shared instances, factory construction, constructor bypass and nested schema changes. Compare a cyclic RPC argument and response with the standalone format. |
| Fixed values | Cross-read JIT and NativeAOT bytes for int, a vector and a custom codec. Verify constant size, bounds and zero managed allocations when writing the vector to an existing buffer after initialization. |
| Variable values | Round-trip null, empty and Unicode strings, arrays, rectangular arrays, lists and the existing [PlayerData and WorldChunk](../SP.Benchmarks/BenchDataClasses.cs) workloads. Check the calculated size against bytes written. |
| Object graphs | Register new mutable objects before reading children. Preserve sharing and cycles across fields and group arguments. Reject references to an unfinished constructor-bound instance. Keep independent messages isolated. |
| Construction and reuse | Test default, parameterized, explicitly selected and ambiguous constructors. Count calls. Verify [UnpackInto](Using4.md#updating-an-existing-graph) can reuse eligible storage and leaves existing values intact on invalid input. |
| Diagnostics | Require `SP4001` for unsupported schemas, conflicting codecs and inaccessible selected members. Check that `SP4002` identifies an added, missing or changed baseline entry. Reject truncated payloads, invalid lengths, overflow and impossible references during reading. Exercise [every truncated prefix](Verification4.md#checking-incoming-data) of the generated graph cases under JIT and NativeAOT. |
| Native publish | Publish and run a .NET 10 consumer with trimming and AOT diagnostics enabled. Exercise all roots with no dynamic fallback. Compare byte fixtures across processes and cultures. |
| Integration | A separately compiled consumer can use the schema and generated codec without editing SmartPackager. EMI must not be a dependency of any standalone packer. |
| Assembly selection | Compile independent consumers with and without an optional module. Confirm that omitting it removes its roots and generated references from the application. Selected codecs and schemas remain identical across consumers. |
| Regression | Keep the [215 mapped 3.1 scenarios](Parity.csv) passing alongside [4.0 tests](../SP.WireTests). Check fragmented streams, frames, compact fields, document evolution and changed schema baselines. Compare [original](fixtures-v4.hex) as well as [additional](fixtures-features-v4.hex) and [inferred](fixtures-discovery-v4.hex) fixtures in both directions. |

### Unity acceptance

The [repository smoke test](Verification4.md#unity-7) covers Unity `7000.0.0a22` on Windows x64, CoreCLR Player and IL2CPP Dedicated Server. Keep these checks in both builds.

1. In a real CoreCLR Player set a GameObject's position to `(1f, -2f, 3f)` and call `Send(transform.position)` through the two generic helpers above. Require exactly `0000803F000000C000004040` (12 bytes).
2. In an independently built IL2CPP Dedicated Server, read those same bytes with `Receive<Vector3>`, assign the position to another object and check each component exactly. Reject a truncated 11-byte message and a 13-byte message with trailing data.
3. Keep the sender and reader in separate builds with no direct calls, explicit roots or custom vector codecs that could mask failed inference. A file suffices to test the payload. Verify direct calls and the caller-owned buffer separately.
4. Round-trip `Quaternion`, `Rect`, `RectInt`, `Bounds` and `BoundsInt` on each target. Verify sizes and components including negative extents or dimensions. Include a private field, a scalar adapter and an explicitly skipped constructor.
5. Transfer the inventory packet from Player to Server using the same codec source as the console example. Check the header, both item identifiers, quantities and exact bytes.

Record the editor version, target and backend for each executable. Verify private access on each target where claimed. EMI networking and client IL2CPP require separate runs.

## Performance and compatibility

The [release measurements](ReleaseMeasurements.md) include the public entry points and the per-process CSV files. For controlled comparisons use 3.1 JIT, 4.0 JIT and 4.0 NativeAOT on the same idle .NET 10 machine with matching data. The [final executable](Using4.md#nativeaot-publishing) sets `OptimizationPreference=Speed` for speed-oriented native publishes. Record the runtime, settings, process count and raw results. Report medians and the observed minimum–maximum across independent runs.

- Separate first use, size calculation, **packing into an existing buffer**, **packing into a new array** and reading. Report managed allocations and payload bytes. Compare the short API, typed codec and direct generated operation with an empty-call control. Show unadjusted times.
- Inspect [generated operations](StaticGeneration.md) and separate allocation, copying and validation in [Vector3 and WorldChunk controls](ShortNames.md#complete-library-comparison). Keep input checks enabled in production. Test [PlayerData](PlayerData.md) with varying inputs and separate JIT optimization effects from harness overhead.
- Keep the [historical .NET 9 results](Measurements-3.1.md) and [Compatible benchmarks](../SP.Benchmarks/PackBenchmarks_Compatible.cs) separate from Fast comparisons. The [3.1 benchmarks](../SP.Benchmarks/PackBenchmarks.cs) exclude setup and use identical calls for both integer reads. Record unsupported cases explicitly.

Fast requires matching schemas and carries no root type name or document header. Review [schema baselines](Verification4.md#compare-the-contract-before-deployment) locally. Keep 3.x wire and save compatibility outside the 4.0 runtime. For trusted, single-root 3.1 SPMC v1 saves, use the [isolated converter](Documents4.md#moving-a-trusted-31-save) with the exact legacy model and a checked mapping to SPC4.
