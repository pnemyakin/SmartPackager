namespace SP.Tests;

internal static class TestHelpers
{
    /// <summary>Упаковывает и распаковывает значение, возвращая результат.</summary>
    public static T RoundTrip<T>(T data)
    {
        var packer = Packager.Create<T>();
        byte[] bytes = packer.PackUP(data);
        packer.UnPack(bytes, 0, out T result);
        return result;
    }
}
