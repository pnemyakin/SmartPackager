# SmartPackager 4.0 development specification

**Status** — design for `develop`. The [3.1.0 release](https://github.com/pnemyakin/SmartPackager/releases/tag/v3.1.0) is the reference implementation. The generator and the new wire format are planned work.

## What 3.1 already does

A caller creates a typed packer once and reuses it. [PackMethods](../SmartPackager/PackMethods.cs) discovers custom implementations among loaded assemblies. [Packager](../SmartPackager/Packager.cs) resolves a specific implementation, closes generic packers when necessary and caches the result. A registered representation takes precedence over a raw memory copy. For example, the built-in DateTime packer writes ticks.

For a class, the [container builder](../SmartPackager/Automatic/PackManagedAutomaticExtension_Container.cs) selects members and prepares size, write and read operations. It combines constant sizes ahead of time. The ordinary path pays for discovery at initialization and still invokes member delegates on subsequent calls. [UNITY](../SmartPackager/Automatic/FastGetSetValue.cs) changes how individual members are accessed. It leaves discovery and runtime generic construction in place.

The [fast format](BinaryFormat.md) relies on a shared layout. Classes and arrays can carry reference markers. The [compatible format](CompatibleMode.md) also stores schema metadata for long-lived data. These are separate use cases.

## Why change it

A .NET 10 NativeAOT application can build successfully and fail on the first packer lookup. In a Windows x64 probe the JIT build found five built-in concrete packers and the native build found none. Explicitly preserving some types restored only part of the probe. Runtime code was still missing for specific member, collection and array operations. A successful publish alone cannot validate support.

The target is one implementation for JIT and NativeAOT. Keep SmartPackager usable without EMI, an engine, a network connection or a global registration step.

## Build-time contract

1. Discover explicitly declared serialization roots and closed types required by consumers. Traverse the full graph, including element types, inherited members and custom codecs. Terminate traversal on recursive types. Report unsupported members with a source location and a path from the root.
2. Share a schema analysis library with the EMI generator. Both generators must work from source symbols and referenced contracts in the same compilation. Neither may depend on reading files emitted by the other in that pass.
3. Produce a deterministic description of each wire type. Specify field order, primitive widths, byte order, string encoding, null and reference markers, array ranks and custom format versions. Exclude machine paths, runtime hash codes and culture-sensitive ordering. Publish byte-level fixtures before freezing the format.
4. Emit typed size, write and read operations for every reachable closed type. Resolve custom packers first. Fold fixed sizes and offsets, combine fixed regions and use checked arithmetic for variable lengths. Avoid repeated graph walks for fixed-size values. A three-component vector of 32-bit floats has a 12-byte payload only when the chosen codec writes exactly those components.
5. Keep private member access explicit. Use a statically compiled accessor where the target supports it. Otherwise require an accessible member or a supplied codec and report unsupported cases at build time. Never silently omit a selected member.

Generated operations must run without assembly scanning, runtime generic construction, dynamic IL or per-member reflection. Keep the existing ability to write into a caller-owned buffer. Bound reads by the logical message length even when the rented array is larger.

## First implementation and acceptance tests

| Step | Evidence required |
| --- | --- |
| Fixed values | Cross-read JIT and NativeAOT bytes for int, a vector and a custom codec. Verify constant size, bounds and zero managed allocations when writing the vector to an existing buffer after initialization. |
| Variable values | Round-trip null, empty and Unicode strings, arrays, rectangular arrays, lists and the existing [PlayerData and WorldChunk](../SP.Benchmarks/BenchDataClasses.cs) workloads. Check the calculated size against bytes written. |
| Object graphs | Restore shared identity and cycles for supported reference types. Register each instance before reading children. Verify independent operations do not share reference state. |
| Diagnostics | Reject unsupported open types, conflicting codecs and inaccessible selected members during compilation. Reject truncated payloads, invalid lengths, overflow and impossible references during reading. |
| Native publish | Publish and run a .NET 10 consumer with trimming and AOT diagnostics enabled. Exercise all roots with no dynamic fallback. Compare byte fixtures across processes and cultures. |
| Integration | A separately compiled consumer can use the schema and generated codec without editing SmartPackager. EMI must not be a dependency of any standalone packer. |

## Performance and compatibility

Preserve the [published .NET 9 results](https://github.com/pnemyakin/SmartPackager/blob/v3.1.0/README.md#performance) as historical measurements. [PackBenchmarks](../SP.Benchmarks/PackBenchmarks.cs) creates packers in GlobalSetup. Its steady-state numbers exclude first-use work. The two int unpack cases use the same source buffer and call. Do not interpret their difference as a buffer optimization.

For a controlled comparison, run 3.1 JIT, 4.0 JIT and 4.0 NativeAOT on the same .NET 10 machine with the same data. Record initialization separately from size calculation, packing into an existing buffer, allocating output and unpacking. Report time, allocations and bytes on the wire. Retain the [compatible-mode suite](../SP.Benchmarks/PackBenchmarks_Compatible.cs) separately. Record unsupported cases explicitly.

Before release, decide and document the public root declaration API, supported targets, rules for raw struct padding, format version and migration path for 3.x saves. A change to the network protocol does not resolve save migration. Unity support requires a player build and execution test on the intended backend.
