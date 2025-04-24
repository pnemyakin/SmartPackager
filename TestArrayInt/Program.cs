using SmartPackager;

var pack = Packager.Create<Test[,]>();
Test[,] kk = new Test[10, 10];

for(int i = 0; i < 10; i++)
{
    for(int j = 0; j < 10; j++)
    {
        kk[i, j] = new()
        {
            x1 = i,
            y2 = j,
            z3 = i + j,
            w4 = i * j
        };
    }
}
var bytes = pack.PackUP(kk);
pack.UnPack(bytes, 0, out var kk2);

for (int i = 0; i < 10; i++)
{
    for (int j = 0; j < 10; j++)
    {

        System.Diagnostics.Debug.Assert(kk[i, j].x1 == kk2[i, j].x1 && kk[i, j].y2 == kk2[i, j].y2 && kk[i, j].z3 == kk2[i, j].z3 && kk[i, j].w4 == kk2[i, j].w4);
    }
}


Console.WriteLine(bytes);


public class Test
{
    public int x1;
    public int y2;
    public int z3;
    public int w4;
}