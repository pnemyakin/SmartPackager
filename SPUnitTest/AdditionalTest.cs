using SmartPackager;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

namespace SPUnitTest
{
    [TestClass]
    public sealed class AdditionalTest
    {

        [TestMethod]
        public void TestRegionStructBase()
        {
            var pack = Packager.Create<Region>();
            Region region = new Region();
            region.MeshData.Vertices = new Vector3[] { Vector3.zero, Vector3.right, Vector3.one };
            region.MeshData.UV = new Vector2[] { Vector2.zero, Vector2.right, Vector2.one };
            region.MeshData.Materials = new ushort[] { 0, 1, 2 };
            region.MeshData.Triangles = new int[][] { new int[] { 0, 1, 2 } };
            region.MeshData.Normals = new Vector3[] { Vector3.zero, Vector3.right, Vector3.one };
            region.Chunks = new Chunk[Region.Size, Region.Size, Region.Size];
            for (int x = 0; x < Region.Size; x++)
            {
                for (int y = 0; y < Region.Size; y++)
                {
                    for (int z = 0; z < Region.Size; z++)
                    {
                        region.Chunks[x, y, z] = new Chunk()
                        {
                            Voxels = new Voxel[Chunk.Size, Chunk.Size, Chunk.Size],
                            MeshData = new MeshData()
                            {
                                Vertices = new Vector3[] { Vector3.zero, Vector3.right, Vector3.one },
                                UV = new Vector2[] { Vector2.zero, Vector2.right, Vector2.one },
                                Materials = new ushort[] { 0, 1, 2 },
                                Triangles = new int[][] { new int[] { 0, 1, 2 } },
                                Normals = new Vector3[] { Vector3.zero, Vector3.right, Vector3.one }
                            }
                        };
                    }
                }
            }

            var bytes = pack.PackUP(region);
            pack.UnPack(bytes, 0, out Region region2);
        }

        [TestMethod]
        public void TestRegionClassBase()
        {
            System.Random Random = new();

            var pack = Packager.Create<RegionClass>();
            RegionClass region = new();
            region.MeshData = new()
            {
                Vertices = [Vector3.zero, Vector3.right, Vector3.one],
                UV = [Vector2.zero, Vector2.right, Vector2.one],
                Materials = [0, 1, 2],
                Triangles = [new int[] { 0, 1, 2 }],
                Normals = [Vector3.zero, Vector3.right, Vector3.one]
            };
            region.Chunks = new ChunkClass[RegionClass.Size, RegionClass.Size, RegionClass.Size];
            for (int x = 0; x < RegionClass.Size; x++)
            {
                for (int y = 0; y < RegionClass.Size; y++)
                {
                    for (int z = 0; z < RegionClass.Size; z++)
                    {
                        region.Chunks[x, y, z] = new ChunkClass()
                        {
                            Voxels = new VoxelClass[ChunkClass.Size, ChunkClass.Size, ChunkClass.Size],
                            MeshData = new MeshDataClass()
                            {
                                Vertices = [Vector3.zero, Vector3.right, Vector3.one],
                                UV = [Vector2.zero, Vector2.right, Vector2.one],
                                Materials = [0, 1, 2],
                                Triangles = [new int[] { 0, 1, 2 }],
                                Normals = [Vector3.zero, Vector3.right, Vector3.one]
                            }
                        };

                        for(int x1 = 0; x1 < ChunkClass.Size; x1++)
                        {
                            for(int y1 = 0; y1 < ChunkClass.Size; y1++)
                            {
                                for(int z1 = 0; z1 < ChunkClass.Size; z1++)
                                {
                                    region.Chunks[x, y, z].Voxels[x1, y1, z1] = new VoxelClass((ushort)Random.Next(0, 10000));
                                }
                            }
                        }
                    }
                }
            }

            var bytes = pack.PackUP(region);
            pack.UnPack(bytes, 0, out RegionClass region2);
        }

        #region Struct
        [StructLayout(LayoutKind.Sequential)]
        public struct Chunk
        {
            public const int Size = 17;

            private const int HSize = Size / 2;
            private static Vector3Int HSize3 = new Vector3Int(HSize, HSize, HSize);

            public Voxel[,,] Voxels;
            public MeshData MeshData;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct Region
        {
            public const int Size = 5;
            public Chunk[,,] Chunks;
            public MeshData MeshData;
            public ModelInfo[] modelInfos;
        }


        [StructLayout(LayoutKind.Sequential)]
        public struct Voxel
        {
            public static Voxel Air = new() { ID = 0 };

            public ushort ID;
            public ByteVector3 Angles;
            public bool IsDecimalAngle;

            public Voxel(ushort iD) : this()
            {
                ID = iD;
            }

            public Voxel(ushort iD, ByteVector3 angles) : this()
            {
                ID = iD;
                Angles = angles;
            }

            public Voxel(ushort iD, ByteVector3 angles, bool isDecimalAngle)
            {
                ID = iD;
                Angles = angles;
                IsDecimalAngle = isDecimalAngle;
            }
        }


        [StructLayout(LayoutKind.Sequential, Size = 3)]
        public struct ByteVector3
        {
            public ByteAxis X;
            public ByteAxis Y;
            public ByteAxis Z;

            public ByteVector3(ByteAxis x, ByteAxis y, ByteAxis z)
            {
                X = x;
                Y = y;
                Z = z;
            }

