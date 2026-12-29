# PlayerData under .NET 10 JIT and NativeAOT

**See [the updated string writer](ShortNames.md) and [the release measurements](ReleaseMeasurements.md) for PlayerData.** This report describes the preceding version of that writer.

This [separate probe](../SP.Measure.Player/Program.cs) tests whether the improvement depends on a single input, a delegate per call, dynamic profiling or the instruction set available during publishing. Its timings belong together. See [the main comparison](StaticGeneration.md) for the 3.1 reference, ten runs of SP.Measure, the full allocation breakdown and disassembly observations.

Cells give the **median [minimum–maximum] in nanoseconds per message** from 6 fresh processes. The [raw observations](measurements-player-controls.csv) contain loop ranges, allocation and CPU samples. “Before” and “after” refer to the two 4.0 builds. Both use the same representation.

## Changing input on every call

One cycle visits 257 different players with 65 Cyrillic names, 192 ASCII names, different positions and zero to 90 inventory items. One cycle contains 54,290 bytes. Each player has its own output buffer. The inner loop calls the generated public property directly and stores all results. After each measurement the program checks all 257 outputs against bytes written independently with `BinaryWriter`. The CSV records −1 for the variable message length.

### Existing buffers

| Workload | JIT before | JIT after | NativeAOT before | NativeAOT after |
| --- | ---: | ---: | ---: | ---: |
| Write | 25.18 [24.54–27.79] | 16.44 [15.54–19.26] | 34.01 [32.65–35.04] | 22.13 [21.08–22.68] |
| Measure and write an exact-size body | 25.87 [24.94–29.87] | 17.83 [17.63–18.61] | 46.16 [45.31–46.99] | 25.22 [24.43–25.91] |

The second row calls the generated size and write helpers in a non-inlined wrapper with a bounded span and a size assertion. It models serialization inside an RPC and excludes transport and scheduling.

### New arrays

| Workload | JIT before | JIT after | NativeAOT before | NativeAOT after |
| --- | ---: | ---: | ---: | ---: |
| Allocate and write | 45.52 [42.44–49.48] | 32.44 [31.24–40.49] | 67.52 [65.72–73.67] | 40.19 [39.54–44.18] |

### Reading

| Workload | JIT before | JIT after | NativeAOT before | NativeAOT after |
| --- | ---: | ---: | ---: | ---: |
| Decode the whole message | 50.92 [49.91–70.18] | 44.18 [43.41–49.68] | 65.89 [60.79–67.22] | 47.84 [46.91–48.54] |

For this sequence, the median time to write into existing buffers changed by −34.7% with JIT and −34.9% with NativeAOT. Both writes allocate zero managed bytes. Read time changed by −13.2% and −27.4% respectively.

## What remains in the writer

These next comparisons use one player per test and one delegate invocation per operation. The default name is *Player_One*. The UTF-8 case uses *Игрок*, with the same ten encoded bytes. The two nullable fields retain their lengths or tags when absent. All five player variants use the same call site. The values in each row include the work of the entire operation and should be compared within that row.

### Existing buffers and sizing

| Workload | JIT | JIT without dynamic PGO | NativeAOT | NativeAOT for this CPU |
| --- | ---: | ---: | ---: | ---: |
| Empty delegate | 1.55 [1.55–1.55] | 1.55 [1.53–1.56] | 1.03 [1.03–1.04] | 1.03 [1.03–1.04] |
| Calculate size | 4.12 [4.04–4.13] | 5.03 [4.98–5.07] | 4.43 [4.30–4.76] | 4.88 [4.62–5.14] |
| Write both fields, 240 B | 10.31 [10.17–10.40] | 13.32 [13.12–13.43] | 15.49 [15.10–16.47] | 13.91 [13.80–13.95] |
| Write Cyrillic name, 240 B | 18.67 [18.47–18.85] | 20.85 [20.33–21.92] | 22.28 [22.08–23.02] | 21.24 [20.98–21.74] |
| Null name, 230 B | 7.33 [7.14–7.44] | 7.37 [7.31–7.47] | 9.02 [8.62–9.25] | 7.68 [7.48–7.93] |
| Null inventory, 36 B | 7.48 [7.43–7.61] | 9.49 [9.44–9.55] | 10.93 [10.71–11.43] | 10.56 [10.37–10.58] |
| Both null, 26 B | 4.88 [4.66–4.94] | 4.05 [3.96–4.11] | 4.40 [4.20–4.51] | 4.17 [4.11–4.27] |
| Measure and write, 240 B | 12.61 [12.53–13.14] | 16.66 [16.40–17.64] | 18.39 [17.61–18.53] | 16.93 [16.68–17.24] |

### Text and inventory in existing buffers

The name and inventory roots include length or presence framing. The raw controls below them convert or copy only the contents. Their cost depends on the surrounding code, destination and compiler.

