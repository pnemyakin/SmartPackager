using System;
using System.Collections.Generic;

namespace SmartPackager.BasicPackMethods
{
    using ByteStack;

    /// <summary>
    /// Упаковщик для List&lt;T&gt;. Null-safe. Делегирует упаковку элементов через IPackagerMethod&lt;T&gt;.
    /// Регистрируется автоматически как открытый обобщённый тип (SetupPackMethods).
    /// </summary>
    internal class PackList<T> : IPackagerMethod<List<T>>
    {
        // Ленивая инициализация: GetMethod<T>() требует завершённой инициализации Packager.
        // Поле инициализируется при первом использовании, не в конструкторе.
        private IPackagerMethod<T>? _elemPacker;
        private IPackagerMethod<T> Elem => _elemPacker ??= Packager.GetMethod<T>();

        public Type TargetType => typeof(List<T>);
        public bool IsFixedSize => false;

        public void GetSize(ref StackMeter meter, List<T> source)
        {
            meter.AddLength(); // для длины (-1 = null, >=0 = кол-во элементов)
            if (source != null)
                for (int i = 0; i < source.Count; i++)
                    Elem.GetSize(ref meter, source[i]);
        }

        public void PackUP(ref StackWriter writer, List<T> source)
        {
            if (source == null)
            {
                writer.WriteLength(-1);
                return;
            }
            writer.WriteLength(source.Count);
            for (int i = 0; i < source.Count; i++)
                Elem.PackUP(ref writer, source[i]);
        }

        public void UnPack(ref StackReader reader, out List<T> destination)
        {
            int count = reader.ReadLength();
            if (count < 0)
            {
                destination = null;
                return;
            }
            reader.ValidateCount(count);
            destination = new List<T>(CollectionSafety.SafeCapacity(count));
            for (int i = 0; i < count; i++)
            {
                Elem.UnPack(ref reader, out T item);
                destination.Add(item);
            }
        }
    }
}
