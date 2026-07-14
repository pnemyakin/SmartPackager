using System;
using System.Collections.Generic;

namespace SmartPackager.BasicPackMethods
{
    using ByteStack;

    /// <summary>
    /// Упаковщик для Dictionary&lt;TKey, TValue&gt;. Null-safe.
    /// Формат: [int count] ( [TKey key] [TValue value] ) × count
    /// -1 в count означает null.
    /// </summary>
    internal class PackDictionary<TKey, TValue> : IPackagerMethod<Dictionary<TKey, TValue>>
    {
        private IPackagerMethod<TKey>?   _keyPacker;
        private IPackagerMethod<TValue>? _valPacker;

        private IPackagerMethod<TKey>   Key => _keyPacker ??= Packager.GetMethod<TKey>();
        private IPackagerMethod<TValue> Val => _valPacker ??= Packager.GetMethod<TValue>();

        public Type TargetType => typeof(Dictionary<TKey, TValue>);
        public bool IsFixedSize => false;

        public void GetSize(ref StackMeter meter, Dictionary<TKey, TValue> source)
        {
            meter.AddLength(); // count slot
            if (source != null)
                foreach (var kvp in source)
                {
                    Key.GetSize(ref meter, kvp.Key);
                    Val.GetSize(ref meter, kvp.Value);
                }
        }

        public void PackUP(ref StackWriter writer, Dictionary<TKey, TValue> source)
        {
            if (source == null)
            {
                writer.WriteLength(-1);
                return;
            }
            writer.WriteLength(source.Count);
            foreach (var kvp in source)
            {
                Key.PackUP(ref writer, kvp.Key);
                Val.PackUP(ref writer, kvp.Value);
            }
        }

        public void UnPack(ref StackReader reader, out Dictionary<TKey, TValue> destination)
        {
            int count = reader.ReadLength();
            if (count < 0)
            {
                destination = null;
                return;
            }
            reader.ValidateCount(count);
            destination = new Dictionary<TKey, TValue>(CollectionSafety.SafeCapacity(count));
            for (int i = 0; i < count; i++)
            {
                Key.UnPack(ref reader, out TKey k);
                Val.UnPack(ref reader, out TValue v);
                destination[k] = v;
            }
        }
    }
}
