# Writing short strings and PlayerData on .NET 10

[Release measurements](ReleaseMeasurements.md) cover the current `Packager` API and both JIT and NativeAOT.

The two builds in the first comparison use the same generator, schema and test harness. Only the string writer differs in the production codec. The earlier [generator comparison](StaticGeneration.md) and [analysis of dynamic PGO](PlayerData.md) describe the starting point.

All timing cells show **median [minimum–maximum] ns per operation** across six fresh processes for each configuration. The brackets describe the observed process medians. One process warms each case for at least 500 ms and reports the median of nine batch averages. The CSV files also contain the extremes within each process. Empty-call timings are included as controls. All times are unadjusted.

## What changed

[WireWriter.String](../SmartPackager/Wire/WireWriter.cs) reserves a four-byte length field. A short ASCII prefix has exactly one output byte for every UTF-16 code unit. The writer uses that fact in two cases.

- Below eight code units, the scalar loop writes ASCII directly. At the first other code unit it hands the remaining suffix to strict UTF-8 conversion.
- For eight through sixteen code units on hardware with accelerated `Vector128`, the first and last eight lanes cover the input. The writer checks for bits outside ASCII across both vectors before narrowing. Where the two stores overlap, both store the same bytes. With non-ASCII text the complete string goes through strict UTF-8 conversion.

These two paths require room for at least one byte per code unit. The standard ASCII-prefix conversion handles other lengths, short destinations and the vector case on hardware without acceleration. The UTF-8 converter still validates the remaining capacity and the UTF-16 input. Null still has length −1. No character set or length restriction was added to the schema.

## PlayerData in an existing buffer

The full ASCII player occupies 240 bytes. Its ten-character name and the five-character Cyrillic name both use ten bytes in UTF-8. Each changing-input series cycles through 257 distinct players, alternating inventory lengths, positions and names. Each player has its own output buffer. The harness independently constructs and verifies all 54,290 bytes in the set. [Raw observations](measurements-short-names.csv) include controls for the individual fields.

| Case | Before JIT | Updated JIT | Before NativeAOT | Updated NativeAOT |
| --- | ---: | ---: | ---: | ---: |
| One ASCII player | 10.31 [10.29–10.43] | 9.49 [9.33–9.89] | 15.23 [14.88–16.25] | 11.29 [11.15–11.84] |
| One Cyrillic player | 18.98 [18.17–20.02] | 16.00 [15.41–16.48] | 22.26 [21.89–24.53] | 20.54 [20.46–21.10] |
| One player without a name | 7.06 [6.90–7.16] | 7.33 [6.98–7.43] | 8.82 [8.46–8.97] | 8.90 [8.38–9.76] |
| One ASCII player, measure and write | 12.52 [12.26–13.49] | 11.41 [11.24–11.87] | 17.40 [17.18–21.00] | 15.13 [14.61–17.14] |
| Changing input | 15.48 [15.18–16.45] | 14.94 [14.49–15.79] | 21.32 [20.66–23.08] | 18.10 [17.54–28.82] |
| Changing input, measure and write | 17.30 [16.89–18.86] | 16.62 [16.34–18.64] | 24.49 [24.20–24.88] | 21.08 [20.66–22.08] |

For one ASCII player, the median write time changed by -7.9% with JIT and -25.9% with NativeAOT. The updated NativeAOT median was +1.80 ns relative to JIT.

For changing input, the median write time changed by -3.5% with JIT and -15.1% with NativeAOT. The updated NativeAOT median was +3.16 ns relative to JIT.

With the changing inputs, five of the six updated NativeAOT process medians were below 19 ns. The remaining 28.82 ns measurement passed the same CPU check and is included. The observed ranges overlap. The gain for the single ASCII player does not predict the timing of every player or the cost of sending one over a network.

### Other names in an existing buffer

