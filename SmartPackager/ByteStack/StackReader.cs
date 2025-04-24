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

        private readonly IUnsafeIO UnsafeArray;
        private RefArray RefArray;
        /// <summary>
        /// Статус потока (ожидаймая следуйщая инструкция)
        /// </summary>
        public StreamState State { get; private set; }
        private long Pos;
        private RefPoint Point_;
        private object GetObject_;

        internal StackReader(IUnsafeIO unsafeArray) : this()
        {
            UnsafeArray = unsafeArray;
            Pos = 0;
        }


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void CheckState(StreamState state)
        {
            if (State != state)
                throw new Exception("Ожидалась другая инструкция!");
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
            UnsafeArray.ReadUnsafeArray(point, Pos, length);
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
            var data = UnsafeArray.Get<T>(Pos);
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
            var data = UnsafeArray.Get<T>(Pos, length);
            Pos += sizeof(T)*length;
            return data;
        }

        /// <summary>
        /// Считать длинну
        /// </summary>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ReadLength()
        {
            CheckState(StreamState.Default);
            var len = UnsafeArray.Get<int>(Pos);
            Pos += sizeof(int);
            return len;
        }

        /// <summary>
        /// Считывает ссылку
        /// </summary>
        /// <returns>если true то необходимо получить объект (GetReferenceObject) иначе создать ссылку и объект (AttachReference)</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ReadReference()
        {
            CheckState(StreamState.Default);
            long pos = UnsafeArray.Get<long>(Pos);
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