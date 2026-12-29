# Generated operations in SmartPackager 4.0 on .NET 10

**See [short strings](ShortNames.md) for the subsequent changes to string encoding and [the release measurements](ReleaseMeasurements.md) for the 3.1 and 4.0 comparison.**

The main comparison uses the same 4.0 payloads before and after the generator change. It covers the generated code, the runtime reader and writer, and the public entry points together. The 3.1 column uses the older wire format on the same .NET 10 runtime.

[All process results](measurements-static.csv) · [PlayerData with varying inputs and compiler settings](PlayerData.md) · [Generated entry points](Using4.md#generated-entry-points) · [Reproduce](#reproduce) · [Earlier Speed and affinity controls](Measurements.md)

**PlayerData, existing buffer.** Median time per write changed from 24.22 to 10.61 ns with JIT and from 27.97 to 15.98 ns with NativeAOT. Both 4.0 builds write 240 bytes with zero managed allocation in this case.

The direct generated write changed from 20.96 to 10.12 ns in JIT and from 25.26 to 15.22 ns in NativeAOT. This path never calls the public codec property in the timed loop. The simplified work benefits both compilers. NativeAOT still took 5.38 ns more than JIT on the full typed write in this particular workload.

**For applications already using a development build of 4.0**, rebuild assemblies that expose generated roots and their consumers together. The public property now returns the concrete codec type. Assignments to `WireCodec<T>` remain valid. See the [upgrade note](Using4.md#generated-entry-points).

## What the generator computes

The [shared schema model](../SmartPackager.Schema/Schema.cs) determines fixed widths, contiguous groups and the scope in which references can repeat. The [emitter](../SmartPackager.Schema/Emitter.cs) produces one block helper per fixed aggregate. This keeps source growth bounded when many fields share the same nested struct.

For a root vector the generated size is the constant 12. The writer validates the destination and stores three little-endian floats at offsets 0, 4 and 8. The reader requires exactly 12 bytes. These standalone paths do not construct a cursor, query a virtual size property or copy CLR padding.

The earlier 4.0 generator already summed 20 fixed field bytes, grouped the two leading scalars and used a bulk copy on little-endian machines. Its general `Size3` entered a reference context to decide whether to count a null, a new value or a back reference. Its writer called `Begin` for both the player and its array and queried `GetLength(0)`. The current standalone root can decide the back-reference case at build time. For a present player it can include the tag in the initial constant and reserve it with the first two fields.

For a non-null `PlayerData` the constant part is 21 bytes. It includes a one-byte presence tag, `Health`, `Id` and three coordinates. The two variable fields determine the rest. The following excerpt uses shorter local names and omits the surrounding null and exact-type guards.

```csharp
int size = 21;
size = checked(size + SizeTree4(ref c, v.Inventory));
size = checked(size + MeasureContext.StringSize(v.Name));
return size;
```

The writer takes a nine-byte region for the tag, health and identifier. For the non-null inventory, it reserves the element count and takes `checked(5 + length * 4)` bytes at once for tag, count and contents. The string and position follow. The fixture has 50 inventory items and ten UTF-8 bytes in the name, so the exact size is 21 + 205 + 14 = 240. A different name, count or null field changes the size at runtime.

An independent player message can contain only one player and one inventory array. Neither can refer back to a previously written instance. The generator skips the identity map and rejects impossible back references. Exact runtime types, collection budgets, malformed UTF-8 and truncated or trailing bytes are still checked. An opaque codec, a cycle, an uncertain type identity or repeated references retain the general path. This includes generic types with source-only differences such as tuple element names. Operations with a caller-provided context always support prior references.

EMI analyzes all request arguments together and the reply separately. Two arguments can alias even when each one alone could use the independent path. For example, an array passed as the second argument may already be a field of the first.

## Reading the results

Each cell is **median [minimum–maximum] ns per operation** across 10 separate processes for each configuration. One process reports the median of nine timed batches after at least 500 ms of warmup per case. The brackets show the full range of process medians. The [CSV](measurements-static.csv) also contains the minimum and maximum batch averages for each process. No empty-loop time was subtracted.

The main tables obtain the codec via `var codec = Player` at a concrete call site in [Typed.cs](../SP.Measure/Typed.cs). Before specialization the property returned `WireCodec<PlayerData>`. It now returns the sealed generated type. The unchanged generic call shape and direct calls are reported separately below. The 3.1 reference uses its public packer throughout.

### Relative time change for 4.0 PlayerData

Negative values mean less elapsed time. Each percentage compares medians within the same compilation mode.

| Operation | JIT | NativeAOT |
| --- | ---: | ---: |
| Calculate size | −44.4% | −71.5% |
| Pack into an existing buffer | −56.2% | −42.9% |
| Pack into a new array | −39.4% | −42.6% |
| Read a complete message | −24.9% | −17.8% |

The updated 4.0 player operations were faster than the preceding version in all ten rounds in each compilation mode. In round eight, the earlier 4.0 JIT build showed unusually slow results on several typed calls. It passed the CPU checks and is included. As a sensitivity check, recomputing the two medians after dropping one complete round at a time gives 55.5–56.9% less time for the existing-buffer write in JIT and 42.2–43.5% less in NativeAOT. The ranges describe sensitivity to any single round.

## Pack into an existing buffer

| Value | 3.1 JIT | 4.0 JIT before | 4.0 JIT after | 4.0 NativeAOT before | 4.0 NativeAOT after |
| --- | ---: | ---: | ---: | ---: | ---: |
| int | 3.61 [2.92–3.86] | 3.24 [3.20–8.76] | 1.69 [1.53–1.85] | 1.56 [1.54–1.64] | 1.57 [1.55–1.62] |
| Vector3 (Vec3B) | 4.46 [3.74–4.52] | 3.75 [3.60–5.22] | 2.16 [2.07–2.32] | 1.84 [1.79–1.96] | 1.70 [1.64–1.76] |
| PlayerData | 68.89 [66.99–72.38] | 24.22 [22.94–39.59] | 10.61 [10.43–15.69] | 27.97 [27.44–33.81] | 15.98 [15.36–22.45] |
| WorldChunk | 99.74 [96.21–121.23] | 44.55 [42.07–52.90] | 26.65 [24.14–39.34] | 57.53 [56.01–59.91] | 38.77 [37.88–41.24] |

The caller supplies enough memory. This path does not run a separate size pass. The 4.0 writers allocate zero managed bytes per message here.

## Pack into a new array

| Value | 3.1 JIT | 4.0 JIT before | 4.0 JIT after | 4.0 NativeAOT before | 4.0 NativeAOT after |
| --- | ---: | ---: | ---: | ---: | ---: |
| int | 7.27 [7.18–7.58] | 7.70 [7.48–7.88] | 6.98 [6.89–7.48] | 6.84 [6.63–8.40] | 5.43 [5.26–5.58] |
| Vector3 (Vec3B) | 8.54 [8.29–9.40] | 8.58 [8.05–9.31] | 6.75 [6.53–7.68] | 6.50 [6.25–7.10] | 5.63 [5.51–6.91] |
| PlayerData | 134.71 [131.79–162.99] | 44.24 [43.09–45.53] | 26.80 [25.74–27.46] | 58.31 [57.41–62.09] | 33.47 [32.60–34.67] |
| WorldChunk | 262.08 [251.03–283.73] | 152.46 [148.32–165.87] | 127.35 [120.40–133.73] | 187.13 [183.18–200.44] | 153.69 [149.31–161.59] |

Each call returns a new byte array. A fixed-width root uses a constant length. A variable root measures first, writes and verifies the returned length.

## Read a complete message

| Value | 3.1 JIT | 4.0 JIT before | 4.0 JIT after | 4.0 NativeAOT before | 4.0 NativeAOT after |
| --- | ---: | ---: | ---: | ---: | ---: |
| int | 4.27 [3.92–5.01] | 3.63 [3.61–9.28] | 1.58 [1.55–1.85] | 1.31 [1.29–1.46] | 1.33 [1.30–1.40] |
| Vector3 (Vec3B) | 9.30 [8.93–10.36] | 7.78 [7.47–13.36] | 1.82 [1.80–2.33] | 1.45 [1.42–1.48] | 1.81 [1.78–1.83] |
| PlayerData | 129.04 [124.14–144.79] | 48.16 [46.01–54.33] | 36.17 [34.67–40.89] | 50.94 [50.07–54.07] | 41.88 [41.24–42.94] |
| WorldChunk | 326.19 [314.96–377.60] | 189.52 [178.99–198.27] | 165.11 [159.28–180.12] | 173.43 [165.22–260.91] | 163.65 [158.90–174.92] |

The vector is a value type. The two class workloads allocate the returned objects, strings and arrays. All four typed 4.0 reads check the logical end of the message.

## Calculate size

| Value | 3.1 JIT | 4.0 JIT before | 4.0 JIT after | 4.0 NativeAOT before | 4.0 NativeAOT after |
| --- | ---: | ---: | ---: | ---: | ---: |
| int | 1.80 [1.79–1.85] | 1.88 [1.86–7.51] | 1.70 [1.55–1.84] | 1.05 [1.03–1.07] | 1.05 [1.03–1.08] |
| Vector3 (Vec3B) | 1.87 [1.86–2.09] | 2.20 [2.13–2.40] | 1.56 [1.54–1.81] | 1.05 [1.04–1.11] | 1.06 [1.04–1.12] |
| PlayerData | 45.26 [44.05–46.87] | 6.71 [6.57–16.07] | 3.73 [3.64–4.41] | 16.07 [15.56–16.92] | 4.59 [4.39–4.90] |
| WorldChunk | 59.48 [57.15–60.78] | 18.97 [17.98–21.44] | 7.18 [6.80–7.49] | 23.18 [22.50–24.80] | 7.12 [6.87–7.38] |

## Encoded size and managed allocation

Lengths are in bytes. For each allocation column the values are **3.1 / 4.0** in managed bytes per operation. The two 4.0 builds and runtimes have the same allocation counts for these calls.

| Value | Wire 3.1 / 4.0 | Size | Existing buffer | New array | Read |
| --- | ---: | ---: | ---: | ---: | ---: |
| int | 4 / 4 | 0 / 0 | 0 / 0 | 32 / 32 | 0 / 0 |
| Vector3 (Vec3B) | 12 / 12 | 0 / 0 | 0 / 0 | 40 / 40 | 0 / 0 |
| PlayerData | 264 / 240 | 456 / 0 | 504 / 0 | 1248 / 264 | 1056 / 328 |
| WorldChunk | 2112 / 2085 | 456 / 0 | 496 / 0 | 3088 / 2112 | 3752 / 2208 |

A comparison to 3.1 also includes format changes. The 4.0 generator comparison keeps the representation fixed. The same .NET 10 [benchmark models](../SP.Benchmarks/BenchDataClasses.cs) and inputs were used throughout.

## Generic callers

The [generic helper](../SP.Measure/Program.cs) accepts `WireCodec<T>` and calls the same virtual entry points through the base type. This is relevant to applications that store a codec in a generic container. Both public call styles use the same delegate per operation. They have separate call sites and can compile differently.

### Pack into an existing buffer via `WireCodec<T>`

| Value | 4.0 JIT before | 4.0 JIT after | 4.0 NativeAOT before | 4.0 NativeAOT after |
| --- | ---: | ---: | ---: | ---: |
| int | 2.66 [2.41–13.89] | 1.80 [1.78–1.81] | 1.59 [1.54–1.70] | 1.29 [1.28–1.36] |
| Vector3 (Vec3B) | 3.39 [3.11–3.61] | 2.43 [2.35–2.75] | 1.59 [1.55–1.61] | 1.81 [1.80–1.91] |
| PlayerData | 26.58 [24.87–27.28] | 10.82 [10.57–11.72] | 28.27 [27.76–28.90] | 15.80 [15.23–22.44] |
| WorldChunk | 44.44 [41.73–56.67] | 25.36 [23.58–28.28] | 56.82 [55.73–57.54] | 38.33 [37.02–40.99] |

### Pack into a new array via `WireCodec<T>`

| Value | 4.0 JIT before | 4.0 JIT after | 4.0 NativeAOT before | 4.0 NativeAOT after |
| --- | ---: | ---: | ---: | ---: |
| int | 7.49 [7.28–13.00] | 6.86 [6.19–6.95] | 6.27 [6.16–6.64] | 5.19 [5.08–5.60] |
| Vector3 (Vec3B) | 8.49 [8.18–8.90] | 6.90 [6.62–7.45] | 6.13 [5.98–6.31] | 5.59 [5.51–6.09] |
| PlayerData | 43.37 [42.64–45.90] | 26.55 [26.08–29.02] | 58.71 [57.28–59.91] | 33.58 [32.59–38.55] |
| WorldChunk | 154.15 [150.99–164.55] | 129.39 [121.55–132.68] | 189.43 [186.79–196.38] | 155.28 [153.02–182.68] |

### Read a complete message via `WireCodec<T>`

| Value | 4.0 JIT before | 4.0 JIT after | 4.0 NativeAOT before | 4.0 NativeAOT after |
| --- | ---: | ---: | ---: | ---: |
| int | 3.67 [3.62–9.50] | 1.84 [1.81–1.88] | 1.30 [1.29–1.33] | 1.56 [1.54–1.58] |
| Vector3 (Vec3B) | 7.84 [7.47–8.04] | 5.70 [5.67–5.89] | 1.83 [1.80–1.86] | 1.57 [1.56–1.83] |
| PlayerData | 47.84 [46.38–49.56] | 36.08 [35.36–45.28] | 50.86 [50.17–52.85] | 42.68 [42.06–45.44] |
| WorldChunk | 186.47 [179.30–192.79] | 166.58 [163.03–177.96] | 175.30 [167.04–191.10] | 166.09 [162.20–196.15] |

### Calculate size via `WireCodec<T>`

| Value | 4.0 JIT before | 4.0 JIT after | 4.0 NativeAOT before | 4.0 NativeAOT after |
| --- | ---: | ---: | ---: | ---: |
| int | 1.80 [1.78–1.81] | 1.55 [1.53–1.55] | 1.55 [1.53–1.59] | 1.03 [1.01–1.03] |
| Vector3 (Vec3B) | 2.16 [1.92–2.41] | 1.82 [1.78–1.84] | 1.05 [1.04–1.12] | 1.04 [1.03–1.06] |
| PlayerData | 6.68 [6.50–7.24] | 3.98 [3.90–4.35] | 15.47 [15.12–18.16] | 5.56 [5.29–5.88] |
| WorldChunk | 18.50 [17.97–20.09] | 6.13 [5.70–6.41] | 23.32 [22.79–24.28] | 8.14 [7.96–8.31] |

## Harness and direct generated calls

Public API cases pay for one `Action` invocation per operation. [Direct.cs](../SP.Measure/Direct.cs) puts the delegate outside the inner loop. An explicitly non-inlined wrapper calls the generated helper and validates the message. EMI performs the analogous serialization inside a much larger RPC. These timings exclude the RPC header, connection, buffer rental, scheduling and transport.

| Control | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT | B/op in 4.0 |
| --- | ---: | ---: | ---: | ---: |
| Empty Action | 1.55 [1.53–1.58] | 1.55 [1.54–1.56] | 1.04 [1.03–1.04] | 0 |
| Empty direct call | 1.03 [1.02–1.03] | 1.03 [1.01–1.03] | 0.84 [0.78–1.02] | 0 |
| Single int store as in a fixed RPC | — | 1.05 [1.03–1.07] | 1.30 [1.26–1.32] | 0 |

The common `Timing.Invoke` delegate loop uses [AggressiveOptimization](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.compilerservices.methodimploptions?view=net-10.0) together with `NoInlining`. This keeps dynamic PGO from specializing that shared loop on the first few callbacks. The callback bodies and codec implementations still undergo normal compilation.

The empty controls indicate the scale of loop and call overhead. Treat small differences near this floor cautiously. Inlining, return values and memory operations can change the surrounding machine code.

### Pack into an existing buffer by direct call

| Value | 4.0 JIT before | 4.0 JIT after | 4.0 NativeAOT before | 4.0 NativeAOT after |
| --- | ---: | ---: | ---: | ---: |
| int | 1.06 [1.04–1.31] | 1.07 [1.04–1.32] | 1.14 [1.10–1.34] | 1.28 [1.21–1.31] |
| Vector3 (Vec3B) | 1.43 [1.40–1.53] | 1.43 [1.39–1.69] | 1.62 [1.59–1.67] | 1.61 [1.59–1.63] |
| PlayerData | 20.96 [19.99–25.33] | 10.12 [9.86–15.53] | 25.26 [24.64–30.69] | 15.22 [14.02–19.67] |
| WorldChunk | 41.02 [39.02–44.78] | 25.23 [23.52–26.52] | 52.92 [52.13–55.76] | 37.04 [36.78–41.02] |

### Read a complete message by direct call

| Value | 4.0 JIT before | 4.0 JIT after | 4.0 NativeAOT before | 4.0 NativeAOT after |
| --- | ---: | ---: | ---: | ---: |
| int | 1.08 [1.05–1.31] | 1.16 [1.04–1.53] | 1.09 [1.05–1.13] | 1.29 [1.27–1.39] |
| Vector3 (Vec3B) | 5.43 [5.36–5.65] | 5.43 [5.42–5.49] | 5.69 [5.67–5.74] | 5.67 [5.65–5.74] |
| PlayerData | 40.89 [40.13–43.84] | 34.85 [34.05–35.48] | 48.31 [46.62–49.94] | 41.87 [41.23–52.49] |
| WorldChunk | 171.50 [164.43–183.39] | 165.25 [159.64–177.74] | 170.71 [163.97–176.68] | 165.14 [159.14–171.27] |

A fixed vector now uses the generated block helper. The player and chunk calls use the identity-free helper that a proxy can select for a single independent argument. In the previous build the direct wrappers called the general generated operations.

## Vector3 controls

Each control times a separate operation. Their medians overlap in the work they include and cannot be summed. The size of the three-float payload is 12 bytes. Its new managed array costs 40 bytes per write on this host.

| Control | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT | B/op in 4.0 |
| --- | ---: | ---: | ---: | ---: |
| Allocate a zeroed array | 4.79 [4.54–4.97] | 4.66 [4.49–5.13] | 4.83 [4.57–4.96] | 40 |
| Allocate via GC.AllocateUninitializedArray | — | 4.87 [4.76–5.33] | 4.83 [4.67–5.45] | 40 |
| Copy 12 prepared bytes into a ready buffer | 3.40 [3.13–3.46] | 3.30 [3.15–3.62] | 3.25 [3.10–3.40] | 0 |
| Check a fixed destination length | — | 1.56 [1.55–1.65] | 1.21 [1.15–1.25] | 0 |
| Take and verify 12 bytes via a cursor | — | 1.81 [1.56–1.84] | 1.32 [1.29–1.56] | 0 |

### Vector3 packed into a new array

| Control | 4.0 JIT | 4.0 NativeAOT | B/op in 4.0 |
| --- | ---: | ---: | ---: |
| Public call at a concrete site | 6.75 [6.53–7.68] | 5.63 [5.51–6.91] | 40 |
| Allocate a known length, then call checked Pack | 5.10 [5.03–5.44] | 5.84 [5.65–6.52] | 40 |
| Allocate and call the generated writer directly | 5.99 [5.89–6.38] | 5.31 [5.15–7.96] | 40 |

The typed allocating call changed from 8.58 to 6.75 ns in JIT. The new path uses the 12-byte constant directly. The old 4.0 path called the general allocating overload, which obtained the size, created the array and entered the separate checked writer. The new one writes the three fields directly into the array it just allocated. The managed cost is still 40 bytes. In this series 3.1 JIT takes 8.54 [8.29–9.40] ns. Timing differences from earlier reports include changes to warmup and the call site.

**A small regression.** For reading this vector through the concrete property, the NativeAOT median changed from 1.45 to 1.81 ns. The compiled callback shrank from 165 to 121 bytes. It now has one exact-length comparison in place of a lower-bound check followed by an end check. Both listings have three float loads and three stores and no calls on the successful path. The equivalent generic read changed from 1.83 to 1.57 ns. The listings alone do not establish the reason for the small timing difference.

## WorldChunk controls

The chunk contains the word `forest`, a 16 × 16 rectangular array of integers, 256 floats and three coordinates. The two maps carry 2,048 bytes. The buffer controls reuse existing memory. Both validation controls accept only this non-null ASCII fixture and verify lengths, element and memory limits, and the message boundary. The composable control also records instances. Production decoders accept the full schema and validate UTF-8.

| Control | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT | B/op in 4.0 |
| --- | ---: | ---: | ---: | ---: |
| Allocate int[16,16] | 84.76 [82.41–102.64] | 85.73 [82.81–87.49] | 59.37 [55.41–67.22] | 1064 |
| Allocate float[256] | 42.24 [40.25–44.32] | 43.29 [40.48–44.45] | 43.50 [40.33–45.95] | 1048 |
| Allocate owner, both maps and a six-character string | 140.72 [133.24–150.73] | 140.39 [133.19–158.04] | 116.48 [109.40–142.54] | 2208 |
| Copy both maps | 21.38 [20.61–22.61] | 20.96 [20.72–23.31] | 27.06 [26.51–29.49] | 0 |
| Check a composable message | — | 15.54 [15.24–23.96] | 17.82 [17.37–28.50] | 0 |
| Check an independent message | — | 6.17 [6.01–6.61] | 7.77 [7.59–7.91] | 0 |
| Read length and decode the biome string | — | 13.04 [12.80–14.43] | 16.49 [16.09–18.94] | 40 |

The full typed JIT read is 165.11 [159.28–180.12] ns. Creating a graph of the same shape alone takes 140.39 [133.19–158.04] ns. A standalone check takes 6.17 [6.01–6.61] ns. The production reader still accounts for the complete collection capacity before allocation. The [controls](../SP.Measure/Components.cs) are independent experiments.

The 3.1 JIT reader took 326.19 [314.96–377.60] ns in this run. The older 4.0 JIT build with the same driver took 189.52 [178.99–198.27] ns. Only the latter is the baseline for this 4.0 change. A new WorldChunk graph accounts for the same 2,208 managed bytes as the complete 4.0 read. A destination-reuse API would change the allocation and ownership contract. This decoder continues to return independent objects.

## How the generated code and the compiler interact

Source generation fixes the format, layout and possible aliases. Both compilers turn that C# into machine code. A second program without a stopwatch passed 257 distinct player values through a generic writer 16,000 times and then used a different codec. JIT with and without dynamic PGO and NativeAOT agreed on 4,112,000 players, 868,640,000 player bytes and a five-byte second message.

With profiling disabled, the Tier 1 listing of the generic loop contained calls to both `WireCodec<T>.Size` and `Pack`. With profiling enabled the optimized loop checked the type and included the array length, character count and overflow checks in a fast path for size. It kept the fallback and called the composite writer. This can happen in application code even without a benchmark. It explains a part of calling a generic `Size` followed by a write. The ordinary `Pack(value, destination)` measurement skips the size pass completely. Its improvement therefore also needs a different explanation, which can be seen directly in the writer. See the .NET team’s [explanation of dynamic PGO and guarded devirtualization](https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-8/).

The direct NativeAOT player writer previously called `WireWriter.Begin` twice, queried the array dimension and wrote the inventory and name. The new path uses fixed stores, a bulk copy and the string encoder. The identity map is absent by construction. The general writer accepting an existing context is still available.

### Code size for the direct wrappers

These are machine-code bytes of the named SP.Measure methods in separate diagnostic runs. A smaller method can call a shared helper, so the numbers describe just that body. NativeAOT lengths come from the matching executable and PDB. JIT lengths come from Tier 1 disassembly.

| Method | JIT before | JIT after | NativeAOT before | NativeAOT after |
| --- | ---: | ---: | ---: | ---: |
| WritePlayer | 3984 | 865 | 863 | 683 |
| ReadPlayer | 3301 | 642 | 1839 | 593 |

Inlining every helper made the optimizer leave extra calls at the end of large methods in the local trials. The selected writer shares string conversion, and the generated reader lets the compiler choose whether to inline collection reads. Keeping the variable object writer separate also lets the allocating overload reuse it. Small fixed entry points explicitly encourage inlining.

For this workload the generated C# grew from 21,162 to 39,437 bytes because the component and standalone APIs have separate implementations. The measured win-x64 SP.Measure executables were 1,829,376 and 1,808,384 bytes respectively, excluding symbols. These file sizes depend on the application and its reachable code.

## Run conditions

- Windows x64, Intel Xeon w5-2455X, 24 logical processors, .NET SDK 10.0.401, runtime 10.0.12. All binaries are Release. JIT used tiered compilation and dynamic PGO. Both NativeAOT builds used `OptimizationPreference=Speed`. The two ILC response files contained `--Ot`. The [final application chooses this option](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/optimizing).

- The [runner](../SP.Measure/Compare.ps1) ran one process at a time. It rotated the first configuration through all five positions. There were 50 accepted processes and 2,650 result rows. The OS selected the processor. Builds, tests and disassembly captures ran separately.

- Before each process a two-second host sample had to be at most 12% busy. A run above 12% plus one logical processor (16.17% total) was repeated. Observed host utilization was 4.48–11.95% before and 11.97–14.98% during accepted runs. There were 0 repetitions for high CPU usage. No results were removed based on elapsed time.

- The 3.1 driver emits 25 rows and each 4.0 driver emits 60. The two 4.0 builds use the same timing, input, typed-call and component source. The direct adapters target the generated operations of the corresponding build. The previous generator and runtime were captured from the working tree immediately before specialization.

- [Timing.cs](../SP.Measure/Timing.cs) calibrates batch length per operation. Nine loop averages are collected per process, with current-thread allocation counters outside each timed interval. The CSV also records the initial creation or first static access, and borrowed and owning reads. A zero initialization time can fall below timer resolution.

## Reproduce

Run from the repository root in PowerShell 7 with the .NET 10 SDK and Windows x64 NativeAOT tools. For the three shipping modes, use the following command on a quiet machine.

```powershell
./SP.Measure/Compare.ps1 -Rounds 10 -MaxBackgroundPercent 12 -ArtifactsPath ./measure-current -Results ./current.csv
```

For a five-way comparison add `-BaselineArtifactsPath ./measure-before`. That directory must contain the previous SP.Measure JIT build and NativeAOT publish using the same `--artifacts-path` layout. To reproduce the matched driver, copy `Program.cs`, `Typed.cs`, `Timing.cs` and `Components.cs` from SP.Measure to the earlier 4.0 checkout. Keep its matching Direct.cs. The runner also accepts an earlier 42-row baseline without the additional controls, leaving those rows absent.

```powershell
dotnet build ../before/SP.Measure/SP.Measure.csproj -c Release --artifacts-path ./measure-before
dotnet publish ../before/SP.Measure/SP.Measure.csproj -c Release -r win-x64 -p:PublishAot=true --artifacts-path ./measure-before
./SP.Measure/Compare.ps1 -Rounds 10 -MaxBackgroundPercent 12 -ArtifactsPath ./measure-current -BaselineArtifactsPath ./measure-before -Results ./comparison.csv
```

To inspect source use `dotnet build SP.Measure/SP.Measure.csproj -c Release -p:EmitCompilerGeneratedFiles=true --artifacts-path ./inspect` and find `SmartPackager.g.cs` under `inspect/obj/SP.Measure/release/generated`. The numbered helper names are internal to that root graph. Application code should use the named [public roots](Using4.md#generated-entry-points).

## Verification

Both runtimes matched the previous 4.0 output on 1,024 messages totaling 610,604 bytes. Six cross-runtime and culture checks matched all 18 [wire fixtures](fixtures-v4.hex). The [compiler checks](../SP.Diagnostics/Program.cs) inspect emitted methods, offsets and fallback choices. [Runtime tests](../SP.WireTests/StaticCodecTests.cs) exercise shared references, equivalent generic argument types, property access, malformed tags, truncated messages, nonzero lower bounds, element and memory limits. The same 4.0 wire schema worked across old and updated EMI peers in both directions over TCP and UDP.
