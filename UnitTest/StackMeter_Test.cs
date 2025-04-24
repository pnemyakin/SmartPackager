using SmartPackager.ByteStack;

namespace UnitTest
{
    [TestClass]
    public class StackMeter_Test
    {
        [TestMethod]
        public void Test_CalcLength()
        {
            StackMeter Meter = new();
            Assert.AreEqual(Meter.GetCalcLength(), 0);
        }
        [TestMethod]
        public void Test_Add()
        {
            StackMeter Meter = new();
            Meter.Add<int>();
            Assert.AreEqual(Meter.GetCalcLength(), 4);
            Meter.Add<int>();
            Assert.AreEqual(Meter.GetCalcLength(), 8);
            Meter.Add<long>();
            Assert.AreEqual(Meter.GetCalcLength(), 16);
        }
        [TestMethod]
        public void Test_AddArray()
        {
            StackMeter Meter = new();
            Meter.Add<int>(5);
            Assert.AreEqual(Meter.GetCalcLength(), 4 * 5);
            Meter.Add<long>();
            Assert.AreEqual(Meter.GetCalcLength(), 4 * 5 + 8);
        }
        [TestMethod]
        public void Test_AddLength()
        {
            StackMeter Meter = new();
            Meter.Add<int>();
            Assert.AreEqual(Meter.GetCalcLength(), 4);
            Meter.AddLength();
            Assert.AreEqual(Meter.GetCalcLength(), 8);
            Meter.Add<long>();
            Assert.AreEqual(Meter.GetCalcLength(), 16);
        }
        [TestMethod]
        public void Test_AddReference()
        {
            StackMeter Meter = new();
            object obA = new();
            object obB = new();
            Meter.MakeReference(obA);    //8
            Meter.AddFixedSize(6);      //8+6
            Meter.MakeReference(obA);   //8+6+8
            Meter.MakeReference(null);  //8+6+8+8
            Meter.MakeReference(obB);   //8+6+8+8+8
            Meter.AddFixedSize(2);      //8+6+8+8+8+2

            Assert.AreEqual(Meter.GetCalcLength(), 8 + 6 + 8 + 8 + 8 + 2);
        }
    }
}
