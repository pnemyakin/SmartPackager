namespace SP.ParityTests;

[TestClass]
public class ReferenceTests
{
    [TestMethod]
    public void SelfRef_Null()
    {
        var p = ForSelfRefClass;
        var result = p.Unpack(p.Pack(null!));
        Assert.IsNull(result);
    }

    [TestMethod]
    public void SelfRef_NoChain()
    {
        var p = ForSelfRefClass;
        var input = new SelfRefClass { Value = 42, Next = null };
        var result = p.Unpack(p.Pack(input));
        Assert.AreEqual(42, result.Value);
        Assert.IsNull(result.Next);
    }

    [TestMethod]
    public void SelfRef_Chain3()
    {
        var p = ForSelfRefClass;
        var input = new SelfRefClass
        {
            Value = 1,
            Next  = new SelfRefClass
            {
                Value = 2,
                Next  = new SelfRefClass { Value = 3 }
            }
        };
        var r = p.Unpack(p.Pack(input));
        Assert.AreEqual(1, r.Value);
        Assert.IsNotNull(r.Next);
        Assert.AreEqual(2, r.Next.Value);
        Assert.IsNotNull(r.Next.Next);
        Assert.AreEqual(3, r.Next.Next.Value);
        Assert.IsNull(r.Next.Next.Next);
    }

    [TestMethod]
    public void SharedRef_SameObjectInNext()
    {
        var shared = new SelfRefClass { Value = 99 };
        var p      = ForSelfRefClass;
        var input  = new SelfRefClass { Value = 0, Next = shared };
        var result = p.Unpack(p.Pack(input));
        Assert.AreEqual(99, result.Next!.Value);
    }

    [TestMethod]
    public void CalcNeedSize_SelfRef_Positive()
    {
        var p    = ForSelfRefClass;
        var obj  = new SelfRefClass { Value = 1 };
        int size = p.Size(obj);
        Assert.IsTrue(size > 0, $"Ожидался size > 0, получили {size}");
    }
}
