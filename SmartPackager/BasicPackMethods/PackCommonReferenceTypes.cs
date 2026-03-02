using System;

namespace SmartPackager.BasicPackMethods
{
    using ByteStack;

    /// <summary>
    /// Упаковщик для Uri. Null-safe. Хранится как строка (OriginalString).
    /// </summary>
    internal class PackUri : IPackagerMethod<Uri>
    {
        public Type TargetType  => typeof(Uri);
        public bool IsFixedSize => false;

        public void GetSize(ref StackMeter meter, Uri source)
        {
            StringHelper.GetSize(ref meter, source?.OriginalString);
        }

        public void PackUP(ref StackWriter writer, Uri source)
        {
            StringHelper.Pack(ref writer, source?.OriginalString);
        }

        public void UnPack(ref StackReader reader, out Uri destination)
        {
            StringHelper.Unpack(ref reader, out string? s);
            destination = s == null ? null : new Uri(s, UriKind.RelativeOrAbsolute);
        }
    }

    /// <summary>
    /// Упаковщик для Version. Null-safe. Хранится как строка ("Major.Minor[.Build[.Revision]]").
    /// Поддерживает двух-, трёх- и четырёхкомпонентные версии.
    /// </summary>
    internal class PackVersion : IPackagerMethod<Version>
    {
        public Type TargetType  => typeof(Version);
        public bool IsFixedSize => false;

        public void GetSize(ref StackMeter meter, Version source)
        {
            StringHelper.GetSize(ref meter, source?.ToString());
        }

        public void PackUP(ref StackWriter writer, Version source)
        {
            StringHelper.Pack(ref writer, source?.ToString());
        }

        public void UnPack(ref StackReader reader, out Version destination)
        {
            StringHelper.Unpack(ref reader, out string? s);
            destination = s == null ? null : Version.Parse(s);
        }
    }

    /// <summary>
    /// Вспомогательные методы для упаковки строк без создания экземпляра IPackagerMethod.
    /// НЕ реализует IPackagerMethod&lt;string&gt; — иначе конфликтует с уже зарегистрированным PackString.
    /// </summary>
    internal static class StringHelper
    {
        public static void GetSize(ref StackMeter meter, string? s)
        {
            meter.AddLength();
            if (s != null) meter.Add<char>(s.Length);
        }

        public static void Pack(ref StackWriter writer, string? s)
        {
            if (s == null) { writer.WriteLength(-1); return; }
            writer.WriteLength(s.Length);
            writer.Write(s.ToCharArray());
        }

        public static void Unpack(ref StackReader reader, out string? s)
        {
            int len = reader.ReadLength();
            if (len < 0) { s = null; return; }
            s = new string(reader.Read<char>(len));
        }
    }
}
