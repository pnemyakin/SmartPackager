using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using SmartPackager;

namespace SP.Benchmarks;

/// <summary>
/// Запускать только в Release: dotnet run -c Release -- --job short
/// </summary>
[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net90)]
public class PackBenchmarks
{
    // ── Packers ───────────────────────────────────────────────────────────────
    private SmartPackager.Packager.M<int>         _intPacker       = null!;
    private SmartPackager.Packager.M<string>      _stringPacker    = null!;
    private SmartPackager.Packager.M<int[]>       _intArrPacker    = null!;
    private SmartPackager.Packager.M<PlayerData>  _playerPacker    = null!;
    private SmartPackager.Packager.M<WorldChunk>  _chunkPacker     = null!;
    private SmartPackager.Packager.M<int, string, float> _multiPacker = null!;

    // ── Data ──────────────────────────────────────────────────────────────────
    private int         _intData;
    private string      _stringData = null!;
    private int[]       _intArrData = null!;
    private PlayerData  _playerData = null!;
    private WorldChunk  _chunkData  = null!;

    // ── Pre-packed bytes ──────────────────────────────────────────────────────
    private byte[] _intBytes    = null!;
    private byte[] _stringBytes = null!;
    private byte[] _intArrBytes = null!;
    private byte[] _playerBytes = null!;
    private byte[] _chunkBytes  = null!;

    [GlobalSetup]
    public void Setup()
    {
        _intPacker    = Packager.Create<int>();
        _stringPacker = Packager.Create<string>();
        _intArrPacker = Packager.Create<int[]>();
        _playerPacker = Packager.Create<PlayerData>();
        _chunkPacker  = Packager.Create<WorldChunk>();
        _multiPacker  = Packager.Create<int, string, float>();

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

        _intBytes    = _intPacker.PackUP(_intData);
        _stringBytes = _stringPacker.PackUP(_stringData);
        _intArrBytes = _intArrPacker.PackUP(_intArrData);
        _playerBytes = _playerPacker.PackUP(_playerData);
        _chunkBytes  = _chunkPacker.PackUP(_chunkData);
    }

    // ─────────────────────────────── PACK ────────────────────────────────────
    [Benchmark(Description = "Pack int")]
    public byte[] Pack_Int() => _intPacker.PackUP(_intData);

    [Benchmark(Description = "Pack string (~30 chars)")]
    public byte[] Pack_String() => _stringPacker.PackUP(_stringData);

    [Benchmark(Description = "Pack int[1000]")]
    public byte[] Pack_IntArray1000() => _intArrPacker.PackUP(_intArrData);

    [Benchmark(Description = "Pack PlayerData")]
    public byte[] Pack_Player() => _playerPacker.PackUP(_playerData);

    [Benchmark(Description = "Pack WorldChunk (16x16 + float[256])")]
    public byte[] Pack_Chunk() => _chunkPacker.PackUP(_chunkData);

    [Benchmark(Description = "Pack M<int,string,float>")]
    public byte[] Pack_Multi() => _multiPacker.PackUP(1, "hello", 3.14f);

    // ────────────────────────────── UNPACK ───────────────────────────────────
    [Benchmark(Description = "Unpack int")]
    public int Unpack_Int()
    {
        _intPacker.UnPack(_intBytes, 0, out int v);
        return v;
    }

    [Benchmark(Description = "Unpack string (~30 chars)")]
    public string Unpack_String()
    {
        _stringPacker.UnPack(_stringBytes, 0, out string v);
        return v;
    }

    [Benchmark(Description = "Unpack int[1000]")]
    public int[] Unpack_IntArray1000()
    {
        _intArrPacker.UnPack(_intArrBytes, 0, out int[] v);
        return v;
    }

    [Benchmark(Description = "Unpack PlayerData")]
    public PlayerData Unpack_Player()
    {
        _playerPacker.UnPack(_playerBytes, 0, out PlayerData v);
        return v;
    }

    [Benchmark(Description = "Unpack WorldChunk")]
    public WorldChunk Unpack_Chunk()
    {
        _chunkPacker.UnPack(_chunkBytes, 0, out WorldChunk v);
        return v;
    }

    // ──────────────────────────── ROUND-TRIP ─────────────────────────────────
    [Benchmark(Description = "RoundTrip int (pack+unpack)")]
    public int RoundTrip_Int()
    {
        byte[] b = _intPacker.PackUP(_intData);
        _intPacker.UnPack(b, 0, out int v);
        return v;
    }

    // ──────────────── ZERO-ALLOC (pre-allocated buffer) ──────────────────────
    // Показывает «чистую» стоимость сериализации без выделения массива.
    // Ожидаем 0 B Allocated после фикса closure.

    [Benchmark(Description = "Pack int → preallocated buf (0-alloc)")]
    public void Pack_Int_PreAlloc() => _intPacker.PackUP(_intBytes, 0, _intData);

    [Benchmark(Description = "Unpack int ← preallocated buf (0-alloc)")]
    public int Unpack_Int_PreAlloc()
    {
        _intPacker.UnPack(_intBytes, 0, out int v);
        return v;
    }

    [Benchmark(Description = "Pack PlayerData → preallocated buf (0-alloc)")]
    public void Pack_Player_PreAlloc() => _playerPacker.PackUP(_playerBytes, 0, _playerData);

    [Benchmark(Description = "Unpack PlayerData ← preallocated buf (0-alloc)")]
    public PlayerData Unpack_Player_PreAlloc()
    {
        _playerPacker.UnPack(_playerBytes, 0, out PlayerData v);
        return v;
    }
}
