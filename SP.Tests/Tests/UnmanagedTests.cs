using SP.Tests.DataClasses;
using SmartPackager;

namespace SP.Tests.Tests;

[TestClass]
[DoNotParallelize] // инициализация Packager thread-safe, но тест IsFixedType влияет на глобальное состояние
public class UnmanagedTests
{
    private static T RT<T>(T v) => TestHelpers.RoundTrip(v);

    // byte
    [TestMethod] public void Byte_Min()  => Assert.AreEqual(byte.MinValue, RT(byte.MinValue));
    [TestMethod] public void Byte_Max()  => Assert.AreEqual(byte.MaxValue, RT(byte.MaxValue));

    // sbyte
    [TestMethod] public void SByte_Min() => Assert.AreEqual(sbyte.MinValue, RT(sbyte.MinValue));
    [TestMethod] public void SByte_Max() => Assert.AreEqual(sbyte.MaxValue, RT(sbyte.MaxValue));

    // short / ushort
    [TestMethod] public void Short_Min()   => Assert.AreEqual(short.MinValue,  RT(short.MinValue));
    [TestMethod] public void Short_Max()   => Assert.AreEqual(short.MaxValue,  RT(short.MaxValue));
    [TestMethod] public void UShort_Min()  => Assert.AreEqual(ushort.MinValue, RT(ushort.MinValue));
    [TestMethod] public void UShort_Max()  => Assert.AreEqual(ushort.MaxValue, RT(ushort.MaxValue));

    // int / uint
    [TestMethod] public void Int_Min()     => Assert.AreEqual(int.MinValue,    RT(int.MinValue));
    [TestMethod] public void Int_Max()     => Assert.AreEqual(int.MaxValue,    RT(int.MaxValue));
    [TestMethod] public void Int_Zero()    => Assert.AreEqual(0,               RT(0));
    [TestMethod] public void Int_Neg()     => Assert.AreEqual(-12345,          RT(-12345));
    [TestMethod] public void UInt_Min()    => Assert.AreEqual(uint.MinValue,   RT(uint.MinValue));
    [TestMethod] public void UInt_Max()    => Assert.AreEqual(uint.MaxValue,   RT(uint.MaxValue));

    // long / ulong
    [TestMethod] public void Long_Min()    => Assert.AreEqual(long.MinValue,   RT(long.MinValue));
    [TestMethod] public void Long_Max()    => Assert.AreEqual(long.MaxValue,   RT(long.MaxValue));
    [TestMethod] public void Long_Zero()   => Assert.AreEqual(0L,              RT(0L));
    [TestMethod] public void ULong_Min()   => Assert.AreEqual(ulong.MinValue,  RT(ulong.MinValue));
    [TestMethod] public void ULong_Max()   => Assert.AreEqual(ulong.MaxValue,  RT(ulong.MaxValue));

    // float
    [TestMethod] public void Float_Zero()   => Assert.AreEqual(0f,                   RT(0f));
    [TestMethod] public void Float_Min()    => Assert.AreEqual(float.MinValue,        RT(float.MinValue));
    [TestMethod] public void Float_Max()    => Assert.AreEqual(float.MaxValue,        RT(float.MaxValue));
    [TestMethod] public void Float_NaN()    => Assert.IsTrue(float.IsNaN(            RT(float.NaN)));
    [TestMethod] public void Float_PosInf() => Assert.IsTrue(float.IsPositiveInfinity(RT(float.PositiveInfinity)));
    [TestMethod] public void Float_NegInf() => Assert.IsTrue(float.IsNegativeInfinity(RT(float.NegativeInfinity)));

    // double
    [TestMethod] public void Double_Zero()  => Assert.AreEqual(0d,                    RT(0d));
    [TestMethod] public void Double_Min()   => Assert.AreEqual(double.MinValue,       RT(double.MinValue));
    [TestMethod] public void Double_Max()   => Assert.AreEqual(double.MaxValue,       RT(double.MaxValue));
    [TestMethod] public void Double_NaN()   => Assert.IsTrue(double.IsNaN(            RT(double.NaN)));

    // decimal
    [TestMethod] public void Decimal_Zero() => Assert.AreEqual(0m,              RT(0m));
    [TestMethod] public void Decimal_Min()  => Assert.AreEqual(decimal.MinValue, RT(decimal.MinValue));
    [TestMethod] public void Decimal_Max()  => Assert.AreEqual(decimal.MaxValue, RT(decimal.MaxValue));
    [TestMethod] public void Decimal_Pi()   => Assert.AreEqual(3.14159265358979323846m, RT(3.14159265358979323846m));

