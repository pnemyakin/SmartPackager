# SmartPackager 4.0 development specification

**Status** — design for `develop`. The [3.1.0 release](https://github.com/pnemyakin/SmartPackager/releases/tag/v3.1.0) is the reference implementation. The generator and the new wire format are planned work.

## What 3.1 already does

A caller creates a typed packer once and reuses it. [PackMethods](../SmartPackager/PackMethods.cs) discovers custom implementations among loaded assemblies. [Packager](../SmartPackager/Packager.cs) resolves a specific implementation, closes generic packers when necessary and caches the result. A registered representation takes precedence over a raw memory copy. For example, the built-in DateTime packer writes ticks.

For a class, the [container builder](../SmartPackager/Automatic/PackManagedAutomaticExtension_Container.cs) selects members and prepares size, write and read operations. It combines constant sizes ahead of time. The ordinary path pays for discovery at initialization and still invokes member delegates on subsequent calls. [UNITY](../SmartPackager/Automatic/FastGetSetValue.cs) changes how individual members are accessed. It leaves discovery and runtime generic construction in place.

The [fast format](BinaryFormat.md) relies on a shared layout. Classes and arrays can carry reference markers. The [compatible format](CompatibleMode.md) also stores schema metadata for long-lived data. These are separate use cases.

## Why change it

A .NET 10 NativeAOT application can build successfully and fail on the first packer lookup. In a Windows x64 probe the JIT build found five built-in concrete packers and the native build found none. Explicitly preserving some types restored only part of the probe. Runtime code was still missing for specific member, collection and array operations. A successful publish alone cannot validate support.

The target is one implementation for JIT and NativeAOT. Keep SmartPackager usable without EMI, an engine, a network connection or a global registration step.

Target `net10.0` for the runtime library in this release. Test JIT and NativeAOT. Choose the generator target to match its Roslyn host independently. Older Unity and .NET Framework builds are outside the current release scope.

## Build-time contract

1. Discover explicitly declared serialization roots and closed types required by consumers. Traverse the full graph, including element types, inherited members and custom codecs. Terminate traversal on recursive types. Report unsupported members with a source location and a path from the root. Emit a module for the roots declared by the current assembly. Reference generated codecs from dependency assemblies through their published contracts. Including a DLL in a build must not implicitly register every type in it as a serialization root. An application can select modules without scanning assemblies.
2. Share a schema analysis library with the EMI generator. Both generators must work from source symbols and referenced contracts in the same compilation. Neither may depend on reading files emitted by the other in that pass.
3. Produce a deterministic description of each wire type. Specify field order, primitive widths, byte order, string encoding, null and reference markers, array ranks and custom format versions. Exclude machine paths, runtime hash codes and culture-sensitive ordering. Publish byte-level fixtures before freezing the format.
4. Emit typed size, write and read operations for every reachable closed type. Resolve custom packers first. Fold fixed sizes and offsets, combine fixed regions and use checked arithmetic for variable lengths. Avoid repeated graph walks for fixed-size values. A three-component vector of 32-bit floats has a 12-byte payload only when the chosen codec writes exactly those components.
5. Keep private member access explicit. Use a statically compiled accessor where the target supports it. Otherwise require an accessible member or a supplied codec and report unsupported cases at build time. Never silently omit a selected member.

### Member access and generated code

Keep the existing distinction between custom codecs, primitive values and compound types. Use the existing size, write and read operations as the baseline for tests. Move member selection and fixed-size calculations into schema analysis. Compare direct generated member access with the 3.1 delegate path using the same inputs.

Use [UnsafeAccessor](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.unsafeaccessorattribute?view=net-10.0) as a required .NET 10 code generation path for supported private members. Bind the exact declaring type, name, field type and generic parameters. For types declared as [partial](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/partial-classes-and-methods) in the same compilation, the generator can also emit direct access inside the declaring type. Use a published accessor or custom codec when necessary. Report unsupported access at build time. Test private fields on classes and structs, a private base field, a closed generic type and a referenced assembly under JIT and NativeAOT. Verify equal bytes and correct reads, including cases with identically named fields on different declaring types.

Generated operations must run without assembly scanning, runtime generic construction, dynamic IL or per-member reflection. Keep the existing ability to write into a caller-owned buffer. Bound reads by the logical message length even when the rented array is larger.

Distinguish owned arrays from borrowed payloads in the generated reader. An ordinary `byte[]` can outlive the read. An explicitly borrowed synchronous view exposes a validated slice as `ReadOnlySpan<byte>`. Let callers enforce a scoped lifetime. Do not expose the backing array or implicitly turn a borrowed slice into storable memory. For async consumers that retain data, require a copy or explicit ownership transfer. Propagate lifetime requirements through nested types and custom codecs. A codec with unknown ownership must never silently enable early release. Test a nonzero offset, an oversized rented array, empty data and a nested borrowed view in a compatible stack-only type. Measure allocations and bytes copied separately.

## Implementation and acceptance tests

| Step | Evidence required |
| --- | --- |
| Fixed values | Cross-read JIT and NativeAOT bytes for int, a vector and a custom codec. Verify constant size, bounds and zero managed allocations when writing the vector to an existing buffer after initialization. |
| Variable values | Round-trip null, empty and Unicode strings, arrays, rectangular arrays, lists and the existing [PlayerData and WorldChunk](../SP.Benchmarks/BenchDataClasses.cs) workloads. Check the calculated size against bytes written. |
| Object graphs | Restore shared identity and cycles for supported reference types. Register each instance before reading children. Verify independent operations do not share reference state. |
| Diagnostics | Reject unsupported open types, conflicting codecs and inaccessible selected members during compilation. Reject truncated payloads, invalid lengths, overflow and impossible references during reading. |
| Native publish | Publish and run a .NET 10 consumer with trimming and AOT diagnostics enabled. Exercise all roots with no dynamic fallback. Compare byte fixtures across processes and cultures. |
| Integration | A separately compiled consumer can use the schema and generated codec without editing SmartPackager. EMI must not be a dependency of any standalone packer. |
| Assembly selection | Compile independent consumers with and without an optional module. Confirm that omitting it removes its roots and generated references from the application. Selected codecs and schemas remain identical across consumers. |

## Performance and compatibility

Preserve the [published .NET 9 results](https://github.com/pnemyakin/SmartPackager/blob/v3.1.0/README.md#performance) as historical measurements. [PackBenchmarks](../SP.Benchmarks/PackBenchmarks.cs) creates packers in GlobalSetup. Its steady-state numbers exclude first-use work. The two int unpack cases use the same source buffer and call. Do not interpret their difference as a buffer optimization.

For a controlled comparison, run 3.1 JIT, 4.0 JIT and 4.0 NativeAOT on the same .NET 10 machine with the same data. Record initialization separately from size calculation, packing into an existing buffer, allocating output and unpacking. Report time, allocations and bytes on the wire. Retain the [compatible-mode suite](../SP.Benchmarks/PackBenchmarks_Compatible.cs) separately. Record unsupported cases explicitly.

Before release, document the public root declaration API, supported targets, rules for raw struct padding and the format version. Version 4.0 does not require wire or save compatibility with 3.x. There is no migration tool in scope. Keep useful existing representations when they meet the new requirements. A future migration of real 3.x data can use a separate converter. Unity is outside the current release targets. Claim support only after a player build and execution test on the intended backend.
