using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;

namespace SmartPackager.Automatic
{
    using ByteStack;
    using System.Runtime.InteropServices;
    using PMAE = PackManagedAutomaticExtension_PackArray;

    internal static class PackManagedAutomaticExtension_PackArray
    {
        private static MethodInfo PackArray_MethodInfo => typeof(PMAE).GetMethod(nameof(PMAE.PackArray), MethodUtil.BindingFind);
        private static MethodInfo PackArrayRankOne_MethodInfo => typeof(PMAE).GetMethod(nameof(PMAE.PackArrayRankOne), MethodUtil.BindingFind);


        private delegate void Delegate_PackArray<TArray>(PackManagedAutomatic<TArray> pma);
        private delegate void Delegate_PackArrayRankOne<TElement>(PackManagedAutomatic<TElement[]> pma, IPackagerMethod<TElement> pack);

        public static void Make<TArray>(PackManagedAutomatic<TArray> pma)
        {
            var mi = PackArray_MethodInfo.MakeGenericMethod(typeof(TArray), typeof(TArray).GetElementType());
            var dpa = (Delegate_PackArray<TArray>)mi.CreateDelegate(typeof(Delegate_PackArray<TArray>));
            dpa(pma);
        }



        private static void PackArray<TArray, TElement>(PackManagedAutomatic<TArray> pma) where TArray : class
        {
            IPackagerMethod<TElement> pack = Packager.GetMethod<TElement>();

            if (typeof(TArray).GetArrayRank() == 1)
            {
                PackArrayRankOne((PackManagedAutomatic<TElement[]>)(object)pma, pack);
            }
            else
            {
                PackArrayRankMulty((PackManagedAutomatic<TArray>)(object)pma, pack);
            }

        }

