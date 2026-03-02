using System;

namespace SmartPackager.BasicPackMethods
{
    using ByteStack;

    /// <summary>
    /// Упаковщик для Nullable&lt;T&gt; (т.е. int?, float?, и любой T? где T : struct).
    /// Формат: [byte 0=null / 1=hasValue] + [T value, только если hasValue=1]
    /// </summary>
    internal class PackNullable<T> : IPackagerMethod<T?> where T : struct
    {
        private IPackagerMethod<T>? _inner;
        private IPackagerMethod<T> Inner => _inner ??= Packager.GetMethod<T>();

        public Type TargetType  => typeof(T?);
        public bool IsFixedSize => false;

        public void GetSize(ref StackMeter meter, T? source)
        {
            meter.Add<byte>(1); // флаг hasValue
            if (source.HasValue)
                Inner.GetSize(ref meter, source.Value);
        }

        public void PackUP(ref StackWriter writer, T? source)
        {
            if (!source.HasValue)
            {
                writer.Write((byte)0);
                return;
            }
            writer.Write((byte)1);
            Inner.PackUP(ref writer, source.Value);
        }

        public void UnPack(ref StackReader reader, out T? destination)
        {
            byte flag = reader.Read<byte>();
            if (flag == 0)
            {
                destination = null;
                return;
            }
            Inner.UnPack(ref reader, out T val);
            destination = val;
        }
    }
}
