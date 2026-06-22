using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using SmartPackager;
using SmartPackager.Compatible;

namespace SP.Benchmarks;

/// <summary>
/// Бенчмарки режима обратной совместимости.
/// Запуск: dotnet run -c Release -- --filter *Compatible*
/// </summary>
[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90)]
public class PackBenchmarks_Compatible
{
    // ── Packers ───────────────────────────────────────────────────────────────
    private Packager.M<int>         _intPacker       = null!;
    private Packager.M<string>      _stringPacker    = null!;
    private Packager.M<int[]>       _intArrPacker    = null!;
    private Packager.M<PlayerData>  _playerPacker    = null!;
    private Packager.M<WorldChunk>  _chunkPacker     = null!;

    // ── Data ──────────────────────────────────────────────────────────────────
    private int         _intData;
    private string      _stringData = null!;
    private int[]       _intArrData = null!;
    private PlayerData  _playerData = null!;
    private WorldChunk  _chunkData  = null!;

    // ── Pre-packed COMPATIBLE bytes ───────────────────────────────────────────
    private byte[] _intBytesCompat    = null!;
    private byte[] _stringBytesCompat = null!;
    private byte[] _intArrBytesCompat = null!;
    private byte[] _playerBytesCompat = null!;
    private byte[] _chunkBytesCompat  = null!;

    // ── Pre-packed FAST bytes (для сравнения CheckCompatibility) ─────────────
    private byte[] _playerBytesFast = null!;

    [GlobalSetup]
    public void Setup()
    {
        _intPacker    = Packager.Create<int>();
        _stringPacker = Packager.Create<string>();
        _intArrPacker = Packager.Create<int[]>();
        _playerPacker = Packager.Create<PlayerData>();
        _chunkPacker  = Packager.Create<WorldChunk>();

        _intData    = 42;
        _stringData = "Hello BenchmarkDotNet — Тест!";
        _intArrData = Enumerable.Range(0, 1000).ToArray();

        _playerData = new PlayerData
        {
            Id        = 1,
            Name      = "Player_One",
            Position  = new Vec3B { X = 10f, Y = 0f, Z = -5f },
            Health    = 100f,
            Inventory = Enumerable.Range(100, 50).ToArray()
        };

        var rng = new Random(42);
        var hm  = new int[16, 16];
        for (int i = 0; i < 16; i++)
            for (int j = 0; j < 16; j++)
                hm[i, j] = rng.Next(0, 255);

        _chunkData = new WorldChunk
        {
            X        = 5, Y = 0, Z = -3,
            Biome    = "forest",
            HeightMap = hm,
            LightMap  = Enumerable.Range(0, 256).Select(x => (float)x / 256f).ToArray()
        };

        // Pre-pack compatible bytes
        _intBytesCompat    = _intPacker.PackUP_Compatible(_intData);
        _stringBytesCompat = _stringPacker.PackUP_Compatible(_stringData);
        _intArrBytesCompat = _intArrPacker.PackUP_Compatible(_intArrData);
        _playerBytesCompat = _playerPacker.PackUP_Compatible(_playerData);
        _chunkBytesCompat  = _chunkPacker.PackUP_Compatible(_chunkData);

        // Pre-pack fast bytes for comparison
        _playerBytesFast = _playerPacker.PackUP(_playerData);
    }

    // ═══════════════════════════ PACK COMPATIBLE ═══════════════════════════════

    [Benchmark(Description = "PackCompat int")]
    public byte[] PackCompat_Int() => _intPacker.PackUP_Compatible(_intData);

    [Benchmark(Description = "PackCompat string (~30 chars)")]
    public byte[] PackCompat_String() => _stringPacker.PackUP_Compatible(_stringData);

    [Benchmark(Description = "PackCompat int[1000]")]
    public byte[] PackCompat_IntArray() => _intArrPacker.PackUP_Compatible(_intArrData);

