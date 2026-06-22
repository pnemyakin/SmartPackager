using System;

namespace SmartPackager
{
    /// <summary>
    /// Вспомогательный тип оболочки для "IPackagerMethod"
    /// </summary>
    public interface IPackagerMethodGeneric
    {
        /// <summary>
        /// Целевой тип
        /// </summary>
        Type TargetType { get; }

        /// <summary>
        /// Имеет ли тип фиксированный размер
        /// </summary>
        bool IsFixedSize { get; }

        /// <summary>
        /// Версия формата упаковщика.
        /// 0 = версия не указана (по умолчанию).
        /// При изменении внутреннего бинарного формата упаковщика — увеличить.
        /// Используется для проверки совместимости при чтении долгоживущих данных.
        /// </summary>
        int FormatVersion => 0;
    }
}