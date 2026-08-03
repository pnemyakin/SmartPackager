using System;

namespace SmartPackager.Compatible
{
    /// <summary>
    /// Указывает, что поле/свойство было переименовано.
    /// При десериализации старых данных система будет искать поле по старому имени.
    /// AllowMultiple — можно указать цепочку переименований.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true)]
    public class FormerlyNamedAttribute : Attribute
    {
        /// <summary>Старое имя поля/свойства.</summary>
        public string OldName { get; }
        /// <summary>Указывает старое имя поля/свойства для обратной совместимости.</summary>
        public FormerlyNamedAttribute(string oldName) => OldName = oldName;
    }

    /// <summary>
    /// Указывает старое полное имя типа (namespace + name) для поиска при миграции.
    /// Используется когда класс/структура были переименованы или перемещены в другой namespace.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
    public class TypeAliasAttribute : Attribute
    {
        /// <summary>Старое полное имя типа (namespace + name).</summary>
        public string OldFullName { get; }
        /// <summary>Указывает старое полное имя типа для миграции.</summary>
        public TypeAliasAttribute(string oldFullName) => OldFullName = oldFullName;
    }

    /// <summary>
    /// Значение по умолчанию для нового поля при чтении старых данных
    /// (когда поле отсутствует в метаданных старой версии).
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false)]
    public class DefaultWhenMissingAttribute : Attribute
    {
        /// <summary>Значение по умолчанию при отсутствии поля в старых данных.</summary>
        public object? Value { get; }
        /// <summary>Задаёт значение по умолчанию для нового поля при чтении старых данных.</summary>
        public DefaultWhenMissingAttribute(object? value) => Value = value;
    }

    /// <summary>
    /// Если поле/свойство/тип не может быть десериализовано —
    /// ВЕСЬ пакет считается несовместимым (Incompatible).
    /// Без этого атрибута нечитаемое поле пропускается/получает default.
    /// </summary>
    [AttributeUsage(
        AttributeTargets.Field |
        AttributeTargets.Property |
        AttributeTargets.Class |
        AttributeTargets.Struct,
        AllowMultiple = false)]
    public class CriticalForCompatibilityAttribute : Attribute
    {
        /// <summary>Сообщение, объясняющее причину критичности.</summary>
        public string? Message { get; set; }
    }

    /// <summary>
    /// Указывает пользовательский конвертер типа для поля
    /// при изменении типа между версиями.
    /// Конвертер должен реализовывать ITypeConverter.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true)]
    public class TypeConverterAttribute : Attribute
    {
        /// <summary>Тип конвертера (должен реализовывать ITypeConverter).</summary>
        public Type ConverterType { get; }

        /// <summary>Если указан — конвертер применяется только когда старый тип равен fromType.</summary>
        public Type? FromType { get; set; }

        /// <summary>Указывает пользовательский конвертер для изменения типа поля между версиями.</summary>
        public TypeConverterAttribute(Type converterType)
        {
            if (!typeof(ITypeConverter).IsAssignableFrom(converterType))
                throw new ArgumentException($"Converter type must implement {nameof(ITypeConverter)}", nameof(converterType));
            ConverterType = converterType;
        }
    }
}
