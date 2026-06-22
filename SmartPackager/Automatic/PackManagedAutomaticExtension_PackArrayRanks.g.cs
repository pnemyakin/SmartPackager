
#pragma warning disable CS8500

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using SmartPackager.ByteStack;

namespace SmartPackager.Automatic
{
    using PMAE = PackManagedAutomaticExtension_PackArray;

    internal static partial class PackManagedAutomaticExtension_PackArray
    {
        private static List<MethodInfo> PackArrayRanks = 
        [
            null,                                                                    //0
            null,                                                                    //1
            typeof(PMAE).GetMethod(nameof(PackArrayRanks2), MethodUtil.BindingFind), //2
            typeof(PMAE).GetMethod(nameof(PackArrayRanks3), MethodUtil.BindingFind), //3
            typeof(PMAE).GetMethod(nameof(PackArrayRanks4), MethodUtil.BindingFind), //4
            typeof(PMAE).GetMethod(nameof(PackArrayRanks5), MethodUtil.BindingFind), //5
            typeof(PMAE).GetMethod(nameof(PackArrayRanks6), MethodUtil.BindingFind), //6
            typeof(PMAE).GetMethod(nameof(PackArrayRanks7), MethodUtil.BindingFind), //7
            typeof(PMAE).GetMethod(nameof(PackArrayRanks8), MethodUtil.BindingFind), //8
            typeof(PMAE).GetMethod(nameof(PackArrayRanks9), MethodUtil.BindingFind), //9
            typeof(PMAE).GetMethod(nameof(PackArrayRanks10), MethodUtil.BindingFind), //10
        ];