            public ByteAxis this[int index]
            {
                get
                {
                    switch (index)
                    {
                        case 0: return X;
                        case 1: return Y;
                        case 2: return Z;
                        default: throw new System.ArgumentOutOfRangeException();
                    }
                }
                set
                {
                    switch (index)
                    {
                        case 0:
                            X = value;
                            break;
                        case 1:
                            Y = value;
                            break;
                        case 2:
                            Z = value;
                            break;
                        default: throw new System.ArgumentOutOfRangeException();
                    }
                }
            }

            public Vector3 FixedAngle
            {
                readonly get => new(X.FixedAxis, Y.FixedAxis, Z.FixedAxis);
                set
                {
                    X.FixedAxis = value.x;
                    Y.FixedAxis = value.y;
                    Z.FixedAxis = value.z;
                }
            }

            public Vector3 DecimalAngle
            {
                readonly get => new(X.DecimalAxis, Y.DecimalAxis, Z.DecimalAxis);
                set
                {
                    X.DecimalAxis = value.x;
                    Y.DecimalAxis = value.y;
                    Z.DecimalAxis = value.z;
                }
            }

            public override bool Equals(object obj)
            {
                return obj is ByteVector3 vector &&
                       EqualityComparer<ByteAxis>.Default.Equals(X, vector.X) &&
                       EqualityComparer<ByteAxis>.Default.Equals(Y, vector.Y) &&
                       EqualityComparer<ByteAxis>.Default.Equals(Z, vector.Z);
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(X, Y, Z);
            }

            public override string ToString() => $"[{X}, {Y}, {Z}]";

            public static bool operator ==(ByteVector3 a, ByteVector3 b)
            {
                return (byte)a.X == (byte)b.X && (byte)a.Y == (byte)b.Y && (byte)a.Z == (byte)b.Z;
            }

            public static bool operator !=(ByteVector3 a, ByteVector3 b)
            {
                return (byte)a.X != (byte)b.X || (byte)a.Y != (byte)b.Y || (byte)a.Z != (byte)b.Z;
            }
        }

        [StructLayout(LayoutKind.Explicit, Size = 1)]
        public struct ByteAxis
        {
            [FieldOffset(0)]
            public byte Byte;
            [FieldOffset(0)]
            public sbyte SByte;

            /// <summary>
            /// Угол с шабом в 90 градусов (от -180 до 180)
            /// </summary>
            public float FixedAxis
            {
                readonly get => Mathf.Clamp(SByte * 90, -180, 180);
                set => SByte = (sbyte)Mathf.RoundToInt(Mathf.Clamp(value, -180, 180) / 90);
            }

            public const float DecimalAxisStep = 1.5f;
            public const float InvDecimalAxisStep = 1 / DecimalAxisStep;
            /// <summary>
            /// Угол от -180 до 180 с шагом 2
            /// </summary>
            public float DecimalAxis
            {
                readonly get => Mathf.Clamp(SByte * DecimalAxisStep, -180, 180);
                set => SByte = (sbyte)Mathf.RoundToInt(Mathf.Clamp(value, -180, 180) * InvDecimalAxisStep);
            }

            public static implicit operator byte(ByteAxis axis) => axis.Byte;
            public static implicit operator sbyte(ByteAxis axis) => axis.SByte;

            public static implicit operator ByteAxis(int axis) => new() { Byte = (byte)axis };
            public static implicit operator ByteAxis(byte axis) => new() { Byte = axis };
            public static implicit operator ByteAxis(sbyte axis) => new() { SByte = axis };
        }

        public struct MeshData
        {
            public Vector3[] Vertices;
            public Vector2[] UV;
            public ushort[] Materials;
            public Vector3[] Normals;
            public Vector4[] Tangets;
            public int[][] Triangles;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct ModelInfo
        {
            public ushort ID;
            public Vector3 Position;
            public Vector3 Scale;
            public Vector3 Rotation;
        }
        #endregion


        #region Class
        public class ChunkClass
        {
            public const int Size = 5;

            private const int HSize = Size / 2;
            private static Vector3Int HSize3 = new Vector3Int(HSize, HSize, HSize);

            public VoxelClass[,,] Voxels;
            public MeshDataClass MeshData;
        }

        public class RegionClass
        {
            public const int Size = 3;
            public ChunkClass[,,] Chunks;
            public MeshDataClass MeshData;
            public ModelInfoClass[] modelInfos;
        }


        public class VoxelClass
        {
            public static VoxelClass Air = new() { ID = 0 };

            public ushort ID;
            public ByteVector3 Angles;
            public bool IsDecimalAngle;

            public VoxelClass()
            {

            }

            public VoxelClass(ushort iD)
            {
                ID = iD;
            }

            public VoxelClass(ushort iD, ByteVector3 angles)
            {
                ID = iD;
                Angles = angles;
            }

            public VoxelClass(ushort iD, ByteVector3 angles, bool isDecimalAngle)
            {
                ID = iD;
                Angles = angles;
                IsDecimalAngle = isDecimalAngle;
            }
        }

        public class MeshDataClass
        {
            public Vector3[] Vertices;
            public Vector2[] UV;
            public ushort[] Materials;
            public Vector3[] Normals;
            public Vector4[] Tangets;
            public int[][] Triangles;
        }

        public class ModelInfoClass
        {
            public ushort ID;
            public Vector3 Position;
            public Vector3 Scale;
            public Vector3 Rotation;
        }
        #endregion
    }


}