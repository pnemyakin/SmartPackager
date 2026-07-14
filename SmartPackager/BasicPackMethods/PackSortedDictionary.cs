using System;
using System.Collections.Generic;

namespace SmartPackager.BasicPackMethods
{
    using ByteStack;

    /// <summary>
    /// Упаковщик для SortedDictionary&lt;TKey, TValue&gt;. Null-safe.
    /// При распаковке использует Comparer&lt;TKey&gt;.Default.
    /// </summary>
    internal class PackSortedDictionary<TKey, TValue> : IPackagerMethod<SortedDictionary<TKey, TValue>>
    {
        private IPackagerMethod<TKey>?   _key;
        private IPackagerMethod<TValue>? _val;

        private IPackagerMethod<TKey>   Key => _key ??= Packager.GetMethod<TKey>();
        private IPackagerMethod<TValue> Val => _val ??= Packager.GetMethod<TValue>();

        public Type TargetType  => typeof(SortedDictionary<TKey, TValue>);
        public bool IsFixedSize => false;

        public void GetSize(ref StackMeter meter, SortedDictionary<TKey, TValue> source)
        {
            meter.AddLength();
            if (source != null)
                foreach (var kvp in source)
                {
                    Key.GetSize(ref meter, kvp.Key);
                    Val.GetSize(ref meter, kvp.Value);
                }
        }

        public void PackUP(ref StackWriter writer, SortedDictionary<TKey, TValue> source)
        {
            if (source == null) { writer.WriteLength(-1); return; }
            writer.WriteLength(source.Count);
            foreach (var kvp in source)
            {
                Key.PackUP(ref writer, kvp.Key);
                Val.PackUP(ref writer, kvp.Value);
            }
        }

        public void UnPack(ref StackReader reader, out SortedDictionary<TKey, TValue> destination)
        {
            int count = reader.ReadLength();
            if (count < 0) { destination = null; return; }
            reader.ValidateCount(count);
            destination = new SortedDictionary<TKey, TValue>();
            for (int i = 0; i < count; i++)
            {
                Key.UnPack(ref reader, out TKey k);
                Val.UnPack(ref reader, out TValue v);
                destination[k] = v;
            }
        }
    }
}