        private static void PackArrayRankOne<TElement>(PackManagedAutomatic<TElement[]> pma, IPackagerMethod<TElement> pack)
        {
            void MainPackUp(ref StackWriter writer, TElement[] source, GenericPackUP<TElement[]> packUP)
            {
                if (writer.MakeReference(source))
                {
                    writer.WriteLength(source.Length);
                    packUP(ref writer, source);
                }
            }

            pma.MainPackUp = MainPackUp;

            if (pack.IsFixedSize && typeof(TElement).IsUnManaged())
            {
                void MainUnPack(ref StackReader reader, out TElement[] destination, GenericUnPack<TElement[]> unPack)
                {
                    if (reader.ReadReference())
                    {
                        destination = reader.GetReferenceObject<TElement[]>();
                    }
                    else
                    {
                        destination = null;
                        reader.AttachReference(destination);
                        int arrLen = reader.ReadLength();
                        destination = new TElement[arrLen];
                        unPack(ref reader, ref destination);
                    }
                }

                pma.MainUnPack = MainUnPack;
            }
            else
            {
                void MainUnPack(ref StackReader reader, out TElement[] destination, GenericUnPack<TElement[]> unPack)
                {
                    if (reader.ReadReference())
                    {
                        destination = reader.GetReferenceObject<TElement[]>();
                    }
                    else
                    {
                        destination = null;
                        reader.AttachReference(destination);
                        int arrLen = reader.ReadLength();
                        destination = new TElement[arrLen];
                        unPack(ref reader, ref destination);
                    }
                }

                pma.MainUnPack = MainUnPack;
            }

            void MainGetSize(ref StackMeter meter, TElement[] source, GenericGetSize<TElement[]> getSize)
            {
                if (meter.MakeReference(source))
                {
                    meter.AddLength();
                    getSize(ref meter, source);
                }
            }
            pma.MainGetSize = MainGetSize;

            if (pack.IsFixedSize)
            {
                var meterLocal = new StackMeter();
                pack.GetSize(ref meterLocal, default);
                int oneSize = meterLocal.GetCalcLengthInt();

                void GetSize(ref StackMeter meter, TElement[] source)
                {
                    meter.AddFixedSize(oneSize * source.Length);
                }

                pma.MembersGetSize = GetSize;
            }
            else
            {
                void GetSize(ref StackMeter meter, TElement[] source)
                {
                    for (int i = 0; i < source.Length; i++)
                        pack.GetSize(ref meter, source[i]);
                }

                pma.MembersGetSize = GetSize;
            }

            if (typeof(TElement).IsUnManaged())
            {
                MemoryCopy(pma);
            }
            else
            {
                void MemberPackUP(ref StackWriter writer, TElement[] source)
                {
                    for (int i = 0; i < source.Length; i++)
                        pack.PackUP(ref writer, source[i]);
                }

                void MemberUnPack(ref StackReader reader, ref TElement[] destination)
                {
                    for (int i = 0; i < destination.Length; i++)
                        pack.UnPack(ref reader, out destination[i]);
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
        }

        private static void PackArrayRankMulty<TElement, TArray>(PackManagedAutomatic<TArray> pma, IPackagerMethod<TElement> pack) where TArray : class
        {
            var arrayLength = FastGetSetValue.BuildUntypedGetter<TArray, int>
                (typeof(TArray).GetProperty(nameof(Array.Length), BindingFlags.Public | BindingFlags.Instance));

            var methodRankLength = typeof(TArray).GetMethod(nameof(Array.GetLength), BindingFlags.Public | BindingFlags.Instance);
            var rankLength = (Func<TArray, int, int>)methodRankLength.CreateDelegate(typeof(Func<TArray, int, int>));

            int rank = typeof(TArray).GetArrayRank();

            //размер одной структуры в памяти
            int oneSizeInMemory = Marshal.SizeOf<TElement>();

            void MainPackUp(ref StackWriter writer, TArray source, GenericPackUP<TArray> packUP)
            {
                if (writer.MakeReference(source))
                {
                    writer.WriteLength(arrayLength(source));
                    for (int i = 0; i < rank; i++)
                        writer.WriteLength(rankLength(source, i));
                    packUP(ref writer, source);
                }
            }

            pma.MainPackUp = MainPackUp;
            void MainUnPack(ref StackReader reader, out TArray destination, GenericUnPack<TArray> unPack)
            {
                if (reader.ReadReference())
                {
                    destination = reader.GetReferenceObject<TArray>();
                }
                else
                {
                    destination = null;
                    reader.AttachReference(destination);
                    int arrLen = reader.ReadLength();
                    int[] ranks = new int[rank];
                    for (int i = 0; i < rank; i++)
                    {
                        ranks[i] = reader.ReadLength();
                    }
                    destination = (TArray)(object)Array.CreateInstance(typeof(TElement), ranks);
                    unPack(ref reader, ref destination);
                }
            }
            pma.MainUnPack = MainUnPack;

            void MainGetSize(ref StackMeter meter, TArray source, GenericGetSize<TArray> getSize)
            {
                if (meter.MakeReference(source))
                {
                    meter.AddFixedSize((rank + 1) * sizeof(int));
                    getSize(ref meter, source);
                }
            }
            pma.MainGetSize = MainGetSize;


            if (typeof(TElement).IsUnManaged())
            {
                var meterLocal = new StackMeter();
                pack.GetSize(ref meterLocal, default);
                int oneSize = meterLocal.GetCalcLengthInt();

                void GetSize(ref StackMeter meter, TArray source)
                {
                    meter.AddFixedSize(oneSize * arrayLength(source));
                }

                pma.MembersGetSize = GetSize;
            }
            else
            {
                if (pack.IsFixedSize)
                {
                    var meterLocal = new StackMeter();
                    pack.GetSize(ref meterLocal, default);
                    int oneSize = meterLocal.GetCalcLengthInt();

                    [SecurityCritical]
                    unsafe void GetSize(ref StackMeter meter, TArray source)
                    {
                        meter.AddFixedSize(oneSize * arrayLength(source));
                    }

                    pma.MembersGetSize = GetSize;
                }
                else
                {
                    //Если это класс и он передаётся ссылкой
                    if (typeof(TElement).IsByRef)
                    {
                        [SecurityCritical]
                        unsafe void GetSize(ref StackMeter meter, TArray source)
                        {
                            int length = arrayLength(source);
                            var handle = GCHandle.Alloc(source, GCHandleType.Normal);
                            try
                            {
                                IntPtr* arrayPtr = (IntPtr*)Marshal.UnsafeAddrOfPinnedArrayElement((Array)(object)source, 0);

                                for (int i = 0; i < length; i++)
                                {
                                    pack.GetSize(ref meter, Unsafe.AsRef<TElement>(arrayPtr + i));
                                }
                            }
                            finally
                            {
                                handle.Free();
                            }
                        }

                        pma.MembersGetSize = GetSize;
                    }
                    else //если это структура
                    {
                        [SecurityCritical]
                        unsafe void GetSize(ref StackMeter meter, TArray source)
                        {
                            int length = arrayLength(source);
                            var handle = GCHandle.Alloc(source, GCHandleType.Normal);
                            try
                            {
                                IntPtr* arrayPtr = (IntPtr*)Marshal.UnsafeAddrOfPinnedArrayElement((Array)(object)source, 0);

                                for (int i = 0; i < length; i++)
                                {
                                    pack.GetSize(ref meter, Unsafe.Read<TElement>(arrayPtr + i * oneSizeInMemory));
                                }
                            }
                            finally
                            {
                                handle.Free();
                            }
                        }

                        pma.MembersGetSize = GetSize;
                    }
                }
            }

            if (typeof(TElement).IsUnManaged())
            {
                var meterLocal = new StackMeter();
                pack.GetSize(ref meterLocal, default);
                int oneSize = meterLocal.GetCalcLengthInt();

                [SecurityCritical]
                unsafe void MemberPackUP(ref StackWriter writer, TArray source)
                {
                    var handle = GCHandle.Alloc(source, GCHandleType.Normal);
                    try
                    {
                        IntPtr* arrayPtr = (IntPtr*)Marshal.UnsafeAddrOfPinnedArrayElement((Array)(object)source, 0);
                        writer.Write(arrayPtr, arrayLength(source) * oneSize);
                    }
                    finally
                    {
                        handle.Free();
                    }
                }

                [SecurityCritical]
                unsafe void MemberUnPack(ref StackReader reader, ref TArray destination)
                {
                    var handle = GCHandle.Alloc(destination, GCHandleType.Normal);
                    try
                    {
                        IntPtr* arrayPtr = (IntPtr*)Marshal.UnsafeAddrOfPinnedArrayElement((Array)(object)destination, 0);
                        reader.Read(arrayPtr, arrayLength(destination) * oneSize);
                    }
                    finally
                    {
                        handle.Free();
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
            else
            {
                //Если это класс и он передаётся ссылкой
                if (typeof(TElement).IsByRef)
                {
                    [SecurityCritical]
                    unsafe void MemberPackUP(ref StackWriter writer, TArray source)
                    {
                        var handle = GCHandle.Alloc(source, GCHandleType.Normal);
                        try
                        {
                            int arrayLen = arrayLength(source);
                            IntPtr* arrayPtr = (IntPtr*)Marshal.UnsafeAddrOfPinnedArrayElement((Array)(object)source, 0);

                            for (int i = 0; i < arrayLen; i++)
                            {
                                pack.PackUP(ref writer, Unsafe.AsRef<TElement>(arrayPtr + i));
                            }
                        }
                        finally
                        {
                            handle.Free();
                        }
                    }

                    [SecurityCritical]
                    unsafe void MemberUnPack(ref StackReader reader, ref TArray destination)
                    {
                        var handle = GCHandle.Alloc(destination, GCHandleType.Normal);
                        try
                        {
                            int arrayLen = arrayLength(destination);
                            IntPtr* arrayPtr = (IntPtr*)Marshal.UnsafeAddrOfPinnedArrayElement((Array)(object)destination, 0);

                            for (int i = 0; i < arrayLen; i++)
                                pack.UnPack(ref reader, out Unsafe.AsRef<TElement>(arrayPtr + i));
                        }
                        finally
                        {
                            handle.Free();
                        }
                    }

                    pma.MembersPackUp = MemberPackUP;
                    pma.MembersUnPack = MemberUnPack;
                }
                else //если это структура
                {
                    [SecurityCritical]
                    unsafe void MemberPackUP(ref StackWriter writer, TArray source)
                    {
                        var handle = GCHandle.Alloc(source, GCHandleType.Normal);
                        try
                        {
                            int arrayLen = arrayLength(source);
                            IntPtr* arrayPtr = (IntPtr*)Marshal.UnsafeAddrOfPinnedArrayElement((Array)(object)source, 0);

                            for (int i = 0; i < arrayLen; i++)
                            {
                                pack.PackUP(ref writer, Unsafe.Read<TElement>(arrayPtr + i * oneSizeInMemory));
                            }
                        }
                        finally
                        {
                            handle.Free();
                        }
                    }

                    [SecurityCritical]
                    unsafe void MemberUnPack(ref StackReader reader, ref TArray destination)
                    {
                        var handle = GCHandle.Alloc(destination, GCHandleType.Normal);
                        try
                        {
                            int arrayLen = arrayLength(destination);
                            IntPtr* arrayPtr = (IntPtr*)Marshal.UnsafeAddrOfPinnedArrayElement((Array)(object)destination, 0);

                            for (int i = 0; i < arrayLen; i++)
                            {
                                pack.UnPack(ref reader, out var data);
                                Unsafe.Write(arrayPtr + i * oneSizeInMemory, data);
                            }
                        }
                        finally
                        {
                            handle.Free();
                        }
                    }

                    pma.MembersPackUp = MemberPackUP;
                    pma.MembersUnPack = MemberUnPack;
                }
            }
        }

        #region MemoryCopy
        private static MethodInfo Method_UnsafeMemoryCopy => typeof(PMAE).GetMethod(nameof(PMAE.UnsageMemoryCopy), MethodUtil.BindingFind);
        private delegate void DMemoryCopy<TElement>(PackManagedAutomatic<TElement[]> pma);

        public static void MemoryCopy<TElement>(PackManagedAutomatic<TElement[]> pma)
        {
            Method_UnsafeMemoryCopy.MakeGenericDelegate<DMemoryCopy<TElement>>()(pma);
        }

        private static void MemoryCopyPackUp<TElement>(ref StackWriter writer, TElement[] source) where TElement : unmanaged
        {
            writer.Write(source);
        }


        private static void MemoryCopyUnPack<TElement>(ref StackReader reader, ref TElement[] destination) where TElement : unmanaged
        {
            destination = reader.Read<TElement>(destination.Length);
        }

        private static void UnsageMemoryCopy<TElement>(PackManagedAutomatic<TElement[]> pma) where TElement : unmanaged
        {
            pma.MembersPackUp = MemoryCopyPackUp;
            pma.MembersUnPack = MemoryCopyUnPack;
        }
        #endregion
        
    }
}