| Case | Before JIT | Updated JIT | Before NativeAOT | Updated NativeAOT |
| --- | ---: | ---: | ---: | ---: |
| Empty | 9.33 [9.28–10.27] | 8.45 [8.21–8.57] | 15.21 [14.50–21.02] | 11.47 [10.82–17.14] |
| 3 ASCII | 10.17 [9.77–14.66] | 9.35 [9.06–9.84] | 15.61 [14.91–15.72] | 11.52 [10.92–12.38] |
| 7 ASCII | 10.44 [9.90–15.31] | 11.38 [10.74–14.32] | 15.56 [14.84–16.74] | 12.44 [12.25–13.21] |
| 8 ASCII | 10.16 [9.89–14.39] | 9.56 [9.48–9.99] | 16.02 [15.01–21.40] | 12.30 [11.40–13.00] |
| 16 ASCII | 11.00 [10.85–14.05] | 9.48 [9.19–9.59] | 15.58 [15.20–16.48] | 11.90 [11.58–13.42] |
| 17 ASCII | 11.62 [11.29–12.38] | 12.55 [11.73–14.64] | 16.14 [15.99–17.08] | 17.00 [15.86–18.23] |
| 96 ASCII | 14.52 [13.41–17.29] | 14.41 [13.24–15.94] | 20.33 [19.85–21.12] | 20.41 [19.88–22.99] |
| Иван Петров | 21.89 [20.70–24.34] | 18.65 [18.25–19.88] | 25.43 [24.97–28.46] | 24.27 [23.44–24.77] |
| Player_0123🙂 | 18.54 [17.94–19.16] | 17.14 [16.09–18.25] | 22.96 [21.95–27.29] | 22.53 [20.69–25.30] |
| 64 Cyrillic | 43.69 [42.33–48.47] | 42.92 [41.91–44.77] | 48.59 [48.27–51.97] | 50.24 [48.38–51.83] |

The seven-character scalar case cost 0.94 ns more in the JIT median and 3.12 ns less with NativeAOT. The first length beyond the vector path, 17 characters, was about 0.9 ns slower in both medians. At 96 characters, median differences were under 0.2 ns. For 64 Cyrillic characters the NativeAOT median increased by 1.65 ns. For each slowdown listed here the ranges overlap between revisions. The seven-character NativeAOT ranges are separate. The gains were clearest in the 8–16 character ASCII cases, including `Player_One`.

### PlayerData packed into a new array

| Case | Before JIT | Updated JIT | Before NativeAOT | Updated NativeAOT |
| --- | ---: | ---: | ---: | ---: |
| One ASCII player | 26.34 [25.23–27.58] | 25.38 [25.06–28.62] | 32.40 [31.46–33.40] | 28.57 [28.15–33.48] |
| Changing input | 31.26 [30.41–34.55] | 29.66 [29.02–32.84] | 39.57 [37.47–41.24] | 36.20 [35.37–39.87] |

### Reading PlayerData

| Case | Before JIT | Updated JIT | Before NativeAOT | Updated NativeAOT |
| --- | ---: | ---: | ---: | ---: |
| One ASCII player | 35.98 [34.65–42.12] | 35.18 [34.37–36.08] | 42.38 [40.76–43.45] | 41.58 [40.77–45.74] |
| Changing input | 44.89 [43.39–51.23] | 43.80 [42.47–44.63] | 47.65 [46.45–49.61] | 47.83 [46.62–50.77] |

Reading uses the existing reader. Any movement in these control rows includes runtime and measurement variation. The 257-player cases have a loop inside the timer without a delegate per player. With a single player, each iteration calls a delegate.

The [probe](../SP.Measure.Player/Program.cs) ran with `--names`. Total system CPU usage before each process was 4.61–11.60%. Estimated background usage during a process was 6.87–11.12%. 24 processes passed the load check, with 0 retries. See [process timings](measurements-short-names.csv).

## What is the runtime optimizing?

The [control runs](measurements-short-controls.csv) use the updated source for all four columns. For the JIT control, dynamic profile-guided optimization (PGO) is disabled for the whole process while compilation in tiers remains enabled. For the NativeAOT control, the executable is published with `IlcInstructionSet=native` on this machine. That binary may require instructions missing on other machines. Both native builds use `OptimizationPreference=Speed`.

Disassembly of the writer itself shows the narrowing operation inside `WireWriter.EncodeShort`. Both versions of the optimized JIT code for this CPU contain `vpmovwb`. The standard NativeAOT executable uses `packuswb` after the test for ASCII. With the CPU-specific target the native method uses two `vpmovwb` instructions, just as the JIT does. The old implementation called the general ASCII converter for the same input. A native executable can be optimized in advance and still use a different instruction sequence. This comparison does not isolate a single instruction. The JIT can optimize both the measurement loop and the code it calls.

