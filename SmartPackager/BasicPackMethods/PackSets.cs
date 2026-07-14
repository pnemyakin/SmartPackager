using System;
using System.Collections.Generic;

namespace SmartPackager.BasicPackMethods
{
    using ByteStack;

    /// <summary>
    /// Упаковщик для HashSet&lt;T&gt;. Null-safe.
    /// При распаковке использует EqualityComparer&lt;T&gt;.Default.
    /// </summary>
    internal class PackHashSet<T> : IPackagerMethod<HashSet<T>>
    {
        private IPackagerMethod<T>? _elem;
        private IPackagerMethod<T> Elem => _elem ??= Packager.GetMethod<T>();

        public Type TargetType  => typeof(HashSet<T>);
        public bool IsFixedSize => false;

        public void GetSize(ref StackMeter meter, HashSet<T> source)
        {
            meter.AddLength();
            if (source != null)
                foreach (T item in source)
                    Elem.GetSize(ref meter, item);
        }

        public void PackUP(ref StackWriter writer, HashSet<T> source)
        {
            if (source == null) { writer.WriteLength(-1); return; }
            writer.WriteLength(source.Count);
            foreach (T item in source)
                Elem.PackUP(ref writer, item);
        }

        public void UnPack(ref StackReader reader, out HashSet<T> destination)
        {
            int count = reader.ReadLength();
            if (count < 0) { destination = null; return; }
            reader.ValidateCount(count);
            destination = new HashSet<T>(CollectionSafety.SafeCapacity(count));
            for (int i = 0; i < count; i++)
            {
                Elem.UnPack(ref reader, out T item);
                destination.Add(item);
            }
        }
    }

    /// <summary>
    /// Упаковщик для SortedSet&lt;T&gt;. Null-safe.
    /// При распаковке использует Comparer&lt;T&gt;.Default.
    /// </summary>
    internal class PackSortedSet<T> : IPackagerMethod<SortedSet<T>>
    {
        private IPackagerMethod<T>? _elem;
        private IPackagerMethod<T> Elem => _elem ??= Packager.GetMethod<T>();

        public Type TargetType  => typeof(SortedSet<T>);
        public bool IsFixedSize => false;

        public void GetSize(ref StackMeter meter, SortedSet<T> source)
        {
            meter.AddLength();
            if (source != null)
                foreach (T item in source)
                    Elem.GetSize(ref meter, item);
        }

        public void PackUP(ref StackWriter writer, SortedSet<T> source)
        {
            if (source == null) { writer.WriteLength(-1); return; }
            writer.WriteLength(source.Count);
            foreach (T item in source)
                Elem.PackUP(ref writer, item);
        }

        public void UnPack(ref StackReader reader, out SortedSet<T> destination)
        {
            int count = reader.ReadLength();
            if (count < 0) { destination = null; return; }
            reader.ValidateCount(count);
            destination = new SortedSet<T>();
            for (int i = 0; i < count; i++)
            {
                Elem.UnPack(ref reader, out T item);
                destination.Add(item);
            }
        }
    }
}
