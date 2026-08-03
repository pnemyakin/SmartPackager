using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace SmartPackager.Compatible
{
    /// <summary>
    /// Статус совместимости пакета с текущей версией типов.
    /// </summary>
    public enum CompatibilityStatus
    {
        /// <summary>Полная совместимость — StructureVersion совпал один-в-один.</summary>
        Compatible,

        /// <summary>Можно распаковать, но есть изменения (добавлены/удалены/изменены поля).</summary>
        CompatibleWithWarnings,

        /// <summary>Невозможно распаковать — неустранимая несовместимость.</summary>
        Incompatible
    }

    /// <summary>
    /// Причина предупреждения/ошибки совместимости.
    /// </summary>
    public enum WarningReason
    {
        /// <summary>Поле добавлено в новой версии типа (отсутствует в старых данных).</summary>
        FieldAdded,

        /// <summary>Поле удалено из новой версии типа (присутствует в старых данных, будет пропущено).</summary>
        FieldRemoved,

        /// <summary>Тип поля изменился. Если возможно — будет выполнена конвертация.</summary>
        TypeChanged,

        /// <summary>Тип поля изменился и конвертация невозможна. Поле получит default.</summary>
        TypeIncompatible,

        /// <summary>Упаковщик для типа поля недоступен или его версия не совпадает.</summary>
        PackerMismatch,

        /// <summary>Корневой тип не найден в загруженных сборках.</summary>
        TypeNotFound,

        /// <summary>Критическое поле не может быть прочитано — пакет несовместим.</summary>
        CriticalFieldUnavailable
    }

    /// <summary>
    /// Отдельное предупреждение/ошибка совместимости.
    /// </summary>
    public sealed class FieldWarning
    {
        /// <summary>Имя поля.</summary>
        public string FieldName { get; }
        /// <summary>Имя типа, которому принадлежит поле.</summary>
        public string TypeName { get; }
        /// <summary>Причина предупреждения/ошибки.</summary>
        public WarningReason Reason { get; }
        /// <summary>Текстовое описание проблемы.</summary>
        public string Description { get; }

        /// <summary>Создаёт запись о предупреждении/ошибке совместимости.</summary>
        public FieldWarning(string fieldName, string typeName, WarningReason reason, string description)
        {
            FieldName = fieldName;
            TypeName = typeName;
            Reason = reason;
            Description = description;
        }

        /// <summary>Строковое представление предупреждения.</summary>
        public override string ToString() => $"[{Reason}] {TypeName}.{FieldName}: {Description}";
    }

    /// <summary>
    /// Полный отчёт о совместимости пакета.
    /// </summary>
    public sealed class CompatibilityReport
    {
        /// <summary>Общий статус совместимости.</summary>
        public CompatibilityStatus Status { get; }

        /// <summary>True для Compatible и CompatibleWithWarnings.</summary>
        public bool CanUnpack => Status != CompatibilityStatus.Incompatible;

        /// <summary>Все предупреждения (пусто если Compatible).</summary>
        public IReadOnlyList<FieldWarning> Warnings { get; }

        /// <summary>Критические ошибки (только при Incompatible).</summary>
        public IReadOnlyList<FieldWarning> Errors { get; }

        /// <summary>Смещение до Payload в исходном массиве байт.</summary>
        public int PayloadOffset { get; }

        /// <summary>Метаданные из пакета (могут быть использованы для ручной распаковки).</summary>
        public TypeDefinition[] Schema { get; }

        /// <summary>Создаёт отчёт о совместимости.</summary>
        public CompatibilityReport(
            CompatibilityStatus status,
            IReadOnlyList<FieldWarning> warnings,
            IReadOnlyList<FieldWarning> errors,
            int payloadOffset,
            TypeDefinition[] schema)
        {
            Status = status;
            Warnings = warnings;
            Errors = errors;
            PayloadOffset = payloadOffset;
            Schema = schema;
        }

        internal static CompatibilityReport Compatible(int payloadOffset, TypeDefinition[] schema) =>
            new(CompatibilityStatus.Compatible,
                Array.Empty<FieldWarning>(),
                Array.Empty<FieldWarning>(),
                payloadOffset, schema);

        internal static CompatibilityReport WithWarnings(
            List<FieldWarning> warnings, int payloadOffset, TypeDefinition[] schema) =>
            new(CompatibilityStatus.CompatibleWithWarnings,
                warnings.AsReadOnly(),
                Array.Empty<FieldWarning>(),
                payloadOffset, schema);

        internal static CompatibilityReport Incompatible(
            List<FieldWarning> errors, int payloadOffset, TypeDefinition[] schema) =>
            new(CompatibilityStatus.Incompatible,
                Array.Empty<FieldWarning>(),
                errors.AsReadOnly(),
                payloadOffset, schema);
    }
}