The JIT listings were collected separately from the timing runs. The loop for the changing players still calls `Codec_Player.Pack(PlayerData, Span<byte>)` and the loop for measuring and writing still calls `Frame`. The latter method has `NoInlining` so its body can be inspected independently. With PGO enabled, the Tier 1 body of `Frame` has 1,326 bytes of code here and calls the ASCII validator and the inventory copy. The JIT has inlined `StringSize`. With PGO disabled it has 1,197 bytes and calls `StringSize` as a separate method. Standard NativeAOT also calls `StringSize` in the 914-byte body of `Frame`. Code size includes the failure paths. A larger method can still take less time on a particular path.

The Tier 1 listing labels both `Frame` and `EncodeShort` with `Synthesized PGO` when PGO is enabled. This establishes that compilation of the serializer changed. It cannot establish how much time came from collected profiles, instruction selection or different decisions in the benchmark loop. The comparison with a new array includes sizing as well as writing. The ordinary supplied-buffer pack only writes.

| Existing buffer | JIT | JIT without dynamic PGO | NativeAOT | NativeAOT CPU target |
| --- | ---: | ---: | ---: | ---: |
| Empty delegate | 1.53 [1.52–1.54] | 1.54 [1.52–1.57] | 1.02 [1.01–1.04] | 1.02 [1.01–1.03] |
| Name only, write | 4.59 [4.50–4.66] | 5.01 [4.98–5.11] | 5.83 [5.56–6.51] | 5.68 [5.27–5.84] |
| One ASCII player | 9.36 [9.31–13.84] | 10.32 [10.24–10.41] | 11.29 [11.13–11.70] | 11.27 [11.09–11.40] |
| One Cyrillic player | 15.98 [15.66–18.29] | 17.85 [17.67–20.61] | 20.56 [20.43–21.09] | 18.52 [18.22–18.73] |
| One ASCII player, measure and write | 11.62 [11.36–11.95] | 13.58 [13.22–17.47] | 14.83 [14.48–16.37] | 13.80 [13.62–13.88] |
| Changing input | 14.43 [14.03–15.72] | 15.50 [15.19–24.90] | 18.17 [17.80–18.56] | 16.57 [16.30–17.38] |
| Changing input, measure and write | 16.47 [16.14–18.04] | 18.03 [17.44–19.33] | 21.01 [20.71–22.51] | 19.54 [19.10–19.64] |

The CPU target moved the native median by 0.02 ns for the single ASCII input, by 2.04 ns for the Cyrillic input and by 1.60 ns for the mixed writes. The observed ASCII ranges overlap. The CPU target alone does not explain the gap to the JIT. Turning off dynamic PGO on the JIT changed the mixed median from 14.43 to 15.50 ns. The range includes a 24.90 ns observation that passed the load check.

With 257 different players, timing covers a loop over the generated codec. There is no per-player delegate in this test. Each iteration writes to a separate destination verified outside the timed interval. The test with a single player calls a delegate for each operation. The empty-delegate row gives context for that cost. Subtracting it from another row would assume identical machine code and scheduling.

For this control series, system CPU usage before each process was 2.80–10.00%. Estimated background usage during a process was 3.76–7.37%. There were 0 retries.

## Complete library comparison

The following measures come from a separate run of [SP.Measure](../SP.Measure/Program.cs) on the same .NET 10 runtime. Version 3.1 uses its public API. The 4.0 main rows use the concrete generated codec returned by each root. Version 3.1 uses its own wire format. See [the full CSV](measurements-short-library.csv) for the generic API, initialization, other controls and per-process allocations.

### Pack into an existing buffer

| Case | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT | 4.0 managed B/op |
| --- | ---: | ---: | ---: | ---: |
| int | 3.23 [2.87–3.86] | 1.65 [1.52–1.80] | 1.55 [1.53–1.61] | 0 |
| Vector3 | 4.37 [3.69–4.51] | 2.21 [2.07–2.57] | 1.67 [1.64–1.80] | 0 |
| PlayerData | 67.49 [65.33–74.76] | 10.07 [9.77–15.10] | 12.09 [11.74–12.57] | 0 |
| WorldChunk | 95.45 [93.43–161.11] | 28.32 [26.88–31.38] | 34.53 [33.84–37.72] | 0 |

### Pack into a new array

| Case | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT | 4.0 managed B/op |
| --- | ---: | ---: | ---: | ---: |
| int | 7.21 [7.10–7.34] | 6.83 [6.55–7.04] | 5.41 [5.24–5.49] | 32 |
| Vector3 | 8.06 [7.89–8.98] | 6.38 [6.28–6.55] | 5.45 [5.33–5.51] | 40 |
| PlayerData | 132.04 [128.30–141.84] | 25.87 [25.09–27.32] | 28.98 [27.93–29.49] | 264 |
| WorldChunk | 252.94 [248.00–258.66] | 122.51 [117.07–129.04] | 144.38 [143.26–148.91] | 2112 |

