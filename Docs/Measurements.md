# SmartPackager measurements on .NET 10 before root specialization

**See the [release measurements](ReleaseMeasurements.md) for the short API, concrete codecs and mixed inputs. The [short string comparison](ShortNames.md) isolates the writer. See [generated operations](StaticGeneration.md) for the previous revision.** This page preserves the earlier 4.0 development build, its 250 ms warmup, Speed controls and CPU affinity experiment. The driver now warms each operation for 500 ms and reports separate calls through the concrete generated type.

On this machine, the public API packed an `int` into an existing buffer in **1.54 [1.51–1.55] ns** with 4.0 NativeAOT Speed, **2.52 [2.39–2.68] ns** with 4.0 JIT and **3.59 [2.89–3.86] ns** with 3.1 JIT. An empty call through the same delegate loop took 1.03 ns in NativeAOT. Treat differences of this magnitude as sensitive to call shape.

[Individual runs](measurements-v4.csv) · [Driver](../SP.Measure/Program.cs) · [Run the comparison](#reproduce) · [Wire format](Format4.md)

## Reading the tables

Each time is the **median [minimum–maximum] of nine independent process results**, in nanoseconds per operation unless stated otherwise. The endpoints describe the spread between processes. The NativeAOT control experiment and the pinned diagnostic run have their own process counts. The per-process CSV also gives the fastest and slowest loops within each process.

¹ Managed bytes per operation follow the timing column order. They include runtime object and array overhead. A dash means the implementation has no matching operation. Times are rounded after aggregation. The CSV retains three decimal places in nanoseconds. Sub-nanosecond digits describe loop averages, with no claim of equivalent precision for one call.

## Pack into an existing buffer

The output buffer was allocated before timing. Each call writes to that same buffer. Variable-size inputs can still cause internal allocations. The encoders receive identical values.

| Operation | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT Speed | Allocated B/op¹ |
| --- | ---: | ---: | ---: | ---: |
| int | 3.59 [2.89–3.86] | 2.52 [2.39–2.68] | 1.54 [1.51–1.55] | 0 / 0 / 0 |
| Vector3 (Vec3B) | 4.37 [3.69–4.40] | 3.46 [3.09–3.52] | 1.54 [1.53–1.55] | 0 / 0 / 0 |
| PlayerData | 67.63 [65.10–71.17] | 25.43 [24.55–27.40] | 27.68 [27.15–32.24] | 504 / 0 / 0 |
| WorldChunk | 97.31 [94.42–106.46] | 42.01 [40.42–44.33] | 56.42 [55.72–67.31] | 496 / 0 / 0 |

## Pack into a new array

Each timed call determines the required length, allocates a fresh `byte[]`, writes the value and returns the array. The result includes the work of the entire allocating API.

| Operation | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT Speed | Allocated B/op¹ |
| --- | ---: | ---: | ---: | ---: |
| int | 7.46 [7.02–8.18] | 7.07 [6.93–7.47] | 6.34 [6.13–6.53] | 32 / 32 / 32 |
| Vector3 (Vec3B) | 8.32 [7.93–8.59] | 8.13 [7.85–8.34] | 5.97 [5.81–6.03] | 40 / 40 / 40 |
| PlayerData | 133.30 [130.20–141.47] | 50.35 [48.69–57.44] | 56.68 [56.40–63.95] | 1248 / 264 / 264 |
| WorldChunk | 253.92 [246.77–261.56] | 149.43 [144.47–159.62] | 190.15 [186.98–196.32] | 3088 / 2112 / 2112 |

## Unpack

All inputs are complete prepacked messages. The decoded object graph owns its arrays.

| Operation | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT Speed | Allocated B/op¹ |
| --- | ---: | ---: | ---: | ---: |
| int | 4.87 [3.83–5.12] | 3.60 [3.56–3.86] | 1.29 [1.27–1.29] | 0 / 0 / 0 |
| Vector3 (Vec3B) | 9.26 [8.83–9.80] | 7.75 [7.34–7.99] | 1.55 [1.54–1.65] | 0 / 0 / 0 |
| PlayerData | 126.95 [119.12–147.09] | 54.89 [47.63–59.46] | 50.00 [48.81–56.84] | 1056 / 328 / 328 |
| WorldChunk | 311.89 [307.69–334.65] | 248.72 [245.37–272.56] | 172.16 [164.77–192.90] | 3752 / 2208 / 2208 |

The two 64 KiB cases consume the validated result length. A scoped view borrows the payload. The owned case allocates an array and copies 65,536 bytes once. Version 3.1 has no equivalent scoped view.

| Operation | 4.0 JIT | 4.0 NativeAOT Speed | Allocated B/op¹ |
| --- | ---: | ---: | ---: |
| Borrowed view | 1.807 [1.807–1.807] | 1.562 [1.465–1.562] | 0 / 0 |
| Owned array | 3704.736 [3501.270–3742.725] | 3633.887 [3439.111–3911.133] | 65560 / 65560 |

## Calculate size

| Operation | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT Speed | Allocated B/op¹ |
| --- | ---: | ---: | ---: | ---: |
| int | 2.05 [1.78–2.06] | 1.80 [1.78–1.80] | 1.80 [1.80–1.88] | 0 / 0 / 0 |
| Vector3 (Vec3B) | 1.82 [1.79–2.06] | 2.11 [1.90–2.32] | 1.03 [1.02–1.03] | 0 / 0 / 0 |
| PlayerData | 44.41 [43.30–45.37] | 6.58 [6.52–6.76] | 15.21 [14.99–15.61] | 456 / 0 / 0 |
| WorldChunk | 58.43 [56.93–64.09] | 17.27 [16.70–19.70] | 23.70 [23.57–25.19] | 456 / 0 / 0 |

## Encoded lengths

| Value | 3.1 wire bytes | 4.0 wire bytes |
| --- | ---: | ---: |
| int | 4 | 4 |
| Vector3 (Vec3B) | 12 | 12 |
| PlayerData | 264 | 240 |
| WorldChunk | 2,112 | 2,085 |
| 64 KiB owned | — | 65,541 |
| 64 KiB borrowed | — | 65,540 |

## How much does a call cost?

The empty delegate includes the loop and one `Action.Invoke` per operation. The empty static method uses a non-inlined call in a typed loop. Both targets have empty bodies. The timings are unadjusted. Subtracting either baseline can hide differences in inlining, register use and target dispatch.

| Operation | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT Speed | Allocated B/op¹ |
| --- | ---: | ---: | ---: | ---: |
| Empty delegate | 1.55 [1.53–1.55] | 1.55 [1.52–1.56] | 1.03 [1.02–1.06] | 0 / 0 / 0 |
| Empty static call | 1.03 [1.02–1.03] | 1.02 [1.01–1.03] | 0.78 [0.77–0.95] | 0 / 0 / 0 |

### Direct generated writes into an existing buffer

[Direct.cs](../SP.Measure/Direct.cs) calls the generated static method with a `WireWriter` and checks the final length. A non-inlined typed method models the entry into a proxy. The delegate for the entire loop runs once per batch. The last row uses the direct little-endian store emitted by EMI when all arguments are primitives. This experiment excludes connection lookup, renting memory, scheduling and transport.

| Operation | 4.0 JIT | 4.0 NativeAOT Speed | Allocated B/op¹ |
| --- | ---: | ---: | ---: |
| int | 1.29 [1.03–1.37] | 1.08 [1.04–1.20] | 0 / 0 |
| Vector3 (Vec3B) | 1.42 [1.36–1.52] | 1.60 [1.58–1.63] | 0 / 0 |
| PlayerData | 21.39 [20.32–34.91] | 24.86 [24.39–27.36] | 0 / 0 |
| WorldChunk | 40.44 [38.02–53.35] | 52.24 [51.99–54.17] | 0 / 0 |
| int, EMI primitive store | 1.04 [1.03–1.05] | 1.05 [1.03–1.11] | 0 / 0 |

### Direct generated reads

The same typed loops call the generated reader and `Finish()`. The driver compares the output bytes with the public codec outside each timed interval.

| Operation | 4.0 JIT | 4.0 NativeAOT Speed | Allocated B/op¹ |
| --- | ---: | ---: | ---: |
| int | 1.09 [1.06–1.30] | 1.10 [1.05–1.15] | 0 / 0 |
| Vector3 (Vec3B) | 5.43 [5.33–5.47] | 5.67 [5.62–5.69] | 0 / 0 |
| PlayerData | 40.61 [39.34–42.67] | 46.62 [45.72–47.39] | 328 / 328 |
| WorldChunk | 173.31 [164.00–178.86] | 166.11 [161.60–185.33] | 2208 / 2208 |

## Vector3 cost breakdown

The [vector](../SP.Benchmarks/BenchDataClasses.cs) is `Vec3B`, three `float` fields. Both versions use 12 wire bytes. Both allocate 40 managed bytes for a returned array. The existing-buffer path allocates zero. In a separate Tier 1 disassembly on this x64 host, the [3.1 allocating path](../SmartPackager/Packager.g.cs) used an 8-byte store and a 4-byte store. The [4.0 path](../SmartPackager/Wire/Contract.cs) reserved one span and wrote three floats directly. Both paths called the same runtime array allocation helper for this size. Neither used a temporary payload array. Version 4.0 also guarded the codec type, checked the writable span, verified the fixed size and checked the final length against the array.

### Independent controls

| Operation | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT Speed | Allocated B/op¹ |
| --- | ---: | ---: | ---: | ---: |
| Only new byte[12] | 4.61 [4.29–5.17] | 4.39 [4.22–4.60] | 4.62 [4.53–4.86] | 40 / 40 / 40 |
| Only a 12-byte copy into existing memory | 3.42 [2.83–4.43] | 3.22 [3.11–3.59] | 3.18 [3.09–3.26] | 0 / 0 / 0 |

| Operation | 4.0 JIT | 4.0 NativeAOT Speed | Allocated B/op¹ |
| --- | ---: | ---: | ---: |
| Only GC.AllocateUninitializedArray, 12 bytes | 4.59 [4.44–4.63] | 4.84 [4.64–5.53] | 40 / 40 |
| Only Take(12) and AssertSize | 1.80 [1.53–1.88] | 1.57 [1.54–1.60] | 0 / 0 |

### Vector3 packed into a new array

The known-size variant reuses the measured length and calls the checked span API. The direct variant allocates a 12-byte result, calls the generated writer and checks the final length. The ordinary allocating API additionally resolves the size through the codec.

| Operation | 4.0 JIT | 4.0 NativeAOT Speed | Allocated B/op¹ |
| --- | ---: | ---: | ---: |
| Public allocating API | 8.13 [7.85–8.34] | 5.97 [5.81–6.03] | 40 / 40 |
| Known size plus span API | 7.35 [6.91–20.37] | 5.54 [5.36–6.27] | 40 / 40 |
| Known size plus direct generated writer | 4.38 [4.31–5.77] | 5.31 [5.07–5.74] | 40 / 40 |

In these JIT runs the allocating medians were **8.32 ns in 3.1** and **8.13 ns in 4.0**. The process ranges overlap. The earlier slowdown did not repeat consistently. For 4.0 JIT the allocation control alone took 4.59 ns, and reserving and checking the output took 1.80 ns including the 1.55 ns delegate baseline. The 12-byte copy is a reference cost for an existing payload. Neither allocating path pays for a second copy.

Keeping the checked span API and supplying the size up front gave 7.35 ns. Run 8 took 20.37 ns for this control, while the other eight were between 6.91 and 7.44 ns. All nine are included. The typed direct variant took 4.38 ns with the same 40 B allocation. It changes dispatch, available constants and inlining at once. The cleanest way to avoid the allocation is to write directly into the caller's buffer.

## Reading WorldChunk

The `WorldChunk` input contains `"forest"`, a 16 × 16 rectangular `int[,]`, 256 `float` values and three coordinates. Both maps are bulk-copied on this little-endian machine, 1,024 bytes each. The 4.0 reader allocates 2,208 managed bytes. The two arrays account for 1,064 + 1,048 bytes, leaving 56 bytes for the object and 40 for its string.

| Operation | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT Speed | Allocated B/op¹ |
| --- | ---: | ---: | ---: | ---: |
| Allocate only int[16,16] | 85.51 [83.07–91.43] | 84.48 [82.38–87.02] | 59.36 [56.06–62.23] | 1064 / 1064 / 1064 |
| Allocate only float[256] | 41.10 [40.36–44.95] | 43.13 [40.92–44.67] | 43.45 [40.51–45.87] | 1048 / 1048 / 1048 |
| Allocate all four objects | 140.21 [132.78–149.98] | 137.67 [132.96–140.09] | 110.17 [108.65–125.10] | 2208 / 2208 / 2208 |
| Copy both maps into existing arrays | 20.48 [19.33–22.47] | 20.80 [18.51–21.75] | 27.30 [26.20–29.78] | 0 / 0 / 0 |

| Operation | 4.0 JIT | 4.0 NativeAOT Speed | Allocated B/op¹ |
| --- | ---: | ---: | ---: |
| Check fixture structure, limits and ASCII | 23.23 [22.91–24.50] | 23.72 [23.29–24.59] | 0 / 0 |
| Read the biome string, including allocation | 12.10 [11.67–12.62] | 15.28 [14.91–19.45] | 40 / 40 |
| Complete public read | 248.72 [245.37–272.56] | 172.16 [164.77–192.90] | 2208 / 2208 |
| Complete direct read | 173.31 [164.00–178.86] | 166.11 [161.60–185.33] | 2208 / 2208 |

With 4.0 JIT the full read took **248.72 [245.37–272.56] ns**. Creating a graph of the same shape alone took 137.67 ns. The rectangular array was the costliest individual allocation (84.48 ns). The maps have equal payload lengths, but the rectangular allocation took 2.0× as long as the one-dimensional allocation. In a separate Tier 1 disassembly the two generated array readers used `CORINFO_HELP_NEW_MDARR` and `CORINFO_HELP_NEWARR_1_VC` respectively, each followed by one `Memmove`.

Copying both maps took 20.80 ns and the structural check took 23.23 ns. Both allocated zero. The direct read still checks the input, consumes it completely and allocates the same 2,208 B. Its JIT median was 173.31 ns. The difference from the public call includes the calling pattern, JIT decisions and where the read occurs in the workload. It cannot be attributed to validation alone.

The shared JIT code for `WireCodec<T>.Unpack` depends on the order of the reference types. In the regular driver, `PlayerData` came first. Its vector reader appeared in the optimized method, with a virtual `Read` fallback for other codecs. In a separate diagnostic build with only the two calls swapped, that method instead contained the rectangular allocation and light-map reader for `WorldChunk`. Both versions kept the fallback. This establishes that the generated machine code changed. It does not isolate a time penalty for dispatch. The diagnostic build contributed no timings to the tables.

The [controls](../SP.Measure/Components.cs) run separately and overlap. The graph control creates the two arrays, a six-character string and the owner without decoding input. The copy control uses prebuilt payloads and existing destinations. The check control follows this non-null ASCII fixture, reuses reference-table entries, checks tags, nesting, lengths, the dimension product, collection budgets, slices and final consumption. It does not construct a result. The biome control includes decoding and allocating the string. These timings cannot be summed into a cost model for an arbitrary graph.

## Initialization

Time here is in **microseconds** for the first creation or static access to the four workload codecs. It excludes process startup and construction of the inputs. A zero interval means the clock could not resolve the work in this interval. Static initialization may also have been performed earlier.

| Operation | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT Speed | Allocated B/op¹ |
| --- | ---: | ---: | ---: | ---: |
| First codec access, µs | 64081.80 [62623.00–68160.50] | 378.70 [366.10–405.80] | 0.00 [0.00–0.10] | 403280 / 144 / 0 |

## What Speed changes in NativeAOT

This separate [six-round comparison](measurements-v4-speed.csv) alternated the order of the two 4.0 executables. The compiled method bodies in `SP.Measure` and `SmartPackager` matched at the IL level. After normalizing build paths, the only extra NativeAOT compiler option was `--Ot`. The executable grew from 1,664,512 to 1,819,648 bytes (+9.3%). Ratios divide the two medians. These twelve processes are separate from the main comparison.

### NativeAOT writes into an existing buffer

| Operation | NativeAOT default | NativeAOT Speed | Default / Speed |
| --- | ---: | ---: | ---: |
| int | 8.9945 [8.885–9.439] | 1.5435 [1.541–1.545] | 5.83× |
| Vector3 (Vec3B) | 9.5870 [9.422–10.314] | 1.5455 [1.533–1.551] | 6.20× |
| PlayerData | 31.0355 [30.865–33.311] | 27.4120 [27.116–27.960] | 1.13× |
| WorldChunk | 56.8120 [56.396–59.889] | 56.8020 [56.388–57.252] | 1.00× |

### NativeAOT packing into a new array

| Operation | NativeAOT default | NativeAOT Speed | Default / Speed |
| --- | ---: | ---: | ---: |
| int | 14.4670 [14.115–15.264] | 6.3140 [6.224–6.473] | 2.29× |
| Vector3 (Vec3B) | 16.0465 [15.664–17.234] | 5.9900 [5.865–6.034] | 2.68× |
| PlayerData | 57.1655 [56.244–61.582] | 56.3175 [54.927–57.779] | 1.02× |
| WorldChunk | 192.6560 [187.732–209.177] | 194.2735 [188.586–197.531] | 0.99× |

### NativeAOT controls and reads

| Operation | NativeAOT default | NativeAOT Speed | Default / Speed |
| --- | ---: | ---: | ---: |
| Empty delegate | 1.0305 [1.023–1.036] | 1.0325 [1.027–1.100] | 1.00× |
| Empty static call | 1.1000 [0.784–1.116] | 0.7995 [0.774–1.110] | 1.38× |
| int read | 9.2695 [9.217–9.457] | 1.2895 [1.262–1.413] | 7.19× |
| Vector3 read | 14.2585 [14.133–14.636] | 1.5725 [1.557–1.610] | 9.07× |
| WorldChunk read | 190.2160 [185.065–242.502] | 174.2170 [166.489–180.646] | 1.09× |

In this paired run `Speed` reduced the median for `int` in an existing buffer from **8.99 to 1.54 ns**. The same change for an allocating `int` pack was 14.47 to 6.31 ns. The allocation size stayed at 32 B. The difference on a much larger value was small for existing-buffer writes. Both WorldChunk medians were about 57 ns.


## Effect of pinning the process

In a [separate three-round diagnostic](measurements-v4-affinity.csv), `-Cpu 10` constrained the **whole process**, including runtime threads, to one logical processor. All three builds used the same binaries and host-load thresholds as the main series. The shortest JIT measurements varied sharply even between timed loops after warmup. This experiment is shown separately because the scheduling policy changes runtime behavior.

| Diagnostic only | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT Speed |
| --- | ---: | ---: | ---: |
| int, existing buffer | 21.493 [21.403–21.947] | 2.523 [2.519–2.633] | 1.544 [1.538–1.545] |
| int read | 39.550 [38.814–40.324] | 35.177 [34.357–35.573] | 1.287 [1.277–1.287] |
| WorldChunk read | 346.912 [322.388–689.844] | 181.470 [179.291–274.417] | 164.551 [164.047–170.032] |

For example, the 4.0 JIT median for reading an `int` was 35.18 ns with process affinity and 3.60 ns under normal scheduling. NativeAOT did not exhibit a comparable change on this operation. The data are compatible with differences in when JIT compilation finishes. The measurements alone do not identify which tier ran each individual loop.

## Measurement conditions

- Intel Xeon w5-2455X, 24 logical processors, Windows x64, .NET SDK 10.0.401, runtime 10.0.12. All binaries are Release. Both JIT configurations use tiered compilation. [SP.Measure31](../SP.Measure31/SP.Measure31.csproj) and [SP.Measure](../SP.Measure/SP.Measure.csproj) compile the same driver against the 3.1 reference and 4.0 implementation respectively. The generated writer and reader controls are specific to 4.0.
- The [runner](../SP.Measure/Compare.ps1) launches one process at a time and rotates the starting position each round. Each of the three configurations runs first, second and third three times. The main and paired comparisons use the default OS scheduler without processor affinity. Other development workloads were stopped before measuring. No builds or test suites ran alongside any of the comparisons. No result within either series was discarded because of its timing.
- The Windows load check samples `GetSystemTimes` over two seconds before starting each process. The threshold is 12% total host CPU. During a run the threshold is 12% plus one logical processor (16.17% total here). An earlier unpinned attempt with a 5% pre-run threshold accepted no processes. All reported configurations use the same 12% threshold. A run over this limit is repeated in full. CPU figures cover the entire host, including the benchmark. The main series measured 3.77–10.86% before launching and 8.99–15.80% during execution. The paired series measured 4.75–11.43% before launching and 9.89–16.08% during execution. There were 3 retries in the main series and 0 in the paired series. All three retries were for the round 9 NativeAOT process, at 27.62%, 18.78% and 18.73% CPU.
- Each operation in this run warmed up for at least 250 ms, adapting the number of iterations to target approximately 5–20 ms per loop. The range is 1,024 to 16,777,216 iterations, capped at 2,048 for the 64 KiB cases. Each process reports the median of nine timed loops. `MinLoopNs` and `MaxLoopNs` in the CSV refer to these loops within a process. Allocation is the median change in `GC.GetAllocatedBytesForCurrentThread()` per operation across those loops. Initialization is sampled once per process.
- The public measurements use a shared delegate loop compiled without tiered specialization to prevent biases from dispatch guards for early callbacks. This setting applies only to the loop. The direct cases use typed loops. Both include the call into the workload. Wall-clock time includes any GC work in the interval.
- The same inputs are used in each process. The vector is (10, 0, −5). `PlayerData` has a ten-character ASCII name and 50 inventory integers. `WorldChunk` has a fixed random seed of 42 for heights. The 3.1 reference includes the .NET 10 port's complete stream reads and `NonSerializedAttribute` check. The timed paths use byte arrays and spans.

## Reproduce

From the repository root in PowerShell 7 with the .NET 10 SDK and Windows x64 NativeAOT build tools, run the following. Choose a quiet host. The Windows CPU check is opt-in. Omit `-Cpu` for default scheduling. The wait limit applies to each process.

```powershell
./SP.Measure/Compare.ps1 -Rounds 9 -Runtime win-x64 -MaxBackgroundPercent 12 -MaxWaitSeconds 10800 -ArtifactsPath ./artifacts/speed -Results ./measurements.csv
```

For NativeAOT, the **final executable project** sets `<OptimizationPreference>Speed</OptimizationPreference>`. A referenced library cannot select that option for a consumer. The benchmark project sets it explicitly. To compare against the compiler default, reuse the published executable from the preceding command and publish a second copy with an empty global property.

```powershell
dotnet publish SP.Measure/SP.Measure.csproj -c Release -r win-x64 -p:PublishAot=true -p:OptimizationPreference= --artifacts-path ./artifacts/control
./SP.Measure/Compare.ps1 -Rounds 6 -MaxBackgroundPercent 12 -MaxWaitSeconds 10800 `
    -NativeBinary ./artifacts/speed/publish/SP.Measure/release_win-x64/SP.Measure.exe `
    -ControlBinary ./artifacts/control/publish/SP.Measure/release_win-x64/SP.Measure.exe `
    -Results ./measurements-speed.csv
```

The [compatible-mode suite](../SP.Benchmarks/PackBenchmarks_Compatible.cs) covers the 3.1-only format separately. Run it with `dotnet run -c Release --project SP.Benchmarks -- --filter '*Compatible*'`.

## Verification outside the timer

Each process checks sizes, encoded bytes and round trips. The 4.0 driver also rejects short and overlong messages, short vector output, and a collection budget one byte below the two maps' combined size. The exact budget succeeds. The timed production reads retain all input checks.

The [fixture test](../SP.Probe/Test-Wire.ps1) passed in both directions with 18 inputs, including private fields, shared references and cycles. JIT wrote under `ru-RU` and NativeAOT read under `tr-TR`. NativeAOT wrote under `fr-FR` and JIT read under `en-US`. Both builds matched the [checked-in bytes](fixtures-v4.hex) and reported zero allocation for 100,000 warm vector writes to an existing buffer. The [diagnostic driver](../SP.Diagnostics/Program.cs) also checked 12 invalid compilations.

[Usage](Using4.md#nativeaot-publishing) · [Wire format](Format4.md) · [Overview](../README.md)
