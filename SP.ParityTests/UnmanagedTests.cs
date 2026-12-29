namespace SP.ParityTests;

[TestClass]

public class UnmanagedTests
{
    [TestMethod] public void Byte_Min()  => Assert.AreEqual(byte.MinValue, RoundTrip(ForByte, byte.MinValue));
    [TestMethod] public void Byte_Max()  => Assert.AreEqual(byte.MaxValue, RoundTrip(ForByte, byte.MaxValue));

    [TestMethod] public void SByte_Min() => Assert.AreEqual(sbyte.MinValue, RoundTrip(ForSbyte, sbyte.MinValue));
    [TestMethod] public void SByte_Max() => Assert.AreEqual(sbyte.MaxValue, RoundTrip(ForSbyte, sbyte.MaxValue));

    [TestMethod] public void Short_Min()   => Assert.AreEqual(short.MinValue,  RoundTrip(ForShort, short.MinValue));
    [TestMethod] public void Short_Max()   => Assert.AreEqual(short.MaxValue,  RoundTrip(ForShort, short.MaxValue));
    [TestMethod] public void UShort_Min()  => Assert.AreEqual(ushort.MinValue, RoundTrip(ForUshort, ushort.MinValue));
    [TestMethod] public void UShort_Max()  => Assert.AreEqual(ushort.MaxValue, RoundTrip(ForUshort, ushort.MaxValue));

    [TestMethod] public void Int_Min()     => Assert.AreEqual(int.MinValue,    RoundTrip(ForInt, int.MinValue));
    [TestMethod] public void Int_Max()     => Assert.AreEqual(int.MaxValue,    RoundTrip(ForInt, int.MaxValue));
    [TestMethod] public void Int_Zero()    => Assert.AreEqual(0,               RoundTrip(ForInt, 0));
    [TestMethod] public void Int_Neg()     => Assert.AreEqual(-12345,          RoundTrip(ForInt, -12345));
    [TestMethod] public void UInt_Min()    => Assert.AreEqual(uint.MinValue,   RoundTrip(ForUint, uint.MinValue));
    [TestMethod] public void UInt_Max()    => Assert.AreEqual(uint.MaxValue,   RoundTrip(ForUint, uint.MaxValue));

    [TestMethod] public void Long_Min()    => Assert.AreEqual(long.MinValue,   RoundTrip(ForLong, long.MinValue));
    [TestMethod] public void Long_Max()    => Assert.AreEqual(long.MaxValue,   RoundTrip(ForLong, long.MaxValue));
    [TestMethod] public void Long_Zero()   => Assert.AreEqual(0L,              RoundTrip(ForLong, 0L));
    [TestMethod] public void ULong_Min()   => Assert.AreEqual(ulong.MinValue,  RoundTrip(ForUlong, ulong.MinValue));
    [TestMethod] public void ULong_Max()   => Assert.AreEqual(ulong.MaxValue,  RoundTrip(ForUlong, ulong.MaxValue));

    [TestMethod] public void Float_Zero()   => Assert.AreEqual(0f,                   RoundTrip(ForFloat, 0f));
    [TestMethod] public void Float_Min()    => Assert.AreEqual(float.MinValue,        RoundTrip(ForFloat, float.MinValue));
    [TestMethod] public void Float_Max()    => Assert.AreEqual(float.MaxValue,        RoundTrip(ForFloat, float.MaxValue));
    [TestMethod] public void Float_NaN()    => Assert.IsTrue(float.IsNaN(            RoundTrip(ForFloat, float.NaN)));
    [TestMethod] public void Float_PosInf() => Assert.IsTrue(float.IsPositiveInfinity(RoundTrip(ForFloat, float.PositiveInfinity)));
    [TestMethod] public void Float_NegInf() => Assert.IsTrue(float.IsNegativeInfinity(RoundTrip(ForFloat, float.NegativeInfinity)));

    [TestMethod] public void Double_Zero()  => Assert.AreEqual(0d,                    RoundTrip(ForDouble, 0d));
    [TestMethod] public void Double_Min()   => Assert.AreEqual(double.MinValue,       RoundTrip(ForDouble, double.MinValue));
    [TestMethod] public void Double_Max()   => Assert.AreEqual(double.MaxValue,       RoundTrip(ForDouble, double.MaxValue));
    [TestMethod] public void Double_NaN()   => Assert.IsTrue(double.IsNaN(            RoundTrip(ForDouble, double.NaN)));

    [TestMethod] public void Decimal_Zero() => Assert.AreEqual(0m,              RoundTrip(ForDecimal, 0m));
    [TestMethod] public void Decimal_Min()  => Assert.AreEqual(decimal.MinValue, RoundTrip(ForDecimal, decimal.MinValue));
    [TestMethod] public void Decimal_Max()  => Assert.AreEqual(decimal.MaxValue, RoundTrip(ForDecimal, decimal.MaxValue));
    [TestMethod] public void Decimal_Pi()   => Assert.AreEqual(3.14159265358979323846m, RoundTrip(ForDecimal, 3.14159265358979323846m));