### Read a complete message

| Case | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT | 4.0 managed B/op |
| --- | ---: | ---: | ---: | ---: |
| int | 4.69 [3.94–4.85] | 1.65 [1.52–1.85] | 1.31 [1.28–1.38] | 0 |
| Vector3 | 9.69 [9.13–10.19] | 1.81 [1.78–1.90] | 1.80 [1.76–1.95] | 0 |
| PlayerData | 123.09 [120.70–138.57] | 35.12 [34.73–35.42] | 41.17 [40.53–41.41] | 328 |
| WorldChunk | 318.06 [306.72–322.50] | 159.47 [155.41–170.07] | 159.79 [156.34–170.62] | 2208 |

### Calculate size

| Case | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT | 4.0 managed B/op |
| --- | ---: | ---: | ---: | ---: |
| int | 1.79 [1.75–1.88] | 1.68 [1.53–1.81] | 1.03 [1.01–1.06] | 0 |
| Vector3 | 1.87 [1.84–2.07] | 1.54 [1.53–1.56] | 1.04 [1.02–1.05] | 0 |
| PlayerData | 44.44 [43.70–51.16] | 4.10 [3.60–4.16] | 5.09 [4.71–6.04] | 0 |
| WorldChunk | 57.35 [56.27–59.24] | 7.07 [6.77–7.53] | 7.38 [7.32–7.64] | 0 |

### Empty calls and direct generated writes into an existing buffer

| Case | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT | 4.0 managed B/op |
| --- | ---: | ---: | ---: | ---: |
| Empty delegate | 1.54 [1.52–1.59] | 1.53 [1.51–1.53] | 1.02 [1.01–1.05] | 0 |
| Empty direct call | 1.01 [1.01–1.03] | 1.01 [1.01–1.08] | 0.97 [0.78–1.09] | 0 |
| int | — | 1.04 [1.03–1.10] | 1.30 [1.27–1.33] | 0 |
| Vector3 | — | 1.41 [1.37–1.93] | 1.60 [1.58–1.82] | 0 |
| PlayerData | — | 8.96 [8.91–13.87] | 10.56 [10.32–10.83] | 0 |
| WorldChunk | — | 26.29 [25.95–26.91] | 34.45 [33.83–37.23] | 0 |
| int, one primitive write | — | 1.02 [1.01–1.11] | 1.26 [1.19–1.32] | 0 |

The empty action uses the per-operation delegate loop. The empty direct call uses a non-inlined method inside a batch. For the other direct rows [SP.Measure/Direct.cs](../SP.Measure/Direct.cs) calls the generated code from the same kind of method. This models the serialization step inside a proxy. The values for the public entry points also include their API checks and the harness delegate. These rows should be compared only within the stated calling convention.

### Direct generated reads

| Case | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT | 4.0 managed B/op |
| --- | ---: | ---: | ---: | ---: |
| int | — | 1.04 [1.03–1.46] | 1.30 [1.25–1.42] | 0 |
| Vector3 | — | 5.40 [5.36–5.58] | 5.62 [5.56–5.67] | 0 |
| PlayerData | — | 33.89 [33.13–43.56] | 40.75 [40.29–41.44] | 328 |
| WorldChunk | — | 157.67 [154.16–171.24] | 160.27 [155.46–164.01] | 2208 |

### Vector3 controls

| Case | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT | 4.0 managed B/op |
| --- | ---: | ---: | ---: | ---: |
| Allocate a zeroed 12-byte array | 4.62 [4.53–4.82] | 4.53 [4.50–4.66] | 4.64 [4.54–4.83] | 40 |
| Allocate an uninitialized array | — | 4.76 [4.66–4.93] | 4.71 [4.64–5.90] | 40 |
| Copy 12 prepared bytes into a ready buffer | 3.37 [3.35–3.48] | 3.33 [3.26–3.61] | 3.55 [3.45–3.68] | 0 |
| Advance the writer and check its final size | — | 1.79 [1.54–1.81] | 1.29 [1.28–1.45] | 0 |
| Check the 12-byte destination | — | 1.55 [1.53–1.57] | 1.19 [1.12–1.30] | 0 |

### Vector3 packed into a new array