    // char
    [TestMethod] public void Char_A()       => Assert.AreEqual('A',         RT('A'));
    [TestMethod] public void Char_Unicode() => Assert.AreEqual('Ж',         RT('Ж'));
    [TestMethod] public void Char_Max()     => Assert.AreEqual(char.MaxValue, RT(char.MaxValue));
    [TestMethod] public void Char_Zero()    => Assert.AreEqual('\0',         RT('\0'));

    // bool
    [TestMethod] public void Bool_True()    => Assert.AreEqual(true,  RT(true));
    [TestMethod] public void Bool_False()   => Assert.AreEqual(false, RT(false));

    // enum
    [TestMethod] public void Enum_A()          => Assert.AreEqual(TestEnum.A,         RT(TestEnum.A));
    [TestMethod] public void Enum_B()          => Assert.AreEqual(TestEnum.B,         RT(TestEnum.B));
    [TestMethod] public void Enum_C_Negative() => Assert.AreEqual(TestEnum.C,         RT(TestEnum.C));
    [TestMethod] public void Enum_Big()        => Assert.AreEqual(TestEnum.Big,       RT(TestEnum.Big));
    [TestMethod] public void Enum_ByteBacked() => Assert.AreEqual(TestByteEnum.Max,   RT(TestByteEnum.Max));

    // unmanaged structs
    [TestMethod]
    public void Struct_Vec3()
    {
        var v = new Vec3 { X = 1.5f, Y = -2.3f, Z = float.MaxValue };
        var r = RT(v);
        Assert.AreEqual(v.X, r.X);
        Assert.AreEqual(v.Y, r.Y);
        Assert.AreEqual(v.Z, r.Z);
    }

    [TestMethod]
    public void Struct_Vec3_Default()
    {
        var v = default(Vec3);
        var r = RT(v);
        Assert.AreEqual(v.X, r.X);
        Assert.AreEqual(v.Y, r.Y);
        Assert.AreEqual(v.Z, r.Z);
    }

    [TestMethod]
    public void Struct_BigUnmanaged()
    {
        var v = new BigUnmanaged { L1 = long.MinValue, L2 = long.MaxValue, D = double.Epsilon, B = 0xFF };
        var r = RT(v);
        Assert.AreEqual(v.L1, r.L1);
        Assert.AreEqual(v.L2, r.L2);
        Assert.AreEqual(v.D,  r.D);
        Assert.AreEqual(v.B,  r.B);
    }

    [TestMethod]
    public void IsFixedType_Primitives()
    {
        Assert.IsTrue (Packager.IsFixedType<int>());
        Assert.IsTrue (Packager.IsFixedType<float>());
        Assert.IsTrue (Packager.IsFixedType<Vec3>());
        Assert.IsTrue (Packager.IsFixedType<TestEnum>());
        Assert.IsFalse(Packager.IsFixedType<string>());
    }

    [TestMethod]
    public void CalcNeedSize_Int_Is4()
    {
        var p = Packager.Create<int>();
        Assert.AreEqual(sizeof(int), p.CalcNeedSize(0));
    }

    [TestMethod]
    public void CalcNeedSize_Vec3_Is12()
    {
        var p = Packager.Create<Vec3>();
        Assert.AreEqual(sizeof(float) * 3, p.CalcNeedSize(default));
    }

    // ── Thread-safety: параллельный вызов IsUnManaged не бросает исключений ───
    // Регрессия: Dictionary<int,bool> (hash-key) → Dictionary<Type,bool> + lock

    [TestMethod]
    public void IsUnManaged_ConcurrentAccess_NoException()
    {
        var types = new Type[]
        {
            typeof(int), typeof(float), typeof(double), typeof(long),
            typeof(byte), typeof(short), typeof(Vec2), typeof(Vec3),
            typeof(IntPair), typeof(BigUnmanaged), typeof(TestEnum), typeof(bool),
        };

        Exception? caught = null;
        var threads = Enumerable.Range(0, 8).Select(_ => new System.Threading.Thread(() =>
        {
            try
            {
                for (int i = 0; i < 500; i++)
                    foreach (var t in types)
                        t.IsUnManaged();
            }
            catch (Exception ex) { caught = ex; }
        })).ToList();

        threads.ForEach(t => t.Start());
        threads.ForEach(t => t.Join());

        Assert.IsNull(caught, $"Конкурентный доступ вызвал исключение: {caught}");
    }

    [TestMethod]
    public void IsUnManaged_CacheConsistency()
    {
        // Вызываем дважды — результат должен быть идентичным (проверка кэша)
        Assert.AreEqual(typeof(int).IsUnManaged(),       typeof(int).IsUnManaged());
        Assert.AreEqual(typeof(string).IsUnManaged(),    typeof(string).IsUnManaged());
        Assert.AreEqual(typeof(Vec3).IsUnManaged(),      typeof(Vec3).IsUnManaged());
        Assert.AreEqual(typeof(SimpleClass).IsUnManaged(), typeof(SimpleClass).IsUnManaged());
    }
}
