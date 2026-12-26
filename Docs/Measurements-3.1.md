# Historical .NET 9 measurements from SmartPackager 3.1

Archived results from BenchmarkDotNet 0.14.0, Release, Intel Xeon w5-2455X. The values in this file all come from the original .NET 9 run.

## Pack into a new array

| Operation | Mean | Allocated |
|---|---:|---:|
| Pack `int` | 6.06 ns | 32 B |
| Pack `string` (~30 chars) | 21.1 ns | 176 B |
| Pack `int[1000]` | 250 ns | 4 952 B |
| Pack `PlayerData` | 248 ns | 1 328 B |
| Pack `WorldChunk` (16×16 heightmap + float[256]) | 391 ns | 3 160 B |
| Pack `M<int, string, float>` | 19.8 ns | 88 B |

## Unpack and round trip

| Operation | Mean | Allocated |
|---|---:|---:|
| Unpack `int` | 3.50 ns | — |
| Unpack `string` (~30 chars) | 25.0 ns | 168 B |
| Unpack `int[1000]` | 505 ns | 8 504 B |
| Unpack `PlayerData` | 214 ns | 1 136 B |
| Unpack `WorldChunk` | 360 ns | 3 824 B |
| Roundtrip `int` (pack + unpack) | 11.0 ns | 32 B |

## Pack into an existing buffer

| Operation | Mean | Allocated |
|---|---:|---:|
| Pack `int`, pre-allocated buffer | **2.26 ns** | **—** |
| Pack `PlayerData`, pre-allocated buffer | 169 ns | 584 B |

## Reads from the prepacked inputs

The two integer read cases use the same buffer and call. Their difference does not establish a buffer optimization.

| Operation | Mean | Allocated |
|---|---:|---:|
| Unpack `int`, pre-allocated buffer | **3.01 ns** | **—** |
| Unpack `PlayerData`, pre-allocated buffer | 217 ns | 1 136 B |

## Compatible mode

| Operation | Mean | Allocated |
|---|---:|---:|
| Pack `int` + metadata into a new array | 1,679 ns | 3 346 B |
| Unpack `int` + metadata check | 746 ns | 576 B |
| Pack `int[1000]` + metadata into a new array | 1,585 ns | 12 848 B |
| Unpack `PlayerData` compatible (100% match, FastPath) | 3,930 ns | 3.82 KB |

Packing an `int` into an existing buffer avoids allocating the output array. Packing `PlayerData` into an existing buffer still allocates a character array for the string field and storage for tracking object references.

Run the suite in the current checkout with its current target framework.

```
dotnet run -c Release --project SP.Benchmarks -- --job short
```

Benchmark source for [ordinary packing](../SP.Benchmarks/PackBenchmarks.cs) and [compatible mode](../SP.Benchmarks/PackBenchmarks_Compatible.cs).

---