| Case | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT | 4.0 managed B/op |
| --- | ---: | ---: | ---: | ---: |
| Direct generated code and allocation | — | 5.88 [5.71–6.24] | 5.12 [5.04–6.99] | 40 |
| Allocate using the known size | — | 5.08 [4.97–6.17] | 5.75 [5.56–6.12] | 40 |

The wire payload is 12 bytes. A new managed array costs 40 bytes on this machine, including the header and alignment. The standalone allocation took 4.53 ns with the JIT. The full generated JIT operation took 6.38 ns with allocation and 2.21 ns with a supplied buffer. The copy control moves an already encoded value. It does not model writing the three fields except for the transfer size.

### WorldChunk read controls

The chunk contains two maps with 2,048 bytes of values and the word `forest`. These checks accept just this fixture. The production reader accepts all valid messages in the schema. Each control is measured independently and includes some common work. Adding the control times would overcount it.

| Case | 3.1 JIT | 4.0 JIT | 4.0 NativeAOT | 4.0 managed B/op |
| --- | ---: | ---: | ---: | ---: |
| Allocate int[16,16] | 82.37 [81.86–85.90] | 84.93 [80.72–90.38] | 56.74 [54.96–63.04] | 1064 |
| Allocate float[256] | 40.26 [39.53–45.32] | 43.02 [39.98–45.02] | 42.00 [40.41–44.09] | 1048 |
| Allocate the entire graph | 135.91 [130.72–138.55] | 137.61 [131.32–146.25] | 114.72 [107.45–115.67] | 2208 |
| Copy the two maps | 21.52 [20.32–27.50] | 21.61 [20.62–22.25] | 26.31 [26.14–26.91] | 0 |
| Check the general input | — | 15.62 [14.83–16.38] | 17.47 [17.04–25.39] | 0 |
| Check the independent input | — | 6.03 [5.99–6.23] | 7.52 [7.49–7.71] | 0 |
| Read the biome string | — | 12.47 [12.38–12.61] | 15.83 [15.39–16.57] | 40 |

In the JIT run, constructing the graph took 137.61 ns. Copying both maps into existing arrays took 21.61 ns. Checking the independent input took 6.03 ns. A complete 4.0 read took 159.47 ns and allocated 2208 bytes, including independent map arrays and the biome. The graph-only control allocated 2208 bytes. The checked reader still validates reference tags, lengths, dimensions, collection limits, UTF-8 and the end of the input.

## Conditions and reproduction

Windows x64, Intel Xeon w5-2455X, 24 logical processors, .NET SDK 10.0.401, runtime 10.0.12. Release, standard processor targets and JIT with tiering and dynamic PGO except for the explicitly labelled controls. The **executable project** selects `OptimizationPreference=Speed` for NativeAOT. Both measurement applications set it. No affinity was imposed. Each executable ran on its own. The three comparisons rotated the order of the variants.

The full library driver recorded 2.09–7.35% system CPU before each run and 7.94–9.91% during it. [Compare.ps1](../SP.Measure/Compare.ps1) permits 12% before starting and up to an additional logical processor during a run. For the name comparison, Windows processor times are sampled before and after each process. The child's user and kernel times are subtracted to estimate background load. Runs over 12% background were repeated regardless of the timings.

```powershell
./SP.Measure/Compare.ps1 -Rounds 6 -MaxBackgroundPercent 12 -ArtifactsPath ./measure-current -Results ./fresh-sp.csv
dotnet build SP.Measure.Player/SP.Measure.Player.csproj -c Release --artifacts-path ./player
dotnet publish SP.Measure.Player/SP.Measure.Player.csproj -c Release -r win-x64 -p:PublishAot=true --artifacts-path ./player
dotnet ./player/bin/SP.Measure.Player/release/SP.Measure.Player.dll --names
./player/publish/SP.Measure.Player/release_win-x64/SP.Measure.Player.exe --names
```

For the JIT control, set `DOTNET_TieredPGO=0` for the measurement process and keep `DOTNET_TieredCompilation=1`. For the CPU-specific native control, publish the same executable with `-p:IlcInstructionSet=native` to a separate directory. For the previous string writer, pass `-p:SmartPackagerRoot=ABSOLUTE_PATH_TO_PREVIOUS_REPOSITORY` to both player build commands, using a distinct artifacts directory. The earlier codec uses the same root names. The [wire tests](../SP.WireTests/WireTests.cs) cover every position of the short-name fixtures, invalid surrogates, truncated output, unaligned spans and guard bytes. The same test also ran with hardware intrinsics disabled.
