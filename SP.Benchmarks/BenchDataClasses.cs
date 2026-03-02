namespace SP.Benchmarks;

// ── Unmanaged structs ─────────────────────────────────────────────────────────
public struct Vec3B { public float X; public float Y; public float Z; }

// ── Простой класс ─────────────────────────────────────────────────────────────
public class PlayerData
{
    public int      Id;
    public string?  Name;
    public Vec3B    Position;
    public float    Health;
    public int[]?   Inventory;
}

// ── Тяжёлый класс (много полей + вложенные массивы) ──────────────────────────
public class WorldChunk
{
    public int       X;
    public int       Y;
    public int       Z;
    public string?   Biome;
    public int[,]?   HeightMap;    // 16x16
    public float[]?  LightMap;    // 256
}
