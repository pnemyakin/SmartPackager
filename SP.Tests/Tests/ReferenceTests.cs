using SP.Tests.DataClasses;

namespace SP.Tests.Tests;

[TestClass]
public class ReferenceTests
{
    // ── null ───────────────────────────────────────────────────────────────────
    [TestMethod]
    public void SelfRef_Null()
    {
        var p = Packager.Create<SelfRefClass?>();
        p.UnPack(p.PackUP(null), 0, out var result);
        Assert.IsNull(result);
    }

    // ── цепочка ──────────────────────────────────────────────────────────────
    [TestMethod]
    public void SelfRef_NoChain()
    {
        var p = Packager.Create<SelfRefClass>();
        var input = new SelfRefClass { Value = 42, Next = null };
        p.UnPack(p.PackUP(input), 0, out var result);
        Assert.AreEqual(42, result.Value);
        Assert.IsNull(result.Next);
    }

    [TestMethod]
    public void SelfRef_Chain3()
    {
        var p = Packager.Create<SelfRefClass>();
        var input = new SelfRefClass
        {
            Value = 1,
            Next  = new SelfRefClass
            {
                Value = 2,
                Next  = new SelfRefClass { Value = 3 }
            }
        };
        p.UnPack(p.PackUP(input), 0, out var r);
        Assert.AreEqual(1, r.Value);
        Assert.IsNotNull(r.Next);
        Assert.AreEqual(2, r.Next.Value);
        Assert.IsNotNull(r.Next.Next);
        Assert.AreEqual(3, r.Next.Next.Value);
        Assert.IsNull(r.Next.Next.Next);
    }

    // ── общая ссылка (два поля → один объект) ────────────────────────────────
    [TestMethod]
    public void SharedRef_SameObjectInNext()
    {
        // input.Next указывает на объект со Value=99
        var shared = new SelfRefClass { Value = 99 };
        var p      = Packager.Create<SelfRefClass>();
        var input  = new SelfRefClass { Value = 0, Next = shared };
        p.UnPack(p.PackUP(input), 0, out var result);
        Assert.AreEqual(99, result.Next!.Value);
    }

    // ── размер упакованных данных не равен 0 ─────────────────────────────────
    [TestMethod]
    public void CalcNeedSize_SelfRef_Positive()
    {
        var p    = Packager.Create<SelfRefClass>();
        var obj  = new SelfRefClass { Value = 1 };
        int size = p.CalcNeedSize(obj);
        Assert.IsTrue(size > 0, $"Ожидался size > 0, получили {size}");
    }
}
