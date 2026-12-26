using SmartPackager;
using SmartPackager.Automatic;
using SP.Contracts;

[assembly: PackRoot(typeof(External), "External")]
[assembly: PackRoot(typeof(Box<int>), "IntBox")]

namespace SP.Contracts;

[SearchPrivateFields]
public class Parent
{
    private int key;
    public int BaseKey() => key;
    protected void SetBase(int value) => key = value;
}

[SearchPrivateFields]
public sealed class External : Parent
{
    private int key;
    public External() { }
    public External(int a, int b) { SetBase(a); key = b; }
    public int Key() => key;
}

[SearchPrivateFields]
public sealed class Box<T>
{
    private T value;
    public Box() { }
    public Box(T v) => value = v;
    public T Get() => value;
}
