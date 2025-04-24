using SmartPackager.ByteStack;
using System.Diagnostics;

namespace UnitTest
{
    //===========================================================//
    //*********** должен быть отестирован UnsafeArray ************
    //===========================================================//
    [TestClass]
    public class StackWriter_Test
    {
        [TestMethod]
        public void Test_WriteNum()
        {
            UnsafeArray.UseArray(new byte[512], 0, (ref UnsafeArray array) =>
            {
                StackWriter writer = new(array);
                writer.Write(1);
                writer.Write(2);
                writer.Write(3);
                Assert.AreEqual(array.Get<int>(0), 1);
                Assert.AreEqual(array.Get<int>(4), 2);
                Assert.AreEqual(array.Get<int>(8), 3);
            });
        }


        [TestMethod]
        public void Test_WriteArrayNum()
        {
            UnsafeArray.UseArray(new byte[512], 0, (ref UnsafeArray array) =>
            {
                StackWriter writer = new(array);
                writer.Write(new int[] { 1, 2, 3, 4, 5 });
                CollectionAssert.AreEqual(array.Get<int>(0, 5), new int[] { 1, 2, 3, 4, 5 });
            });
        }

        [TestMethod]
        public void Test_WriteLength()
        {
            UnsafeArray.UseArray(new byte[512], 0, (ref UnsafeArray array) =>
            {
                StackWriter writer = new(array);
                writer.WriteLength(55);
                Assert.AreEqual(array.Get<int>(0), 55);
            });
        }

        [TestMethod]
        public void Test_WriteReference()
        {
            UnsafeArray.UseArray(new byte[512], 0, (ref UnsafeArray array) =>
            {
                StackWriter writer = new(array);
                object obA = new();
                object obB = new();
                writer.MakeReference(obA); //0  - ref data      size 8 type long
                writer.Write(99);          //8  - int 99        size 4 type int
                writer.MakeReference(obA); //12 - ref to 8      size 8 type long
                writer.MakeReference(null);//20 - ref null      size 8 type long
                writer.MakeReference(obB); //28 - ref data      size 8 type long
                writer.Write(15);          //36 - int 15        size 4 type int



                Assert.AreEqual(array.Get<long>(0), RefPoint.DATA);
                Assert.AreEqual(array.Get<int>(8), 99);
                Assert.AreEqual(array.Get<long>(12), 8);
                Assert.AreEqual(array.Get<long>(20), RefPoint.NULL);
                Assert.AreEqual(array.Get<long>(28), RefPoint.DATA);
                Assert.AreEqual(array.Get<int>(36), 15);
            });
        }
    }
}