| Workload | JIT | JIT without dynamic PGO | NativeAOT | NativeAOT for this CPU |
| --- | ---: | ---: | ---: | ---: |
| Measure the name | 3.76 [3.63–4.10] | 4.37 [4.10–4.38] | 4.20 [3.92–4.37] | 3.57 [3.44–3.65] |
| Write the name, 14 B | 5.48 [5.42–5.65] | 8.29 [8.10–8.53] | 9.69 [9.36–10.26] | 9.34 [9.22–9.84] |
| Ascii.FromUtf16, 10 B | 3.93 [3.66–4.63] | 6.38 [6.33–6.58] | 5.27 [5.12–5.97] | 5.19 [5.15–5.27] |
| Strict UTF8Encoding.GetBytes, 10 B | 5.50 [5.25–6.05] | 7.58 [7.42–7.81] | 6.52 [6.44–6.57] | 6.51 [6.45–6.54] |
| Write inventory, 205 B | 5.35 [4.60–6.07] | 5.81 [5.25–6.20] | 6.21 [6.01–6.39] | 6.14 [6.02–6.31] |
| Copy raw integers, 200 B | 4.70 [4.06–5.10] | 4.83 [4.75–4.92] | 5.34 [5.18–5.41] | 4.93 [4.64–5.21] |

### New arrays

| Workload | JIT | JIT without dynamic PGO | NativeAOT | NativeAOT for this CPU |
| --- | ---: | ---: | ---: | ---: |
| Allocate and write, 240 B | 27.18 [26.59–29.11] | 31.47 [30.59–36.20] | 34.06 [32.01–36.10] | 30.88 [30.61–31.39] |

### Reading

| Workload | JIT | JIT without dynamic PGO | NativeAOT | NativeAOT for this CPU |
| --- | ---: | ---: | ---: | ---: |
| Read player | 36.14 [35.57–37.42] | 37.85 [37.23–38.53] | 41.92 [41.08–44.54] | 42.22 [40.10–44.63] |
| Read name | 13.95 [13.74–14.67] | 17.76 [17.20–18.59] | 15.78 [15.61–16.06] | 16.28 [15.75–17.21] |
| Read inventory | 18.93 [18.39–19.39] | 18.94 [18.16–28.47] | 20.79 [20.33–20.96] | 19.79 [19.54–21.15] |

## Interpreting the difference

For the single 240-byte ASCII player, the NativeAOT median minus the JIT median was +5.18 ns per write. Without a name this difference was +1.69 ns. Without an inventory it was +3.45 ns. With neither field it was −0.48 ns. These are differences between medians of whole operations. They do not isolate an exact cost for any one instruction.

For the same full player, disabling dynamic PGO changed the JIT median by +3.01 ns. Compiling NativeAOT specifically for the build CPU changed its median by −1.58 ns. For the changing input the corresponding differences were +0.53 and −1.10 ns.

The largest difference among the two isolated field writers here is the name (+4.21 ns versus +0.86 ns for the inventory). With both fields absent, the fixed header and vector alone do not reproduce the slowdown. The compiler settings affect the repeated ASCII input and the sequence of different players by different amounts. Neither control closes the gap on both workloads.

### Compiler controls on the changing input

| Workload | JIT | JIT without dynamic PGO | NativeAOT | NativeAOT for this CPU |
| --- | ---: | ---: | ---: | ---: |
| Existing buffers | 16.44 [15.54–19.26] | 16.97 [16.40–17.83] | 22.13 [21.08–22.68] | 21.03 [20.95–21.22] |
| Measure and write | 17.83 [17.63–18.61] | 20.30 [20.10–21.41] | 25.22 [24.43–25.91] | 23.60 [22.90–26.66] |

#### New arrays

| Workload | JIT | JIT without dynamic PGO | NativeAOT | NativeAOT for this CPU |
| --- | ---: | ---: | ---: | ---: |
| Allocate and write | 32.44 [31.24–40.49] | 39.34 [37.94–40.47] | 40.19 [39.54–44.18] | 38.26 [37.07–40.01] |

#### Reading

| Workload | JIT | JIT without dynamic PGO | NativeAOT | NativeAOT for this CPU |
| --- | ---: | ---: | ---: | ---: |
| Read | 44.18 [43.41–49.68] | 50.36 [49.33–51.13] | 47.84 [46.91–48.54] | 51.69 [49.62–55.71] |

The optimized JIT listing for `WireWriter.Encode` in SP.Measure has the ASCII conversion in its body. The win-x64 NativeAOT listing calls `Ascii.FromUtf16`. Both call the string encoder and a bulk memory copy in the ordinary full-player path. The message schema determines the order, offsets and reference checks. The compiler still chooses how to implement runtime-dependent length checks, conversion and copying.

### Inside the conversion

