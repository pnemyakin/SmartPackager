using System;

namespace SmartPackager.Compatible
{
    /// <summary>
    /// Описание одного поля в метаданных пакета.
    /// </summary>
    public sealed class FieldDefinition
    {
        /// <summary>Имя поля (оригинальная строка).</summary>
        public string Name { get; }

        /// <summary>Полное имя типа поля (namespace:name).</summary>
        public string TypeName { get; }

        /// <summary>Полное имя класса упаковщика (null или "" для стандартного).</summary>
        public string? PackerClassName { get; }

        /// <summary>Версия формата упаковщика (0 = неизвестно/по умолчанию).</summary>
        public int PackerFormatVersion { get; }

        /// <summary>Смещение в байтах от начала данных ЭТОГО типа.</summary>
        public int ByteOffset { get; }

        /// <summary>Фактический размер данных поля в байтах (вычислен через GetSize).</summary>
        public int ByteSize { get; }

        /// <summary>Фиксированный ли размер у поля.</summary>
        public bool IsFixedSize { get; }

        /// <summary>Является ли поле типом-значением (struct) или ссылочным (class).</summary>
        public bool IsValueType { get; }

        /// <summary>Может ли поле быть null (Nullable{T} или reference type).</summary>
        public bool IsNullable { get; }

        /// <summary>Поле помечено как критическое для совместимости.</summary>
        public bool IsCritical { get; }

        /// <summary>Создаёт описание поля в метаданных пакета.</summary>
        public FieldDefinition(
            string name,
            string typeName,
            string? packerClassName,
            int packerFormatVersion,
            int byteOffset,
            int byteSize,
            bool isFixedSize,
            bool isValueType,
            bool isNullable,
            bool isCritical)
        {
            Name = name;
            TypeName = typeName;
            PackerClassName = packerClassName;
            PackerFormatVersion = packerFormatVersion;
            ByteOffset = byteOffset;
            ByteSize = byteSize;
            IsFixedSize = isFixedSize;
            IsValueType = isValueType;
            IsNullable = isNullable;
            IsCritical = isCritical;
        }
    }

    /// <summary>
    /// Описание одного типа в метаданных пакета.
    /// </summary>
    public sealed class TypeDefinition
    {
        /// <summary>Полное имя типа (namespace:name).</summary>
        public string TypeName { get; }

        /// <summary>Структурная версия типа (xxHash32 от списка полей).</summary>
        public int StructureVersion { get; }

        /// <summary>Поля типа в порядке их записи в бинарном потоке.</summary>
        public FieldDefinition[] Fields { get; }

        /// <summary>Смещение данных этого типа от начала Payload.</summary>
        public int PayloadOffset { get; }

        /// <summary>Общий размер данных этого типа в байтах.</summary>
        public int TotalSize { get; }

        /// <summary>Тип является ссылочным (class) или значимым (struct).</summary>
        public bool IsReferenceType { get; }

        /// <summary>Создаёт описание типа в метаданных пакета.</summary>
        public TypeDefinition(
            string typeName,
            int structureVersion,
            FieldDefinition[] fields,
            int payloadOffset,
            int totalSize,
            bool isReferenceType)
        {
            TypeName = typeName;
            StructureVersion = structureVersion;
            Fields = fields;
            PayloadOffset = payloadOffset;
            TotalSize = totalSize;
            IsReferenceType = isReferenceType;
        }
    }
}