    [TestMethod] public void Char_A()       => Assert.AreEqual('A',         RoundTrip(ForChar, 'A'));
    [TestMethod] public void Char_Unicode() => Assert.AreEqual('Ж',         RoundTrip(ForChar, 'Ж'));
    [TestMethod] public void Char_Max()     => Assert.AreEqual(char.MaxValue, RoundTrip(ForChar, char.MaxValue));
    [TestMethod] public void Char_Zero()    => Assert.AreEqual('\0',         RoundTrip(ForChar, '\0'));

    [TestMethod] public void Bool_True()    => Assert.AreEqual(true,  RoundTrip(ForBool, true));
    [TestMethod] public void Bool_False()   => Assert.AreEqual(false, RoundTrip(ForBool, false));

    [TestMethod] public void Enum_A()          => Assert.AreEqual(TestEnum.A,         RoundTrip(ForTestEnum, TestEnum.A));
    [TestMethod] public void Enum_B()          => Assert.AreEqual(TestEnum.B,         RoundTrip(ForTestEnum, TestEnum.B));
    [TestMethod] public void Enum_C_Negative() => Assert.AreEqual(TestEnum.C,         RoundTrip(ForTestEnum, TestEnum.C));
    [TestMethod] public void Enum_Big()        => Assert.AreEqual(TestEnum.Big,       RoundTrip(ForTestEnum, TestEnum.Big));
    [TestMethod] public void Enum_ByteBacked() => Assert.AreEqual(TestByteEnum.Max,   RoundTrip(ForTestByteEnum, TestByteEnum.Max));

    [TestMethod]
    public void Struct_Vec3()
    {
        var v = new Vec3 { X = 1.5f, Y = -2.3f, Z = float.MaxValue };
        var r = RoundTrip(ForVec3, v);
        Assert.AreEqual(v.X, r.X);
        Assert.AreEqual(v.Y, r.Y);
        Assert.AreEqual(v.Z, r.Z);
    }

    [TestMethod]
    public void Struct_Vec3_Default()
    {
        var v = default(Vec3);
        var r = RoundTrip(ForVec3, v);
        Assert.AreEqual(v.X, r.X);
        Assert.AreEqual(v.Y, r.Y);
        Assert.AreEqual(v.Z, r.Z);
    }

    [TestMethod]
    public void Struct_BigUnmanaged()
    {
        var v = new BigUnmanaged { L1 = long.MinValue, L2 = long.MaxValue, D = double.Epsilon, B = 0xFF };
        var r = RoundTrip(ForBigUnmanaged, v);
        Assert.AreEqual(v.L1, r.L1);
        Assert.AreEqual(v.L2, r.L2);
        Assert.AreEqual(v.D,  r.D);
        Assert.AreEqual(v.B,  r.B);
    }

    [TestMethod]
    public void IsFixedType_Primitives()
    {
        Assert.IsTrue (ForInt.FixedSize >= 0);
        Assert.IsTrue (ForFloat.FixedSize >= 0);
        Assert.IsTrue (ForVec3.FixedSize >= 0);
        Assert.IsTrue (ForTestEnum.FixedSize >= 0);
        Assert.IsFalse(ForString.FixedSize >= 0);
    }

    [TestMethod]
    public void CalcNeedSize_Int_Is4()
    {
        var p = ForInt;
        Assert.AreEqual(sizeof(int), p.Size(0));
    }

    [TestMethod]
    public void CalcNeedSize_Vec3_Is12()
    {
        var p = ForVec3;
        Assert.AreEqual(sizeof(float) * 3, p.Size(default));
    }

    [TestMethod]
    public void GeneratedSizes_ConcurrentAccess_NoException()
    {
        Parallel.For(0, 500, _ =>
        {
            int[] sizes = [ForInt.FixedSize, ForFloat.FixedSize, ForDouble.FixedSize, ForLong.FixedSize,
                ForByte.FixedSize, ForShort.FixedSize, ForVec2.FixedSize, ForVec3.FixedSize,
                ForIntPair.FixedSize, ForBigUnmanaged.FixedSize, ForTestEnum.FixedSize, ForBool.FixedSize];
            CollectionAssert.AreEqual(new[] { 4, 4, 8, 8, 1, 2, 8, 12, 8, 25, 4, 1 }, sizes);
        });
    }

    [TestMethod]
    public void GeneratedSizes_StableMetadata()
    {
        Assert.AreEqual(4, ForInt.FixedSize);
        Assert.AreEqual(-1, ForString.FixedSize);
        Assert.AreEqual(12, ForVec3.FixedSize);
        Assert.AreEqual(-1, ForSimpleClass.FixedSize);
        Assert.AreSame(ForVec3, SmartPackager.Generated.SP_ParityTestsPacks.ForVec3);
    }
}
