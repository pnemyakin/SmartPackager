using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartPackager.Collections.Generic
{
    using SmartPackager;
    using SmartPackager.ByteStack;
    using System.Runtime.InteropServices;

    public class PackDictionary<Key, Value> : IPackagerMethod<Dictionary<Key, Value>>
    {
        private static readonly IPackagerMethod<KeyVal<Key, Value>[]> PackBase = Packager.GetMethod<KeyVal<Key, Value>[]>();

        public Type TargetType => typeof(Dictionary<Key, Value>);

        public bool IsFixedSize => false;

        public void GetSize(ref StackMeter meter, Dictionary<Key, Value> source)
        {
            KeyVal<Key, Value>[] data = null;
            if (source != null)
                data = (from item in source select new KeyVal<Key, Value>(item.Key, item.Value)).ToArray();
            PackBase.GetSize(ref meter, data);
        }

        public void PackUP(ref StackWriter writer, Dictionary<Key, Value> source)
        {
            KeyVal<Key, Value>[] data = null;
            if (source != null)
                data = (from item in source select new KeyVal<Key, Value>(item.Key, item.Value)).ToArray();
            PackBase.PackUP(ref writer, data);

        }

        public void UnPack(ref StackReader reader, out Dictionary<Key, Value> destination)
        {
            PackBase.UnPack(ref reader, out var data);
            if (data != null)
            {
                destination = data.ToDictionary(x => x.K, x => x.V);
            }
            else
            {
                destination = null;
            }
        }
    }

    public struct KeyVal<Key, Value>
    {
        public Key K;
        public Value V;

        public KeyVal(Key k, Value v)
        {
            K = k;
            V = v;
        }
    }
}