using System.Runtime.CompilerServices;

namespace SmartPackager.BasicPackMethods
{
    /// <summary>
    /// Хелпер безопасной распаковки коллекций из недоверенных данных.
    /// Счётчик элементов читается из буфера и не должен напрямую передаваться
    /// в конструктор коллекции: раздутое значение вызвало бы огромную предаллокацию
    /// (OOM / DoS) ещё до чтения реальных элементов. Коллекция всё равно дорастёт
    /// до фактического размера по мере чтения, а нехватка данных в буфере даст
    /// контролируемое исключение на первом же лишнем элементе.
    /// </summary>
    internal static class CollectionSafety
    {
        /// <summary>
        /// Максимальная предаллоцируемая ёмкость коллекции при распаковке.
        /// </summary>
        internal const int MaxPrealloc = 4096;

        /// <summary>
        /// Ограничивает начальную ёмкость: не доверяем count из недоверенного буфера.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static int SafeCapacity(int count)
            => count < MaxPrealloc ? count : MaxPrealloc;
    }
}
