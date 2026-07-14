using System;
using System.Threading.Tasks;

#if DEBUG
#endif
namespace SmartPackager.ByteStack
{
    internal unsafe interface IUnsafeIO
    {
        /// <summary>
        /// Полный размер доступного буфера/потока в байтах.
        /// Используется для валидации счётчиков элементов, прочитанных из недоверенных данных.
        /// </summary>
        public long TotalLength { get; }

        /// <summary>
        /// Извлекает неуправляймый тип из буфера
        /// </summary>
        /// <typeparam name="T">неуправляймый тип</typeparam>
        /// <param name="offset">смещение</param>
        /// <returns>значение</returns>
        /// <exception cref="ArgumentOutOfRangeException">возникнет если массив выйдет за границы буфера</exception>
        /// <exception cref="InvalidOperationException">функцию можно выполнять только из делегата при создании</exception>
        public T Get<T>(long offset) where T : unmanaged;

        /// <summary>
        /// Записывает неуправляймый тип в буфер
        /// </summary>
        /// <typeparam name="T">неуправляймый тип</typeparam>
        /// <param name="offset">смещение</param>
        /// <param name="val">значение для записи</param>
        /// <exception cref="ArgumentOutOfRangeException">возникнет если массив выйдет за границы буфера</exception>
        /// <exception cref="InvalidOperationException">функцию можно выполнять только из делегата при создании</exception>
        public void Set<T>(long offset, T val) where T : unmanaged;

        /// <summary>
        /// Записывает неуправляймый массив в буфер
        /// </summary>
        /// <typeparam name="T">тип массива </typeparam>
        /// <param name="offset">смещение</param>
        /// <param name="array">массив</param>
        /// <exception cref="ArgumentOutOfRangeException">возникнет если массив выйдет за границы буфера</exception>
        /// <exception cref="InvalidOperationException">функцию можно выполнять только из делегата при создании</exception>
        public void Set<T>(long offset, T[] array) where T : unmanaged;

        /// <summary>
        /// Извлекает неуправляймый массив из буфера
        /// </summary>
        /// <typeparam name="T">тип массива</typeparam>
        /// <param name="offset">смещение</param>
        /// <param name="size">размер массива</param>
        /// <returns>массив</returns>
        /// <exception cref="ArgumentOutOfRangeException">возникнет если массив выйдет за границы буфера</exception>
        /// <exception cref="InvalidOperationException">функцию можно выполнять только из делегата при создании</exception>
        public T[] Get<T>(long offset, int size) where T : unmanaged;
        /// <summary>
        /// Записывает неуправляймый массив в буфер по указателю
        /// </summary>
        /// <param name="ptr">указатель на записываемый массив</param>
        /// <param name="offset">смещение</param>
        /// <param name="length">размер массива</param>
        /// <exception cref="ArgumentOutOfRangeException">возникнет если массив выйдет за границы буфера</exception>
        /// <exception cref="InvalidOperationException">функцию можно выполнять только из делегата при создании</exception>
        public void WriteUnsafeArray(IntPtr* ptr, long offset, int length);

        /// <summary>
        /// Считывает неуправляймый массив из буфера в указанный указатель
        /// </summary>
        /// <param name="ptr">указатель на записываемый массив</param>
        /// <param name="offset">смещение</param>
        /// <param name="length">размер массива</param>
        /// <exception cref="ArgumentOutOfRangeException">возникнет если массив выйдет за границы буфера</exception>
        /// <exception cref="InvalidOperationException">функцию можно выполнять только из делегата при создании</exception>
        public void ReadUnsafeArray(IntPtr* ptr, long offset, int length);
    }
}