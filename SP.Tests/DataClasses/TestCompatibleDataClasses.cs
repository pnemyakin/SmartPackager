using SmartPackager.Compatible;

namespace SP.Tests.DataClasses
{
    // ── Версии PlayerData для тестов совместимости ──────────────────────────

    public class PlayerV1
    {
        public string Name = "";
        public int Level;
        public float HP;
    }

    [TypeAlias("SP.Tests.DataClasses:PlayerV1")]
    public class PlayerV2
    {
        public string Name = "";
        public int Level;
        [FormerlyNamed("HP")] public float Health;
        [DefaultWhenMissing(100.0f)] public float Mana;
    }

    [TypeAlias("SP.Tests.DataClasses:PlayerV1")]
    [TypeAlias("SP.Tests.DataClasses:PlayerV2")]
    public class PlayerV3
    {
        public string Name = "";
        [FormerlyNamed("Level")] public long Experience;
        [FormerlyNamed("HP")] public float Health;
        [DefaultWhenMissing(100.0f)] public float Mana;
        [DefaultWhenMissing("Physical")] public string DamageType = "";
    }

    [TypeAlias("SP.Tests.DataClasses:PlayerV1")]
    [TypeAlias("SP.Tests.DataClasses:PlayerV2")]
    public class PlayerV4
    {
        public string Name = "";
        public int Level;
        [DefaultWhenMissing(100.0f)] public float Mana;
        [CriticalForCompatibility] public string? InventoryId;
    }

    // ── Вложенные типы ──────────────────────────────────────────────────────

    public class OuterClassV1
    {
        public int Id;
        public SimpleClass? Inner;
    }

    [TypeAlias("SP.Tests.DataClasses:OuterClassV1")]
    public class OuterClassV2
    {
        public int Id;
        public SimpleClass? Inner;
        [DefaultWhenMissing(42.0f)] public float Extra;
    }

    // ── Самоссылающийся тип ─────────────────────────────────────────────────

    public class SelfRefNode
    {
        public int Value;
        public SelfRefNode? Next;
    }

    // ── Тип с критическим вложенным полем ───────────────────────────────────

    public class ContainerWithCritical
    {
        public string Label = "";
        [CriticalForCompatibility] public SimpleClass? Data;
    }
}
