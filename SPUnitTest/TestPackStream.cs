namespace SPUnitTest
{
    [TestClass]
    public sealed class TestPackStream
    {
        [TestMethod]
        public void TestPack_PositionStart()
        {
            int data = 567;

            var packager = SmartPackager.Packager.Create<int>();
            Stream stream = new MemoryStream();

            stream.Position = 0;

            packager.PackUP(stream, 0, data);

            stream.Position = 0;

            packager.UnPack(stream, 0, out var Pdata);

            Assert.AreEqual(data, Pdata);
        }


        [TestMethod]
        public void TestPack_PositionEnd()
        {
            int data = 567;

            var packager = SmartPackager.Packager.Create<int>();
            Stream stream = new MemoryStream();

            stream.Position = 0;

            packager.PackUP(stream, 0, data);

            stream.Position = 3;

            packager.UnPack(stream, 0, out var Pdata);

            Assert.AreEqual(data, Pdata);
        }

        public void TestPack_Bag2025_0404()
        {

            SmartPackager.Collections.Generic.Dll.Plug(false);


            var pack1 = SmartPackager.Packager.Create<Dictionary<string, int>>();
            var pack2 = SmartPackager.Packager.Create<Dictionary<string, int>>();
            var pack3 = SmartPackager.Packager.Create<int>();

            var pack = SmartPackager.Packager.Create<Dictionary<string, int>>();
            Assert.AreEqual(pack.CalcNeedSize(null), 8);
            Assert.IsTrue(pack.CalcNeedSize(new Dictionary<string, int>()) > 8);

            pack.UnPack(pack.PackUP(null), 0, out var testD0);
            Assert.IsNull(testD0);

            var testD = new Dictionary<string, int>
            {
                { "a", 1 },
                { "b", 2 },
                { "c", 3 }
            };

            pack.UnPack(pack.PackUP(testD), 0, out testD);
            Assert.AreEqual(testD["a"], 1);
            Assert.AreEqual(testD["b"], 2);
            Assert.AreEqual(testD["c"], 3);
        }
    }
}