In separate diagnostic runs of this same probe, the Tier 1 listing of `WireWriter.Encode` with dynamic PGO contained the conversion itself, including `vpackuswb`, and no call to `Ascii.FromUtf16`. Its method body was 1,311 bytes. With dynamic PGO disabled it was 318 bytes and called `Ascii.FromUtf16`, which in turn called `NarrowUtf16ToAscii`. The default NativeAOT and CPU-specific binaries retained both calls as well, with 625-byte and 610-byte `Encode` bodies. These byte counts describe the body of each method. The ASCII path can therefore differ even when the generated field stores are identical. Switching PGO affects the entire application, so the 3 ns difference on one input cannot be attributed to just two calls.

To inspect this independently, set `DOTNET_JitDisasm` to `SmartPackager.WireWriter:Encode System.Text.Ascii:FromUtf16` in a temporary process and send `DOTNET_JitStdOutFile` to a new file for each JIT run. Compare the final Tier 1 bodies. Keep diagnostic runs separate from timed runs. The [runtime team describes how a type profile can affect inlining](https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-8/).

### Alternate string encoders

An exploratory three-process check per configuration compared the current ASCII prefix plus strict UTF8Encoding fallback, a strict `Utf8.FromUtf16` call on the full input, and that same conversion restricted to the suffix after an ASCII prefix. The following numbers come from separate copies of the diagnostic project and include no changes to the library builds in the main report. All three passed tests for truncated destinations, invalid surrogate sequences and ASCII prefix lengths from 0 to 144.

#### Existing buffers on NativeAOT

| Input | Current | Full UTF-8 conversion | UTF-8 suffix |
| --- | ---: | ---: | ---: |
| ASCII name | 15.13 [15.07–15.14] | 16.55 [16.42–17.12] | 14.92 [13.82–14.96] |
| Cyrillic name | 22.20 [22.19–22.24] | 19.37 [19.28–19.40] | 23.72 [23.71–23.74] |
| Changing input | 21.14 [21.14–21.20] | 22.71 [22.54–22.90] | 21.13 [21.06–21.52] |

Converting the entire string reduced time on the Cyrillic example and cost more on the ASCII and mixed cases. Changing just the suffix conversion left the mixed workload within the range of the current implementation and slowed the Cyrillic case. The current encoder was retained. See [process timings for the string experiment](measurements-player-strings.csv).

## Reproduce

The machine, release settings, 500 ms warmup, nine timed batches, timer and CPU policy match the [main comparison](StaticGeneration.md#run-conditions). The six configurations rotate through all positions across 6 rounds. Host load ranged from 4.38–11.83% before to 10.55–16.03% during runs. There were 36 accepted processes, 4 repeats for host load and 792 data rows. The no-PGO control uses the same JIT binary with tiering enabled. All NativeAOT publishes request Speed.

From the repository root in PowerShell 7 on Windows x64, compile before measuring. Run one command at a time on an idle host. Direct the output of each measurement to a separate file if comparing multiple runs.

```powershell
$project = './SP.Measure.Player/SP.Measure.Player.csproj'
dotnet build $project -c Release --artifacts-path ./jit
dotnet publish $project -c Release -r win-x64 -p:PublishAot=true --artifacts-path ./portable
dotnet publish $project -c Release -r win-x64 -p:PublishAot=true -p:IlcInstructionSet=native --artifacts-path ./cpu
$prior = $env:DOTNET_TieredPGO
$priorTiers = $env:DOTNET_TieredCompilation
try {
    $env:DOTNET_TieredCompilation = '1'
    $env:DOTNET_TieredPGO = '1'
    dotnet ./jit/bin/SP.Measure.Player/release/SP.Measure.Player.dll
    ./portable/publish/SP.Measure.Player/release_win-x64/SP.Measure.Player.exe
    $env:DOTNET_TieredPGO = '0'
    dotnet ./jit/bin/SP.Measure.Player/release/SP.Measure.Player.dll
    ./cpu/publish/SP.Measure.Player/release_win-x64/SP.Measure.Player.exe
}
finally {
    $env:DOTNET_TieredPGO = $prior
    $env:DOTNET_TieredCompilation = $priorTiers
}
```

For the earlier source comparison, the public API cases infer the codec type from the public root. That property returns the base type in the earlier build and the generated type in the updated one. Both versions validate the resulting length in the exact-sized body path.

The local CPU publish is a diagnostic control. It requires compatible CPU features and is excluded from all distributed packages. See [the NativeAOT optimization notes](https://github.com/dotnet/runtime/blob/main/src/coreclr/nativeaot/docs/optimizing.md). To run the same probe against the earlier 4.0 source, supply `-p:PreviousGenerator=true` and `-p:SmartPackagerRoot=ABSOLUTE_PATH_TO_OLD_REPO` to the build or publish command, using a distinct artifacts directory. The conditional changes only the names used in the direct RPC wrapper.
