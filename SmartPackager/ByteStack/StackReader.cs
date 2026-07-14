using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace SmartPackager.ByteStack
{
    /// <summary>
    /// Считывает данные из буфера
    /// </summary>
    public struct StackReader
    {
        /// <summary>
        /// Статус потока
        /// </summary>
        public enum StreamState
        {
            /// <summary>
            ///
            /// </summary>
            Default,
            /// <summary>
            /// Ожидается вызов функции AttachReference
            /// </summary>
            WaitAttach,
            /// <summary>
            /// Ожидается вызов 
            /// </summary>
            WaitGetObject
        }

        // Tagged union — see StackWriter for explanation.
        private UnsafeArray _array;
        private UnsafeStream _stream;
        private bool _isStream;
        private RefArray RefArray;
        /// <summary>
        /// Статус потока (ожидаймая следуйщая инструкция)
        /// </summary>
        public StreamState State { get; private set; }
        private long Pos;
        private RefPoint Point_;
        private object GetObject_;

        internal StackReader(UnsafeArray array) : this()
        {
            _array = array;
            _stream = default;
            _isStream = false;
            Pos = 0;
        }

        internal StackReader(UnsafeStream stream) : this()
        {
            _array = default;
            _stream = stream;
            _isStream = true;
            Pos = 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private T IOGet<T>(long offset) where T : unmanaged
        {
            if (_isStream) return _stream.Get<T>(offset);
            else return _array.Get<T>(offset);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private T[] IOGet<T>(long offset, int size) where T : unmanaged
        {
            if (_isStream) return _stream.Get<T>(offset, size);
            else return _array.Get<T>(offset, size);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private unsafe void IOReadUnsafeArray(IntPtr* ptr, long offset, int length)
        {
            if (_isStream) _stream.ReadUnsafeArray(ptr, offset, length);
            else _array.ReadUnsafeArray(ptr, offset, length);
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void CheckState(StreamState state)
        {
            if (State != state)
                throw new Exception("Ожидалась другая инструкция!");
        }

        /// <summary>
        /// Количество непрочитанных байт в буфере (для валидации счётчиков из недоверенных данных).
        /// </summary>
        private long Remaining => (_isStream ? _stream.TotalLength : _array.TotalLength) - Pos;

        /// <summary>
        /// Проверяет, что счётчик элементов, прочитанный из недоверенного буфера,
        /// физически может уместиться в оставшихся данных. Каждый элемент занимает
        /// минимум 1 байт, поэтому счётчик не может превышать число оставшихся байт.
        /// Отсекает раздутые длины (защита от OOM/DoS) без ложных срабатываний на валидных данных.
        /// </summary>
        /// <param name="count">заявленное число элементов</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ValidateCount(int count)
        {
            if (count < 0 || count > Remaining)
                throw new ArgumentOutOfRangeException(nameof(count),
                    $"SmartPackager => declared element count ({count}) exceeds remaining buffer ({Remaining} bytes)");
        }

        /// <summary>
        /// Перемещает позицию чтения на указанное смещение (для режима совместимости).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Seek(long position)
        {
            CheckState(StreamState.Default);
            Pos = position;
        }

        /// <summary>
        /// Считать неуправляймый указатель на массив
        /// </summary>
        /// <param name="point"></param>
        /// <param name="length"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe void Read(IntPtr* point, int length)
        {
            CheckState(StreamState.Default);
            IOReadUnsafeArray(point, Pos, length);
            Pos += length;
        }

        /// <summary>
        /// Считать значение из буфера
        /// </summary>
        /// <typeparam name="T">тип значения</typeparam>
        /// <returns>значение</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe T Read<T>() where T : unmanaged
        {
            CheckState(StreamState.Default);
            var data = IOGet<T>(Pos);
            Pos += sizeof(T);
            return data;
        }

        /// <summary>
        /// Считать неуправляймый массив
        /// </summary>
        /// <typeparam name="T">тип массива</typeparam>
        /// <param name="length">длинна массива</param>
        /// <returns>массив</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe T[] Read<T>(int length) where T : unmanaged
        {
            CheckState(StreamState.Default);
            var data = IOGet<T>(Pos, length);
            Pos += sizeof(T)*length;
            return data;
        }

        /// <summary>
        /// Считать длинну
        /// </summary>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe int ReadLength()
        {
            CheckState(StreamState.Default);
            var len = IOGet<int>(Pos);
            Pos += sizeof(int);
            return len;
        }

        /// <summary>
        /// Считывает ссылку
        /// </summary>
        /// <returns>если true то необходимо получить объект (GetReferenceObject) иначе создать ссылку и объект (AttachReference)</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe bool ReadReference()
        {
            CheckState(StreamState.Default);
            long pos = IOGet<long>(Pos);
            Pos += sizeof(long);
            if (pos == RefPoint.NULL)
            {
                State = StreamState.WaitGetObject;
                GetObject_ = null;
                return true;
            }
            else if(pos == RefPoint.DATA)
            {
                State = StreamState.WaitAttach;
                Point_ = new RefPoint(Pos, null);
                return false;
            }
            else
            {
                State = StreamState.WaitGetObject;
                GetObject_ = RefArray.GetObject(pos);
                return true;
            }
        }

        /// <summary>
        /// Указать объект для ссылки
        /// </summary>
        /// <param name="val"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void AttachReference(object val)
        {
            CheckState(StreamState.WaitAttach);
            State = StreamState.Default;
            Point_.Data = val;
            RefArray = RefArray.AddRef(RefArray, Point_);
        }

        /// <summary>
        /// Получить объект указанный по ссылке
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T GetReferenceObject<T>()
        {
            CheckState(StreamState.WaitGetObject);
            State = StreamState.Default;
            return (T)GetObject_;
        }
    }
}