    [Benchmark(Description = "PackCompat PlayerData")]
    public byte[] PackCompat_Player() => _playerPacker.PackUP_Compatible(_playerData);

    [Benchmark(Description = "PackCompat WorldChunk")]
    public byte[] PackCompat_Chunk() => _chunkPacker.PackUP_Compatible(_chunkData);

    // ══════════════════════════ UNPACK COMPATIBLE ══════════════════════════════

    [Benchmark(Description = "UnpackCompat int")]
    public int UnpackCompat_Int()
    {
        _intPacker.UnPack_Compatible(_intBytesCompat, 0, out int v);
        return v;
    }

    [Benchmark(Description = "UnpackCompat string (~30 chars)")]
    public string UnpackCompat_String()
    {
        _stringPacker.UnPack_Compatible(_stringBytesCompat, 0, out string v);
        return v;
    }

    [Benchmark(Description = "UnpackCompat int[1000]")]
    public int[] UnpackCompat_IntArray()
    {
        _intArrPacker.UnPack_Compatible(_intArrBytesCompat, 0, out int[] v);
        return v;
    }

    [Benchmark(Description = "UnpackCompat PlayerData")]
    public PlayerData UnpackCompat_Player()
    {
        _playerPacker.UnPack_Compatible(_playerBytesCompat, 0, out PlayerData v);
        return v;
    }

    [Benchmark(Description = "UnpackCompat WorldChunk")]
    public WorldChunk UnpackCompat_Chunk()
    {
        _chunkPacker.UnPack_Compatible(_chunkBytesCompat, 0, out WorldChunk v);
        return v;
    }

    // ═══════════════════════ CHECK COMPATIBILITY ═══════════════════════════════

    [Benchmark(Description = "CheckCompat PlayerData (compatible)")]
    public CompatibilityReport CheckCompat_Player_Compatible() =>
        _playerPacker.CheckCompatibility(_playerBytesCompat);

    [Benchmark(Description = "CheckCompat int (compatible)")]
    public CompatibilityReport CheckCompat_Int_Compatible() =>
        _intPacker.CheckCompatibility(_intBytesCompat);

    // ════════════════════════ ROUND-TRIP COMPATIBLE ════════════════════════════

    [Benchmark(Description = "RoundTripCompat int (pack+unpack)")]
    public int RoundTripCompat_Int()
    {
        byte[] b = _intPacker.PackUP_Compatible(_intData);
        _intPacker.UnPack_Compatible(b, 0, out int v);
        return v;
    }

    [Benchmark(Description = "RoundTripCompat PlayerData (pack+unpack)")]
    public PlayerData RoundTripCompat_Player()
    {
        byte[] b = _playerPacker.PackUP_Compatible(_playerData);
        _playerPacker.UnPack_Compatible(b, 0, out PlayerData v);
        return v;
    }

    // ════════════════════ SIZE COMPARISON ══════════════════════════════════════

    [Benchmark(Description = "CalcSize int (fast vs compat overhead)")]
    public int CalcSize_Int() => _intPacker.CalcNeedSize(_intData);

    [Benchmark(Description = "CalcSizeCompat int (includes metadata)")]
    public int CalcSizeCompat_Int() => _intBytesCompat.Length;

    // ═══════════════════════════ FAST vs COMPAT ════════════════════════════════
    // Сравнение быстрого и совместимого путей

    [Benchmark(Description = "Unpack PlayerData FAST (baseline)")]
    public PlayerData Unpack_Player_Fast()
    {
        _playerPacker.UnPack(_playerBytesFast, 0, out PlayerData v);
        return v;
    }

    [Benchmark(Description = "Unpack PlayerData COMPATIBLE (FastPath=100% match)")]
    public PlayerData Unpack_Player_Compat()
    {
        _playerPacker.UnPack_Compatible(_playerBytesCompat, 0, out PlayerData v);
        return v;
    }
}
