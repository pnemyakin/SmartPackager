using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartPackager.Collections.Generic
{
    using SmartPackager;
    using SmartPackager.ByteStack;

    public class PackList<Value> : IPackagerMethod<List<Value>>
    {
        private static readonly IPackagerMethod<Value[]> PackBase = Packager.GetMethod<Value[]>();

        public Type TargetType => typeof(List<Value>);

        public bool IsFixedSize => false;

        public void GetSize(ref StackMeter meter, List<Value> source)
        {
            Value[] data = null;
            if (source != null)
                data = source.ToArray();
            PackBase.GetSize(ref meter, data);
        }

        public void PackUP(ref StackWriter writer, List<Value> source)
        {
            Value[] data = null;
            if (source != null)
                data = source.ToArray();
            PackBase.PackUP(ref writer, data);

        }

        public void UnPack(ref StackReader reader, out List<Value> destination)
        {
            PackBase.UnPack(ref reader, out var data);
            if (data != null)
            {
                destination = data.ToList();
            }
            else
            {
                destination = null;
            }
        }
    }
}