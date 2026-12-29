global using SP.Tests.DataClasses;
global using Microsoft.VisualStudio.TestTools.UnitTesting;
global using SmartPackager;
global using SmartPackager.Compatible;
global using static SmartPackager.Generated.SP_ParityTestsPacks;
global using static SP.ParityTests.Checks;
using SP.ParityTests;

[assembly: PackRoot(typeof(BigUnmanaged), "ForBigUnmanaged")]
[assembly: PackRoot(typeof(bool), "ForBool")]
[assembly: PackRoot(typeof(bool?), "ForBoolNullable")]
[assembly: PackRoot(typeof(byte), "ForByte")]
[assembly: PackRoot(typeof(char), "ForChar")]
[assembly: PackRoot(typeof(ClassWithArrays), "ForClassWithArrays")]
[assembly: PackRoot(typeof(ClassWithNotPackProp), "ForClassWithNotPackProp")]
[assembly: PackRoot(typeof(ClassWithStaticProp), "ForClassWithStaticProp")]
[assembly: PackRoot(typeof(ClassWithVec3), "ForClassWithVec3")]
[assembly: PackRoot(typeof(ContainerWithCritical), "ForContainerWithCritical", Compatible = true)]
[assembly: PackRoot(typeof(DateTime), "ForDateTime")]
[assembly: PackRoot(typeof(decimal), "ForDecimal")]
[assembly: PackRoot(typeof(Dictionary<int, int>), "ForDictionaryIntInt")]
[assembly: PackRoot(typeof(Dictionary<int, string>), "ForDictionaryIntString")]
[assembly: PackRoot(typeof(Dictionary<string, int>), "ForDictionaryStringInt")]
[assembly: PackRoot(typeof(Dictionary<string, List<int>>), "ForDictionaryStringListInt")]
[assembly: PackRoot(typeof(double), "ForDouble")]
[assembly: PackRoot(typeof(double?), "ForDoubleNullable")]
[assembly: PackRoot(typeof(float), "ForFloat")]
[assembly: PackRoot(typeof(float[]), "ForFloatArray")]
[assembly: PackRoot(typeof(float?), "ForFloatNullable")]
[assembly: PackRoot(typeof(HashSet<int>), "ForHashSetInt")]
[assembly: PackRoot(typeof(HashSet<string>), "ForHashSetString")]
[assembly: PackRoot(typeof(LargeDataStreamTests.IndexedBlob), "ForIndexedBlob")]
[assembly: PackRoot(typeof(int), "ForInt", Compatible = true)]
[assembly: PackRoot(typeof(int[]), "ForIntArray")]
[assembly: PackRoot(typeof(int[][]), "ForIntArrayArray")]
[assembly: PackRoot(typeof(int[][][]), "ForIntArrayArrayArray")]
[assembly: PackRoot(typeof(int[,,]), "ForIntCube")]
[assembly: PackRoot(typeof(int[,]), "ForIntMatrix")]
[assembly: PackRoot(typeof(int?), "ForIntNullable")]
[assembly: PackRoot(typeof(IntPair), "ForIntPair")]
[assembly: PackRoot(typeof(List<float>), "ForListFloat")]
[assembly: PackRoot(typeof(List<int>), "ForListInt")]
[assembly: PackRoot(typeof(List<List<int>>), "ForListListInt")]
[assembly: PackRoot(typeof(List<string>), "ForListString")]
[assembly: PackRoot(typeof(long), "ForLong")]
[assembly: PackRoot(typeof(MixedClass), "ForMixedClass")]
[assembly: PackRoot(typeof(OuterClass), "ForOuterClass")]
[assembly: PackRoot(typeof(OuterClassV1), "ForOuterClassV1", Compatible = true)]
[assembly: PackRoot(typeof(OuterClassV2), "ForOuterClassV2", Compatible = true)]
[assembly: PackRoot(typeof(PlayerV1), "ForPlayerV1", Compatible = true)]
[assembly: PackRoot(typeof(PlayerV2), "ForPlayerV2", Compatible = true)]
[assembly: PackRoot(typeof(PlayerV3), "ForPlayerV3", Compatible = true)]
[assembly: PackRoot(typeof(PlayerV4), "ForPlayerV4", Compatible = true)]
[assembly: PackRoot(typeof(PropOnlyClass), "ForPropOnlyClass")]
[assembly: PackRoot(typeof(PropStruct), "ForPropStruct")]
[assembly: PackRoot(typeof(Queue<int>), "ForQueueInt")]
[assembly: PackRoot(typeof(Queue<string>), "ForQueueString")]
[assembly: PackRoot(typeof(sbyte), "ForSbyte")]
[assembly: PackRoot(typeof(SelfRefClass), "ForSelfRefClass")]
[assembly: PackRoot(typeof(SelfRefNode), "ForSelfRefNode", Compatible = true)]
[assembly: PackRoot(typeof(short), "ForShort")]
[assembly: PackRoot(typeof(SimpleClass), "ForSimpleClass")]
[assembly: PackRoot(typeof(SortedDictionary<int, int>), "ForSortedDictionaryIntInt")]
[assembly: PackRoot(typeof(SortedDictionary<int, string>), "ForSortedDictionaryIntString")]
[assembly: PackRoot(typeof(SortedSet<int>), "ForSortedSetInt")]
[assembly: PackRoot(typeof(Stack<int>), "ForStackInt")]
[assembly: PackRoot(typeof(Stack<string>), "ForStackString")]
[assembly: PackRoot(typeof(LegacyReadTests.State), "ForState", Compatible = true)]
[assembly: PackRoot(typeof(string), "ForString", Compatible = true)]
[assembly: PackRoot(typeof(string[]), "ForStringArray")]
[assembly: PackRoot(typeof(TestByteEnum), "ForTestByteEnum")]
[assembly: PackRoot(typeof(TestEnum), "ForTestEnum")]
[assembly: PackRoot(typeof(TimeSpan), "ForTimeSpan")]
[assembly: PackRoot(typeof(uint), "ForUint")]
[assembly: PackRoot(typeof(ulong), "ForUlong")]
[assembly: PackRoot(typeof(Uri), "ForUri")]
[assembly: PackRoot(typeof(ushort), "ForUshort")]
[assembly: PackRoot(typeof(Vec2), "ForVec2", Compatible = true)]
[assembly: PackRoot(typeof(Vec3), "ForVec3")]
[assembly: PackRoot(typeof(Version), "ForVersion")]
[assembly: PackGroup("TwoValues", typeof(int), typeof(string))]
[assembly: PackGroup("TwoInts", typeof(int), typeof(int))]
[assembly: PackGroup("ThreeValues", typeof(int), typeof(float), typeof(string))]
[assembly: PackGroup("FourInts", typeof(int), typeof(int), typeof(int), typeof(int))]
[assembly: PackGroup("EightInts", typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int))]

namespace SP.ParityTests;

internal static class Checks
{
    internal static T RoundTrip<T>(WireCodec<T> codec, T value)
    {
        int size = codec.Size(value);
        var bytes = codec.Pack(value);
        Assert.AreEqual(size, bytes.Length);
        var window = new byte[size + 2];
        window[0] = 0xff;
        window[^1] = 0x7f;
        Assert.AreEqual(size, codec.Pack(value, window.AsSpan(1, size)));
        Assert.AreEqual(0xff, window[0]);
        Assert.AreEqual(0x7f, window[^1]);
        CollectionAssert.AreEqual(bytes, window[1..^1]);
        return codec.Unpack(window.AsSpan(1, size));
    }
}
