using System;
using System.Runtime.CompilerServices;

#if DEBUG
[assembly: InternalsVisibleTo("UnitTest")]
#endif
namespace SmartPackager.ByteStack
{

    /// <summary>
    /// Записывает данные в массив
    /// </summary>
    public struct StackWriter
    {
        // Tagged union: stores either an UnsafeArray (byte[] path) or UnsafeStream (Stream path).
        // Avoids boxing IUnsafeIO to an interface — zero allocations on the byte[] path.
        private UnsafeArray _array;
        private UnsafeStream _stream;
        private bool _isStream;
        private RefArray RefArray;
        private long Pos;

        internal StackWriter(UnsafeArray array)
        {
            _array = array;
            _stream = default;
            _isStream = false;
            RefArray = new RefArray();
            Pos = 0;
        }

        internal StackWriter(UnsafeStream stream)
        {
            _array = default;
            _stream = stream;
            _isStream = true;
            RefArray = new RefArray();
            Pos = 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private unsafe void IOSet<T>(long offset, T val) where T : unmanaged
        {
            if (_isStream) _stream.Set(offset, val);
            else _array.Set(offset, val);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private unsafe void IOSet<T>(long offset, T[] array) where T : unmanaged
        {
            if (_isStream) _stream.Set(offset, array);
            else _array.Set(offset, array);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private unsafe void IOWriteUnsafeArray(IntPtr* ptr, long offset, int length)
        {
            if (_isStream) _stream.WriteUnsafeArray(ptr, offset, length);
            else _array.WriteUnsafeArray(ptr, offset, length);
        }

        /// <summary>
        /// Записать неуправляймый указатель на массив
        /// </summary>
        /// <param name="point"></param>
        /// <param name="length"></param>
        public unsafe void Write(IntPtr* point, int length)
        {
            IOWriteUnsafeArray(point, Pos, length);
            Pos += length;
        }

        /// <summary>
        /// Записать значение
        /// </summary>
        /// <typeparam name="T">тип значения</typeparam>
        /// <param name="val">значение</param>
        public unsafe void Write<T>(T val) where T : unmanaged
        {
            IOSet(Pos, val);
            Pos += sizeof(T);
        }

        /// <summary>
        /// Записать неуправляймый массив
        /// </summary>
        /// <typeparam name="T">тип массива</typeparam>
        /// <param name="val">массив</param>
        public unsafe void Write<T>(T[] val) where T : unmanaged
        {
            IOSet(Pos, val);
            Pos += sizeof(T) * val.Length;
        }

        /// <summary>
        /// Записать длинну чего-либо(число)
        /// </summary>
        /// <param name="length">число</param>
        public unsafe void WriteLength(int length)
        {
            IOSet(Pos, length);
            Pos += sizeof(int);
        }

        /// <summary>
        /// Создаёт ссылку на объект
        /// </summary>
        /// <returns>вернёт true если данный объект упаковывается в первые и не null (иначе упаковывать не надо)</returns>
        public unsafe bool MakeReference(object val)
        {
            if (val == null)
            {
                IOSet(Pos, RefPoint.NULL);
                Pos += sizeof(long);
                return false;
            }
            else
            {
                if (RefArray.Exists(val, out var point))
                {
                    IOSet(Pos, point.Point);
                    Pos += sizeof(long);
                    return false;
                }
                else
                {
                    IOSet(Pos, RefPoint.DATA);
                    Pos += sizeof(long);
                    RefArray = RefArray.AddRef(RefArray, new RefPoint(Pos, val));
                    return true;
                }
            }
        }
    }
}