        private unsafe static void PackArrayRanks2<TElement>(PackManagedAutomatic<TElement[,]> pma, IPackagerMethod<TElement> pack)
        {
            void MainPackUp(ref StackWriter writer, TElement[,] source, GenericPackUP<TElement[,]> packUP)
            {
                if (writer.MakeReference(source))
                {
                    writer.WriteLength(source.GetLength(0));
                    writer.WriteLength(source.GetLength(1));
                    packUP(ref writer, source);
                }
            }

            pma.MainPackUp = MainPackUp;

            void MainUnPack(ref StackReader reader, out TElement[,] destination, GenericUnPack<TElement[,]> unPack)
            {
                if (reader.ReadReference())
                {
                    destination = reader.GetReferenceObject<TElement[,]>();
                }
                else
                {
                    destination = null;
                    reader.AttachReference(destination);
                    destination = new TElement[
                        reader.ReadLength(),
                        reader.ReadLength()
					];
                    unPack(ref reader, ref destination);
                }
            }

            pma.MainUnPack = MainUnPack;

            void MainGetSize(ref StackMeter meter, TElement[,] source, GenericGetSize<TElement[,]> getSize)
            {
                if (meter.MakeReference(source))
                {
                    meter.AddLength();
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

                void GetSize(ref StackMeter meter, TElement[,] source)
                {
                    meter.AddFixedSize(oneSize * source.Length);
                }

                pma.MembersGetSize = GetSize;
            }
            else
            {
                void GetSize(ref StackMeter meter, TElement[,] source)
                {
                    fixed(TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.GetSize(ref meter, item[i]);
                    }
                }

                pma.MembersGetSize = GetSize;
            }

            if (typeof(TElement).IsUnManaged())
            {
                var meterLocal = new StackMeter();
                pack.GetSize(ref meterLocal, default);
                int oneSize = meterLocal.GetCalcLengthInt();

                void MemberPackUP(ref StackWriter writer, TElement[,] source)
                {
                    fixed (TElement* item = source)
                    {
                        writer.Write((IntPtr*)item, source.Length * oneSize);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        reader.Read((IntPtr*)item, destination.Length * oneSize);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
            else
            {
                
                void MemberPackUP(ref StackWriter writer, TElement[,] source)
                {
                    fixed (TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.PackUP(ref writer, item[i]);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        for (int i = 0; i < destination.Length; i++)
                            pack.UnPack(ref reader, out item[i]);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
        }

        private unsafe static void PackArrayRanks3<TElement>(PackManagedAutomatic<TElement[,,]> pma, IPackagerMethod<TElement> pack)
        {
            void MainPackUp(ref StackWriter writer, TElement[,,] source, GenericPackUP<TElement[,,]> packUP)
            {
                if (writer.MakeReference(source))
                {
                    writer.WriteLength(source.GetLength(0));
                    writer.WriteLength(source.GetLength(1));
                    writer.WriteLength(source.GetLength(2));
                    packUP(ref writer, source);
                }
            }

            pma.MainPackUp = MainPackUp;

            void MainUnPack(ref StackReader reader, out TElement[,,] destination, GenericUnPack<TElement[,,]> unPack)
            {
                if (reader.ReadReference())
                {
                    destination = reader.GetReferenceObject<TElement[,,]>();
                }
                else
                {
                    destination = null;
                    reader.AttachReference(destination);
                    destination = new TElement[
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength()
					];
                    unPack(ref reader, ref destination);
                }
            }

            pma.MainUnPack = MainUnPack;

            void MainGetSize(ref StackMeter meter, TElement[,,] source, GenericGetSize<TElement[,,]> getSize)
            {
                if (meter.MakeReference(source))
                {
                    meter.AddLength();
                    meter.AddLength();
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

                void GetSize(ref StackMeter meter, TElement[,,] source)
                {
                    meter.AddFixedSize(oneSize * source.Length);
                }

                pma.MembersGetSize = GetSize;
            }
            else
            {
                void GetSize(ref StackMeter meter, TElement[,,] source)
                {
                    fixed(TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.GetSize(ref meter, item[i]);
                    }
                }

                pma.MembersGetSize = GetSize;
            }

            if (typeof(TElement).IsUnManaged())
            {
                var meterLocal = new StackMeter();
                pack.GetSize(ref meterLocal, default);
                int oneSize = meterLocal.GetCalcLengthInt();

                void MemberPackUP(ref StackWriter writer, TElement[,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        writer.Write((IntPtr*)item, source.Length * oneSize);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        reader.Read((IntPtr*)item, destination.Length * oneSize);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
            else
            {
                
                void MemberPackUP(ref StackWriter writer, TElement[,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.PackUP(ref writer, item[i]);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        for (int i = 0; i < destination.Length; i++)
                            pack.UnPack(ref reader, out item[i]);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
        }

        private unsafe static void PackArrayRanks4<TElement>(PackManagedAutomatic<TElement[,,,]> pma, IPackagerMethod<TElement> pack)
        {
            void MainPackUp(ref StackWriter writer, TElement[,,,] source, GenericPackUP<TElement[,,,]> packUP)
            {
                if (writer.MakeReference(source))
                {
                    writer.WriteLength(source.GetLength(0));
                    writer.WriteLength(source.GetLength(1));
                    writer.WriteLength(source.GetLength(2));
                    writer.WriteLength(source.GetLength(3));
                    packUP(ref writer, source);
                }
            }

            pma.MainPackUp = MainPackUp;

            void MainUnPack(ref StackReader reader, out TElement[,,,] destination, GenericUnPack<TElement[,,,]> unPack)
            {
                if (reader.ReadReference())
                {
                    destination = reader.GetReferenceObject<TElement[,,,]>();
                }
                else
                {
                    destination = null;
                    reader.AttachReference(destination);
                    destination = new TElement[
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength()
					];
                    unPack(ref reader, ref destination);
                }
            }

            pma.MainUnPack = MainUnPack;

            void MainGetSize(ref StackMeter meter, TElement[,,,] source, GenericGetSize<TElement[,,,]> getSize)
            {
                if (meter.MakeReference(source))
                {
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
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

                void GetSize(ref StackMeter meter, TElement[,,,] source)
                {
                    meter.AddFixedSize(oneSize * source.Length);
                }

                pma.MembersGetSize = GetSize;
            }
            else
            {
                void GetSize(ref StackMeter meter, TElement[,,,] source)
                {
                    fixed(TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.GetSize(ref meter, item[i]);
                    }
                }

                pma.MembersGetSize = GetSize;
            }

            if (typeof(TElement).IsUnManaged())
            {
                var meterLocal = new StackMeter();
                pack.GetSize(ref meterLocal, default);
                int oneSize = meterLocal.GetCalcLengthInt();

                void MemberPackUP(ref StackWriter writer, TElement[,,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        writer.Write((IntPtr*)item, source.Length * oneSize);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        reader.Read((IntPtr*)item, destination.Length * oneSize);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
            else
            {
                
                void MemberPackUP(ref StackWriter writer, TElement[,,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.PackUP(ref writer, item[i]);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        for (int i = 0; i < destination.Length; i++)
                            pack.UnPack(ref reader, out item[i]);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
        }

        private unsafe static void PackArrayRanks5<TElement>(PackManagedAutomatic<TElement[,,,,]> pma, IPackagerMethod<TElement> pack)
        {
            void MainPackUp(ref StackWriter writer, TElement[,,,,] source, GenericPackUP<TElement[,,,,]> packUP)
            {
                if (writer.MakeReference(source))
                {
                    writer.WriteLength(source.GetLength(0));
                    writer.WriteLength(source.GetLength(1));
                    writer.WriteLength(source.GetLength(2));
                    writer.WriteLength(source.GetLength(3));
                    writer.WriteLength(source.GetLength(4));
                    packUP(ref writer, source);
                }
            }

            pma.MainPackUp = MainPackUp;

            void MainUnPack(ref StackReader reader, out TElement[,,,,] destination, GenericUnPack<TElement[,,,,]> unPack)
            {
                if (reader.ReadReference())
                {
                    destination = reader.GetReferenceObject<TElement[,,,,]>();
                }
                else
                {
                    destination = null;
                    reader.AttachReference(destination);
                    destination = new TElement[
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength()
					];
                    unPack(ref reader, ref destination);
                }
            }

            pma.MainUnPack = MainUnPack;

            void MainGetSize(ref StackMeter meter, TElement[,,,,] source, GenericGetSize<TElement[,,,,]> getSize)
            {
                if (meter.MakeReference(source))
                {
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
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

                void GetSize(ref StackMeter meter, TElement[,,,,] source)
                {
                    meter.AddFixedSize(oneSize * source.Length);
                }

                pma.MembersGetSize = GetSize;
            }
            else
            {
                void GetSize(ref StackMeter meter, TElement[,,,,] source)
                {
                    fixed(TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.GetSize(ref meter, item[i]);
                    }
                }

                pma.MembersGetSize = GetSize;
            }

            if (typeof(TElement).IsUnManaged())
            {
                var meterLocal = new StackMeter();
                pack.GetSize(ref meterLocal, default);
                int oneSize = meterLocal.GetCalcLengthInt();

                void MemberPackUP(ref StackWriter writer, TElement[,,,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        writer.Write((IntPtr*)item, source.Length * oneSize);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        reader.Read((IntPtr*)item, destination.Length * oneSize);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
            else
            {
                
                void MemberPackUP(ref StackWriter writer, TElement[,,,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.PackUP(ref writer, item[i]);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        for (int i = 0; i < destination.Length; i++)
                            pack.UnPack(ref reader, out item[i]);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
        }

        private unsafe static void PackArrayRanks6<TElement>(PackManagedAutomatic<TElement[,,,,,]> pma, IPackagerMethod<TElement> pack)
        {
            void MainPackUp(ref StackWriter writer, TElement[,,,,,] source, GenericPackUP<TElement[,,,,,]> packUP)
            {
                if (writer.MakeReference(source))
                {
                    writer.WriteLength(source.GetLength(0));
                    writer.WriteLength(source.GetLength(1));
                    writer.WriteLength(source.GetLength(2));
                    writer.WriteLength(source.GetLength(3));
                    writer.WriteLength(source.GetLength(4));
                    writer.WriteLength(source.GetLength(5));
                    packUP(ref writer, source);
                }
            }

            pma.MainPackUp = MainPackUp;

            void MainUnPack(ref StackReader reader, out TElement[,,,,,] destination, GenericUnPack<TElement[,,,,,]> unPack)
            {
                if (reader.ReadReference())
                {
                    destination = reader.GetReferenceObject<TElement[,,,,,]>();
                }
                else
                {
                    destination = null;
                    reader.AttachReference(destination);
                    destination = new TElement[
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength()
					];
                    unPack(ref reader, ref destination);
                }
            }

            pma.MainUnPack = MainUnPack;

            void MainGetSize(ref StackMeter meter, TElement[,,,,,] source, GenericGetSize<TElement[,,,,,]> getSize)
            {
                if (meter.MakeReference(source))
                {
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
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

                void GetSize(ref StackMeter meter, TElement[,,,,,] source)
                {
                    meter.AddFixedSize(oneSize * source.Length);
                }

                pma.MembersGetSize = GetSize;
            }
            else
            {
                void GetSize(ref StackMeter meter, TElement[,,,,,] source)
                {
                    fixed(TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.GetSize(ref meter, item[i]);
                    }
                }

                pma.MembersGetSize = GetSize;
            }

            if (typeof(TElement).IsUnManaged())
            {
                var meterLocal = new StackMeter();
                pack.GetSize(ref meterLocal, default);
                int oneSize = meterLocal.GetCalcLengthInt();

                void MemberPackUP(ref StackWriter writer, TElement[,,,,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        writer.Write((IntPtr*)item, source.Length * oneSize);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,,,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        reader.Read((IntPtr*)item, destination.Length * oneSize);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
            else
            {
                
                void MemberPackUP(ref StackWriter writer, TElement[,,,,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.PackUP(ref writer, item[i]);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,,,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        for (int i = 0; i < destination.Length; i++)
                            pack.UnPack(ref reader, out item[i]);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
        }

        private unsafe static void PackArrayRanks7<TElement>(PackManagedAutomatic<TElement[,,,,,,]> pma, IPackagerMethod<TElement> pack)
        {
            void MainPackUp(ref StackWriter writer, TElement[,,,,,,] source, GenericPackUP<TElement[,,,,,,]> packUP)
            {
                if (writer.MakeReference(source))
                {
                    writer.WriteLength(source.GetLength(0));
                    writer.WriteLength(source.GetLength(1));
                    writer.WriteLength(source.GetLength(2));
                    writer.WriteLength(source.GetLength(3));
                    writer.WriteLength(source.GetLength(4));
                    writer.WriteLength(source.GetLength(5));
                    writer.WriteLength(source.GetLength(6));
                    packUP(ref writer, source);
                }
            }

            pma.MainPackUp = MainPackUp;

            void MainUnPack(ref StackReader reader, out TElement[,,,,,,] destination, GenericUnPack<TElement[,,,,,,]> unPack)
            {
                if (reader.ReadReference())
                {
                    destination = reader.GetReferenceObject<TElement[,,,,,,]>();
                }
                else
                {
                    destination = null;
                    reader.AttachReference(destination);
                    destination = new TElement[
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength()
					];
                    unPack(ref reader, ref destination);
                }
            }

            pma.MainUnPack = MainUnPack;

            void MainGetSize(ref StackMeter meter, TElement[,,,,,,] source, GenericGetSize<TElement[,,,,,,]> getSize)
            {
                if (meter.MakeReference(source))
                {
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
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

                void GetSize(ref StackMeter meter, TElement[,,,,,,] source)
                {
                    meter.AddFixedSize(oneSize * source.Length);
                }

                pma.MembersGetSize = GetSize;
            }
            else
            {
                void GetSize(ref StackMeter meter, TElement[,,,,,,] source)
                {
                    fixed(TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.GetSize(ref meter, item[i]);
                    }
                }

                pma.MembersGetSize = GetSize;
            }

            if (typeof(TElement).IsUnManaged())
            {
                var meterLocal = new StackMeter();
                pack.GetSize(ref meterLocal, default);
                int oneSize = meterLocal.GetCalcLengthInt();

                void MemberPackUP(ref StackWriter writer, TElement[,,,,,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        writer.Write((IntPtr*)item, source.Length * oneSize);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,,,,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        reader.Read((IntPtr*)item, destination.Length * oneSize);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
            else
            {
                
                void MemberPackUP(ref StackWriter writer, TElement[,,,,,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.PackUP(ref writer, item[i]);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,,,,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        for (int i = 0; i < destination.Length; i++)
                            pack.UnPack(ref reader, out item[i]);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
        }

        private unsafe static void PackArrayRanks8<TElement>(PackManagedAutomatic<TElement[,,,,,,,]> pma, IPackagerMethod<TElement> pack)
        {
            void MainPackUp(ref StackWriter writer, TElement[,,,,,,,] source, GenericPackUP<TElement[,,,,,,,]> packUP)
            {
                if (writer.MakeReference(source))
                {
                    writer.WriteLength(source.GetLength(0));
                    writer.WriteLength(source.GetLength(1));
                    writer.WriteLength(source.GetLength(2));
                    writer.WriteLength(source.GetLength(3));
                    writer.WriteLength(source.GetLength(4));
                    writer.WriteLength(source.GetLength(5));
                    writer.WriteLength(source.GetLength(6));
                    writer.WriteLength(source.GetLength(7));
                    packUP(ref writer, source);
                }
            }

            pma.MainPackUp = MainPackUp;

            void MainUnPack(ref StackReader reader, out TElement[,,,,,,,] destination, GenericUnPack<TElement[,,,,,,,]> unPack)
            {
                if (reader.ReadReference())
                {
                    destination = reader.GetReferenceObject<TElement[,,,,,,,]>();
                }
                else
                {
                    destination = null;
                    reader.AttachReference(destination);
                    destination = new TElement[
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength()
					];
                    unPack(ref reader, ref destination);
                }
            }

            pma.MainUnPack = MainUnPack;

            void MainGetSize(ref StackMeter meter, TElement[,,,,,,,] source, GenericGetSize<TElement[,,,,,,,]> getSize)
            {
                if (meter.MakeReference(source))
                {
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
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

                void GetSize(ref StackMeter meter, TElement[,,,,,,,] source)
                {
                    meter.AddFixedSize(oneSize * source.Length);
                }

                pma.MembersGetSize = GetSize;
            }
            else
            {
                void GetSize(ref StackMeter meter, TElement[,,,,,,,] source)
                {
                    fixed(TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.GetSize(ref meter, item[i]);
                    }
                }

                pma.MembersGetSize = GetSize;
            }

            if (typeof(TElement).IsUnManaged())
            {
                var meterLocal = new StackMeter();
                pack.GetSize(ref meterLocal, default);
                int oneSize = meterLocal.GetCalcLengthInt();

                void MemberPackUP(ref StackWriter writer, TElement[,,,,,,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        writer.Write((IntPtr*)item, source.Length * oneSize);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,,,,,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        reader.Read((IntPtr*)item, destination.Length * oneSize);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
            else
            {
                
                void MemberPackUP(ref StackWriter writer, TElement[,,,,,,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.PackUP(ref writer, item[i]);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,,,,,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        for (int i = 0; i < destination.Length; i++)
                            pack.UnPack(ref reader, out item[i]);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
        }

        private unsafe static void PackArrayRanks9<TElement>(PackManagedAutomatic<TElement[,,,,,,,,]> pma, IPackagerMethod<TElement> pack)
        {
            void MainPackUp(ref StackWriter writer, TElement[,,,,,,,,] source, GenericPackUP<TElement[,,,,,,,,]> packUP)
            {
                if (writer.MakeReference(source))
                {
                    writer.WriteLength(source.GetLength(0));
                    writer.WriteLength(source.GetLength(1));
                    writer.WriteLength(source.GetLength(2));
                    writer.WriteLength(source.GetLength(3));
                    writer.WriteLength(source.GetLength(4));
                    writer.WriteLength(source.GetLength(5));
                    writer.WriteLength(source.GetLength(6));
                    writer.WriteLength(source.GetLength(7));
                    writer.WriteLength(source.GetLength(8));
                    packUP(ref writer, source);
                }
            }

            pma.MainPackUp = MainPackUp;

            void MainUnPack(ref StackReader reader, out TElement[,,,,,,,,] destination, GenericUnPack<TElement[,,,,,,,,]> unPack)
            {
                if (reader.ReadReference())
                {
                    destination = reader.GetReferenceObject<TElement[,,,,,,,,]>();
                }
                else
                {
                    destination = null;
                    reader.AttachReference(destination);
                    destination = new TElement[
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength()
					];
                    unPack(ref reader, ref destination);
                }
            }

            pma.MainUnPack = MainUnPack;

            void MainGetSize(ref StackMeter meter, TElement[,,,,,,,,] source, GenericGetSize<TElement[,,,,,,,,]> getSize)
            {
                if (meter.MakeReference(source))
                {
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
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

                void GetSize(ref StackMeter meter, TElement[,,,,,,,,] source)
                {
                    meter.AddFixedSize(oneSize * source.Length);
                }

                pma.MembersGetSize = GetSize;
            }
            else
            {
                void GetSize(ref StackMeter meter, TElement[,,,,,,,,] source)
                {
                    fixed(TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.GetSize(ref meter, item[i]);
                    }
                }

                pma.MembersGetSize = GetSize;
            }

            if (typeof(TElement).IsUnManaged())
            {
                var meterLocal = new StackMeter();
                pack.GetSize(ref meterLocal, default);
                int oneSize = meterLocal.GetCalcLengthInt();

                void MemberPackUP(ref StackWriter writer, TElement[,,,,,,,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        writer.Write((IntPtr*)item, source.Length * oneSize);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,,,,,,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        reader.Read((IntPtr*)item, destination.Length * oneSize);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
            else
            {
                
                void MemberPackUP(ref StackWriter writer, TElement[,,,,,,,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.PackUP(ref writer, item[i]);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,,,,,,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        for (int i = 0; i < destination.Length; i++)
                            pack.UnPack(ref reader, out item[i]);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
        }

        private unsafe static void PackArrayRanks10<TElement>(PackManagedAutomatic<TElement[,,,,,,,,,]> pma, IPackagerMethod<TElement> pack)
        {
            void MainPackUp(ref StackWriter writer, TElement[,,,,,,,,,] source, GenericPackUP<TElement[,,,,,,,,,]> packUP)
            {
                if (writer.MakeReference(source))
                {
                    writer.WriteLength(source.GetLength(0));
                    writer.WriteLength(source.GetLength(1));
                    writer.WriteLength(source.GetLength(2));
                    writer.WriteLength(source.GetLength(3));
                    writer.WriteLength(source.GetLength(4));
                    writer.WriteLength(source.GetLength(5));
                    writer.WriteLength(source.GetLength(6));
                    writer.WriteLength(source.GetLength(7));
                    writer.WriteLength(source.GetLength(8));
                    writer.WriteLength(source.GetLength(9));
                    packUP(ref writer, source);
                }
            }

            pma.MainPackUp = MainPackUp;

            void MainUnPack(ref StackReader reader, out TElement[,,,,,,,,,] destination, GenericUnPack<TElement[,,,,,,,,,]> unPack)
            {
                if (reader.ReadReference())
                {
                    destination = reader.GetReferenceObject<TElement[,,,,,,,,,]>();
                }
                else
                {
                    destination = null;
                    reader.AttachReference(destination);
                    destination = new TElement[
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength(),
                        reader.ReadLength()
					];
                    unPack(ref reader, ref destination);
                }
            }

            pma.MainUnPack = MainUnPack;

            void MainGetSize(ref StackMeter meter, TElement[,,,,,,,,,] source, GenericGetSize<TElement[,,,,,,,,,]> getSize)
            {
                if (meter.MakeReference(source))
                {
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
                    meter.AddLength();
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

                void GetSize(ref StackMeter meter, TElement[,,,,,,,,,] source)
                {
                    meter.AddFixedSize(oneSize * source.Length);
                }

                pma.MembersGetSize = GetSize;
            }
            else
            {
                void GetSize(ref StackMeter meter, TElement[,,,,,,,,,] source)
                {
                    fixed(TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.GetSize(ref meter, item[i]);
                    }
                }

                pma.MembersGetSize = GetSize;
            }

            if (typeof(TElement).IsUnManaged())
            {
                var meterLocal = new StackMeter();
                pack.GetSize(ref meterLocal, default);
                int oneSize = meterLocal.GetCalcLengthInt();

                void MemberPackUP(ref StackWriter writer, TElement[,,,,,,,,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        writer.Write((IntPtr*)item, source.Length * oneSize);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,,,,,,,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        reader.Read((IntPtr*)item, destination.Length * oneSize);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
            else
            {
                
                void MemberPackUP(ref StackWriter writer, TElement[,,,,,,,,,] source)
                {
                    fixed (TElement* item = source)
                    {
                        for (int i = 0; i < source.Length; i++)
                            pack.PackUP(ref writer, item[i]);
                    }
                }

                void MemberUnPack(ref StackReader reader, ref TElement[,,,,,,,,,] destination)
                {
                    fixed (TElement* item = destination)
                    {
                        for (int i = 0; i < destination.Length; i++)
                            pack.UnPack(ref reader, out item[i]);
                    }
                }

                pma.MembersPackUp = MemberPackUP;
                pma.MembersUnPack = MemberUnPack;
            }
        }
    }
}
