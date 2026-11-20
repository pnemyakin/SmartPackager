using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

#if DEBUG
[assembly: InternalsVisibleTo("UnitTest")]
#endif
namespace SmartPackager.ByteStack
{

    /// <see cref="UnsafeArray"/>
    internal delegate void UnsafeArrayAction(ref UnsafeArray array);

    /// <summary>
    /// Позволяет относительно безопасно работать с регмоном памяти (запись / чтение неуправляймых типов)
    /// </summary>
    internal unsafe struct UnsafeArray : IUnsafeIO
    {
        private byte* Buffer;
        private int Length;
        private bool CanUse;

        /// <inheritdoc/>
        public long TotalLength => Length;

        /// <summary>
        /// Запускает делегат и передаёт туда UnsafeArray (его можно использовать только до окончания работы данного делегата)
        /// </summary>
        /// <param name="array">массив который будет использоваться</param>
        /// <param name="offset">смещение отностительно массива</param>
        /// <param name="action">делегат в котором будет доступен данный массив для использования (будет вызван сразу)</param>
        /// <exception cref="ArgumentOutOfRangeException">возникнет при выходи смещения и указанной длинны за границы массива </exception>
        public static void UseArray(byte[] array, int offset, UnsafeArrayAction action)
        {
            int length = array.Length - offset;
            if ((uint)offset >= (uint)array.Length)
                throw new ArgumentOutOfRangeException("SmartPackager => incorrect data");
            fixed (byte* p = array)
            {
                var uArray = new UnsafeArray
                {
                    Buffer = p + offset,
                    Length = length,
                    CanUse = true
                };
                action(ref uArray);
                uArray.CanUse = false;
            }
        }

        /// <summary>
        /// Создаёт UnsafeArray из уже закреплённого указателя (для использования внутри fixed-блока).
        /// CanUse = true; вызывающий код отвечает за то, чтобы не использовать структуру вне fixed-блока.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static UnsafeArray Create(byte* buffer, int length)
        {
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));
            return new UnsafeArray { Buffer = buffer, Length = length, CanUse = true };
        }

        /// <summary>
        /// Генерирует ошибку если функция была вызвана за пределами делегата вызова
        /// </summary>
        /// <see cref="UseArray(byte[], int, UnsafeArrayAction)"/>
        /// <exception cref="InvalidOperationException">массив может использоваться только в функции делегата</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ThrowUse()
        {
            if (!CanUse)
                throw new InvalidOperationException("SmartPackager => an array can only be used in a delegate function!");
        }

        /// <summary>
        /// Генерирует ошибку если индекс вышел за диапазон массива
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">возникнет если массив выйдет за границы буфера</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ThrowLength(long offset, long size)
        {
            if ((ulong)offset > (ulong)Length || (ulong)size > (ulong)(Length - offset))
                throw new ArgumentOutOfRangeException("index");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T Get<T>(long offset) where T : unmanaged
        {
            ThrowUse();
            ThrowLength(offset, sizeof(T));

            return *((T*)(Buffer + offset));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Set<T>(long offset, T val) where T : unmanaged
        {
            ThrowUse();
            ThrowLength(offset, sizeof(T));

            var ptr = Buffer + offset;

            *((T*)(Buffer + offset)) = val;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Set<T>(long offset, T[] array) where T : unmanaged
        {
            ThrowUse();
            long len = (long)sizeof(T) * array.Length;
            ThrowLength(offset, len);

            fixed (void* arr_ptr = array)
            {
                System.Buffer.MemoryCopy(arr_ptr, Buffer + offset, len, len);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T[] Get<T>(long offset, int size) where T : unmanaged
        {
            ThrowUse();
            if (size < 0)
                throw new ArgumentOutOfRangeException(nameof(size), "SmartPackager => negative element count");
            // long-арифметика: sizeof(T)*size не переполняется, поэтому проверка границ ниже
            // корректно отсекает раздутый счётчик из недоверенного буфера (иначе — OOB чтение).
            long len = (long)sizeof(T) * size;
            ThrowLength(offset, len);

            T[] array = new T[size];
            fixed (void* arr_ptr = array)
            {
                System.Buffer.MemoryCopy(Buffer + offset, arr_ptr, len, len);
            }
            return array;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteUnsafeArray(IntPtr* ptr, long offset, int length)
        {
            ThrowUse();
            ThrowLength(offset, length);
            System.Buffer.MemoryCopy(ptr, Buffer + offset, length, length);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReadUnsafeArray(IntPtr* ptr, long offset, int length)
        {
            ThrowUse();
            ThrowLength(offset, length);
            System.Buffer.MemoryCopy(Buffer + offset, ptr, length, length);
        }
    }
}