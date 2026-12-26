using System;
using System.Runtime.CompilerServices;

#if DEBUG
#endif
namespace SmartPackager.ByteStack
{
    /// <summary>
    /// Аналог UnsafeArray, но работает с потоком
    /// </summary>
    internal struct UnsafeStream : IUnsafeIO
    {
        private System.IO.Stream Buffer;
        private long BaseOffset;

        /// <inheritdoc/>
        public long TotalLength => Buffer.Length;
        
        public UnsafeStream(System.IO.Stream Stream, long offset)
        {
            Buffer = Stream;
            Buffer.Position = offset;
            BaseOffset = offset;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T Get<T>(long offset) where T : unmanaged
        {
            int size;
            unsafe
            {
                size = sizeof(T);
            }
            offset += BaseOffset;

            T data = new();
            byte[] buffer = new byte[size];
            Buffer.Position = offset;
            Buffer.ReadExactly(buffer, 0, size);
            unsafe
            {
                fixed (byte* ptr = buffer)
                {
                    data = *((T*)ptr);
                }
            }

            return data;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Set<T>(long offset, T val) where T : unmanaged
        {
            int size;
            unsafe
            {
                size = sizeof(T);
            }
            offset += BaseOffset;

            byte[] buffer = new byte[size];
            unsafe
            {
                fixed (byte* ptr = buffer)
                {
                    *((T*)ptr) = val;
                }
            }
            Buffer.Position = offset;
            Buffer.Write(buffer, 0, size);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Set<T>(long offset, T[] array) where T : unmanaged
        {
            int size;
            unsafe
            {
                size = sizeof(T);
            }
            offset += BaseOffset;
            int len = size * array.Length;

            byte[] buffer = new byte[len];

            unsafe
            {
                fixed (void* arr_ptr = array)
                {
                    fixed (byte* buffer_ptr = buffer)
                    {
                        System.Buffer.MemoryCopy(arr_ptr, buffer_ptr, len, len);
                    }
                }
            }
            Buffer.Position = offset;
            Buffer.Write(buffer, 0, len);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T[] Get<T>(long offset, int count) where T : unmanaged
        {
            int size;
            unsafe
            {
                size = sizeof(T);
            }
            if (count < 0)
                throw new ArgumentOutOfRangeException(nameof(count), "SmartPackager => negative element count");
            offset += BaseOffset;
            // long-арифметика против переполнения; проверяем, что запрошенные данные реально
            // помещаются в поток, прежде чем аллоцировать буфер под недоверенный count (защита от OOM).
            long len = (long)size * count;
            if (offset + len > Buffer.Length)
                throw new ArgumentOutOfRangeException(nameof(count), "SmartPackager => requested data exceeds stream length");

            T[] array = new T[count];
            byte[] buffer = new byte[len];

            Buffer.Position = offset;
            Buffer.ReadExactly(buffer, 0, (int)len);

            unsafe
            {
                fixed (void* arr_ptr = array)
                {
                    fixed (byte* buffer_ptr = buffer)
                    {
                        System.Buffer.MemoryCopy(buffer_ptr, arr_ptr, len, len);
                    }
                }
            }
            return array;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe void WriteUnsafeArray(IntPtr* ptr, long offset, int length)
        {
            offset += BaseOffset;

            byte[] buffer = new byte[length];
            fixed (void* buffer_ptr = buffer)
            {
                System.Buffer.MemoryCopy(ptr, buffer_ptr, length, length);
            }

            Buffer.Position = offset;
            Buffer.Write(buffer, 0, length);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe void ReadUnsafeArray(IntPtr* ptr, long offset, int length)
        {
            offset += BaseOffset;

            byte[] buffer = new byte[length];
            Buffer.Position = offset;
            Buffer.ReadExactly(buffer, 0, length);

            fixed (void* buffer_ptr = buffer)
            {
                System.Buffer.MemoryCopy(buffer_ptr, ptr, length, length);
            }
        }
    }
}