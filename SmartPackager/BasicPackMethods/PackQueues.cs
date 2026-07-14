using System;
using System.Collections.Generic;

namespace SmartPackager.BasicPackMethods
{
    using ByteStack;

    /// <summary>
    /// Упаковщик для Queue&lt;T&gt;. Null-safe. Порядок FIFO сохраняется.
    /// </summary>
    internal class PackQueue<T> : IPackagerMethod<Queue<T>>
    {
        private IPackagerMethod<T>? _elem;
        private IPackagerMethod<T> Elem => _elem ??= Packager.GetMethod<T>();

        public Type TargetType  => typeof(Queue<T>);
        public bool IsFixedSize => false;

        public void GetSize(ref StackMeter meter, Queue<T> source)
        {
            meter.AddLength();
            if (source != null)
                foreach (T item in source) // front → back
                    Elem.GetSize(ref meter, item);
        }

        public void PackUP(ref StackWriter writer, Queue<T> source)
        {
            if (source == null) { writer.WriteLength(-1); return; }
            writer.WriteLength(source.Count);
            foreach (T item in source) // front → back
                Elem.PackUP(ref writer, item);
        }

        public void UnPack(ref StackReader reader, out Queue<T> destination)
        {
            int count = reader.ReadLength();
            if (count < 0) { destination = null; return; }
            reader.ValidateCount(count);
            destination = new Queue<T>(CollectionSafety.SafeCapacity(count));
            for (int i = 0; i < count; i++)
            {
                Elem.UnPack(ref reader, out T item);
                destination.Enqueue(item); // восстанавливает front→back порядок
            }
        }
    }

    /// <summary>
    /// Упаковщик для Stack&lt;T&gt;. Null-safe. Порядок элементов сохраняется (вершина стека — сверху).
    /// </summary>
    internal class PackStack<T> : IPackagerMethod<Stack<T>>
    {
        private IPackagerMethod<T>? _elem;
        private IPackagerMethod<T> Elem => _elem ??= Packager.GetMethod<T>();

        public Type TargetType  => typeof(Stack<T>);
        public bool IsFixedSize => false;

        public void GetSize(ref StackMeter meter, Stack<T> source)
        {
            meter.AddLength();
            if (source != null)
                foreach (T item in source) // top → bottom
                    Elem.GetSize(ref meter, item);
        }

        public void PackUP(ref StackWriter writer, Stack<T> source)
        {
            if (source == null) { writer.WriteLength(-1); return; }
            writer.WriteLength(source.Count);
            foreach (T item in source) // top → bottom
                Elem.PackUP(ref writer, item);
        }

        public void UnPack(ref StackReader reader, out Stack<T> destination)
        {
            int count = reader.ReadLength();
            if (count < 0) { destination = null; return; }
            reader.ValidateCount(count);

            // Читаем top→bottom, пушим в обратном порядке (bottom сначала),
            // чтобы оригинальный top оказался сверху.
            // Список растёт по мере чтения — не доверяем count из буфера для предаллокации.
            var temp = new List<T>(CollectionSafety.SafeCapacity(count));
            for (int i = 0; i < count; i++)
            {
                Elem.UnPack(ref reader, out T item);
                temp.Add(item);
            }

            destination = new Stack<T>(CollectionSafety.SafeCapacity(count));
            for (int i = temp.Count - 1; i >= 0; i--)
                destination.Push(temp[i]);
        }
    }
}
