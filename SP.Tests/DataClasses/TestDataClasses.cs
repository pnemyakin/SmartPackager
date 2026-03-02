namespace SP.Tests.DataClasses;

// ── Enums ─────────────────────────────────────────────────────────────────────
public enum TestEnum   { A = 0, B = 1, C = -1, Big = int.MaxValue }
public enum TestByteEnum : byte { Zero = 0, One = 1, Max = 255 }

// ── Unmanaged structs ─────────────────────────────────────────────────────────
public struct Vec2 { public float X; public float Y; }
public struct Vec3 { public float X; public float Y; public float Z; }
public struct IntPair { public int A; public int B; }
public struct BigUnmanaged { public long L1; public long L2; public double D; public byte B; }

// ── Simple class (требует пустой конструктор) ─────────────────────────────────
public class SimpleClass
{
    public int    Id;
    public string? Name;
    public float  Value;
}

// ── Вложенный класс ───────────────────────────────────────────────────────────
public class OuterClass
{
    public SimpleClass? Inner;
    public int          Extra;
}

// ── Класс с полем-структурой ──────────────────────────────────────────────────
public class ClassWithVec3
{
    public Vec3   Position;
    public string? Label;
}

// ── Класс с массивами ─────────────────────────────────────────────────────────
public class ClassWithArrays
{
    public int[]?    Ints;
    public string[]? Strings;
}

// ── Самоссылающийся класс ─────────────────────────────────────────────────────
public class SelfRefClass
{
    public int          Value;
    public SelfRefClass? Next;
}

// ── Класс только с авто-свойствами (тест фикса property detection) ────────────
public class PropOnlyClass
{
    public int    Id    { get; set; }
    public string? Name  { get; set; }
    public float  Score { get; set; }
}

// ── Структура с авто-свойствами ───────────────────────────────────────────────
public struct PropStruct
{
    public int X { get; set; }
    public int Y { get; set; }
}

// ── Микс полей и свойств ─────────────────────────────────────────────────────
public class MixedClass
{
    public int     FieldA;
    public int     PropB   { get; set; }
    public string? PropC   { get; set; }
}

// ── Свойство помечено [NotPack] — должно исключаться ──────────────────────────
public class ClassWithNotPackProp
{
    public int Value  { get; set; }
    [SmartPackager.Automatic.NotPack] public int Secret { get; set; }
}

// ── Статическое свойство должно исключаться ───────────────────────────────────
public class ClassWithStaticProp
{
    public static int StaticProp  { get; set; } = 99;
    public int        InstanceVal { get; set; }
}
