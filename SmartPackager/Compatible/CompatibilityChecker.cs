using System;
using System.Collections.Generic;
using System.Reflection;
using SmartPackager.Automatic;

namespace SmartPackager.Compatible
{
    /// <summary>
    /// Проверяет совместимость метаданных пакета с текущими типами.
    /// </summary>
    internal static class CompatibilityChecker
    {
        /// <summary>
        /// Проверяет совместимость для одного целевого типа.
        /// </summary>
        /// <param name="schema">Метаданные из пакета.</param>
        /// <param name="targetType">Ожидаемый тип для десериализации.</param>
        /// <returns>Отчёт о совместимости.</returns>
        public static CompatibilityReport Check(TypeDefinition[] schema, Type targetType)
        {
            var warnings = new List<FieldWarning>();
            var errors = new List<FieldWarning>();

            string targetFullName = targetType.GetFullName();

            // Ищем корневой тип в метаданных
            TypeDefinition? oldTypeDef = FindTypeInSchema(schema, targetType, targetFullName);

            if (oldTypeDef == null)
            {
                errors.Add(new FieldWarning(
                    targetType.Name, targetFullName,
                    WarningReason.TypeNotFound,
                    $"Type '{targetFullName}' not found in the packed metadata. " +
                    $"Use [TypeAlias] attribute if the type was renamed."));
                return CompatibilityReport.Incompatible(errors, 0, schema);
            }

            int payloadOffset = oldTypeDef.PayloadOffset;

            // Получаем текущий список полей типа
            var currentFields = GetTypeFields(targetType);

            // Проверяем каждое поле из СТАРОЙ схемы (из метаданных)
            foreach (var oldField in oldTypeDef.Fields)
            {
                var currentField = FindMatchingField(currentFields, oldField.Name);

                if (currentField == null)
                {
                    // Поле удалено из типа
                    if (oldField.IsCritical)
                    {
                        errors.Add(new FieldWarning(
                            oldField.Name, oldTypeDef.TypeName,
                            WarningReason.CriticalFieldUnavailable,
                            $"Critical field '{oldField.Name}' was removed from type '{targetFullName}'."));
                    }
                    else
                    {
                        warnings.Add(new FieldWarning(
                            oldField.Name, oldTypeDef.TypeName,
                            WarningReason.FieldRemoved,
                            $"Field '{oldField.Name}' no longer exists. {oldField.ByteSize} bytes will be skipped."));
                    }
                    continue;
                }

                // Проверяем совместимость упаковщика
                string currentTypeFullName = currentField.FieldType.GetFullName();
                if (!IsPackerCompatible(oldField, currentField.FieldType))
                {
                    if (oldField.IsCritical || HasCriticalAttribute(currentField))
                    {
                        errors.Add(new FieldWarning(
                            oldField.Name, oldTypeDef.TypeName,
                            WarningReason.CriticalFieldUnavailable,
                            $"Critical field '{oldField.Name}': packer '{oldField.PackerClassName}' " +
                            $"v{oldField.PackerFormatVersion} is not compatible with current type '{currentTypeFullName}'."));
                    }
                    else
                    {
                        warnings.Add(new FieldWarning(
                            oldField.Name, oldTypeDef.TypeName,
                            WarningReason.PackerMismatch,
                            $"Field '{oldField.Name}': packer '{oldField.PackerClassName}' " +
                            $"v{oldField.PackerFormatVersion} is not available for type '{currentTypeFullName}'."));
                    }
                    continue;
                }

                // Проверяем совместимость типа поля
                if (oldField.TypeName != currentTypeFullName)
                {
                    bool canConvert = AutoTypeConverters.CanConvertAuto(
                        ResolveType(oldField.TypeName) ?? typeof(object),
                        currentField.FieldType);

                    bool hasCustomConverter = HasCustomConverter(currentField, oldField.TypeName);

                    if (!canConvert && !hasCustomConverter)
                    {
                        if (HasCriticalAttribute(currentField))
                        {
                            errors.Add(new FieldWarning(
                                oldField.Name, oldTypeDef.TypeName,
                                WarningReason.CriticalFieldUnavailable,
                                $"Critical field '{oldField.Name}': type changed from '{oldField.TypeName}' " +
                                $"to '{currentTypeFullName}' and no converter is available."));
                        }
                        else
                        {
                            warnings.Add(new FieldWarning(
                                oldField.Name, oldTypeDef.TypeName,
                                WarningReason.TypeIncompatible,
                                $"Field '{oldField.Name}': type changed from '{oldField.TypeName}' " +
                                $"to '{currentTypeFullName}'. Will be set to default."));
                        }
                    }
                    else
                    {
                        warnings.Add(new FieldWarning(
                            oldField.Name, oldTypeDef.TypeName,
                            WarningReason.TypeChanged,
                            $"Field '{oldField.Name}': type changed from '{oldField.TypeName}' " +
                            $"to '{currentTypeFullName}'. Conversion will be attempted."));
                    }
                }
            }

            // Проверяем новые поля (есть в типе, но нет в метаданных)
            foreach (var currentField in currentFields)
            {
                bool found = false;
                foreach (var oldField in oldTypeDef.Fields)
                {
                    if (IsSameFieldName(oldField.Name, currentField))
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    if (HasCriticalAttribute(currentField))
                    {
                        errors.Add(new FieldWarning(
                            currentField.Name, targetFullName,
                            WarningReason.CriticalFieldUnavailable,
                            $"Critical field '{currentField.Name}' is new and has no data in the old package."));
                    }
                    else
                    {
                        warnings.Add(new FieldWarning(
                            currentField.Name, targetFullName,
                            WarningReason.FieldAdded,
                            $"Field '{currentField.Name}' is new. Default value will be used."));
                    }
                }
            }

            if (errors.Count > 0)
                return CompatibilityReport.Incompatible(errors, payloadOffset, schema);

            if (warnings.Count > 0)
                return CompatibilityReport.WithWarnings(warnings, payloadOffset, schema);

            return CompatibilityReport.Compatible(payloadOffset, schema);
        }

        #region Type resolution

        private static TypeDefinition? FindTypeInSchema(TypeDefinition[] schema, Type targetType, string targetFullName)
        {
            // Точное совпадение
            foreach (var td in schema)
                if (td.TypeName == targetFullName)
                    return td;

            // Поиск по TypeAlias
            foreach (var alias in targetType.GetCustomAttributes<TypeAliasAttribute>())
                foreach (var td in schema)
                    if (td.TypeName == alias.OldFullName)
                        return td;

            return null;
        }

        private static Type? ResolveType(string fullName)
        {
            // fullName = "Namespace:Name"
            int colon = fullName.IndexOf(':');
            if (colon < 0) return Type.GetType(fullName);

            string ns = fullName.Substring(0, colon);
            string name = fullName.Substring(colon + 1);

            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    var type = asm.GetType(ns + "." + name);
                    if (type != null) return type;
                }
                catch { }
            }
            return null;
        }

        #endregion

        #region Field matching

        private sealed class FieldInfo
        {
            public string Name { get; }
            public Type FieldType { get; }
            public MemberInfo MemberInfo { get; }

            public FieldInfo(string name, Type fieldType, MemberInfo memberInfo)
            {
                Name = name;
                FieldType = fieldType;
                MemberInfo = memberInfo;
            }
        }

        private static FieldInfo[] GetTypeFields(Type type)
        {
            var flags = BindingFlags.Public | BindingFlags.Instance;
            if (type.GetCustomAttribute<SearchPrivateFieldsAttribute>() != null)
                flags |= BindingFlags.NonPublic;

            var list = new List<FieldInfo>();

            foreach (var field in type.GetFields(flags))
            {
                if (field.IsStatic || field.IsLiteral || field.IsInitOnly) continue;
                if (field.GetCustomAttribute<NotPackAttribute>() != null) continue;
                if (field.Name.Contains("k__BackingField")) continue;
                list.Add(new FieldInfo(field.Name, field.FieldType, field));
            }

            foreach (var prop in type.GetProperties(flags))
            {
                if (!prop.CanWrite || !prop.CanRead) continue;
                if (prop.GetGetMethod(false) == null) continue;
                if (prop.GetCustomAttribute<NotPackAttribute>() != null) continue;

                var getMethod = prop.GetGetMethod(true);
                var setMethod = prop.GetSetMethod(true);
                if ((getMethod != null && getMethod.IsStatic) ||
                    (setMethod != null && setMethod.IsStatic)) continue;

                // Проверяем, не дублирует ли backing field
                if (!list.Exists(f => f.Name == prop.Name))
                    list.Add(new FieldInfo(prop.Name, prop.PropertyType, prop));
            }

            list.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
            return list.ToArray();
        }

        private static FieldInfo? FindMatchingField(FieldInfo[] currentFields, string oldFieldName)
        {
            // Точное совпадение
            foreach (var f in currentFields)
                if (f.Name == oldFieldName)
                    return f;

            // Поиск через FormerlyNamed
            foreach (var f in currentFields)
                foreach (var attr in f.MemberInfo.GetCustomAttributes<FormerlyNamedAttribute>())
                    if (attr.OldName == oldFieldName)
                        return f;

            return null;
        }

        private static bool IsSameFieldName(string oldFieldName, FieldInfo currentField)
        {
            if (currentField.Name == oldFieldName) return true;
            foreach (var attr in currentField.MemberInfo.GetCustomAttributes<FormerlyNamedAttribute>())
                if (attr.OldName == oldFieldName)
                    return true;
            return false;
        }

        #endregion

        #region Packer compatibility

        private static bool IsPackerCompatible(FieldDefinition oldField, Type currentType)
        {
            // Если упаковщик не указан — используется стандартный (автоматический)
            if (string.IsNullOrEmpty(oldField.PackerClassName))
            {
                // Проверяем, что текущий тип может быть упакован стандартным способом
                // (любой тип может — авто-генерация всегда доступна)
                return true;
            }

            // Ищем указанный класс упаковщика в загруженных сборках
            var packerType = Type.GetType(oldField.PackerClassName);
            if (packerType == null)
            {
                // Ищем по сокращённому имени
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    try
                    {
                        packerType = asm.GetType(oldField.PackerClassName);
                        if (packerType != null) break;
                    }
                    catch { }
                }
            }

            if (packerType == null) return false;

            // Проверяем, что упаковщик реализует IPackagerMethodGeneric
            if (!typeof(IPackagerMethodGeneric).IsAssignableFrom(packerType)) return false;

            // Проверяем версию формата
            if (oldField.PackerFormatVersion > 0)
            {
                try
                {
                    var instance = Activator.CreateInstance(packerType);
                    if (instance is IPackagerMethodGeneric genericPacker)
                    {
                        if (genericPacker.FormatVersion != oldField.PackerFormatVersion)
                            return false;
                    }
                }
                catch { return false; }
            }

            return true;
        }

        #endregion

        #region Attribute helpers

        private static bool HasCriticalAttribute(FieldInfo field) =>
            field.MemberInfo.GetCustomAttribute<CriticalForCompatibilityAttribute>() != null ||
            field.FieldType.GetCustomAttribute<CriticalForCompatibilityAttribute>() != null;

        private static bool HasCustomConverter(FieldInfo field, string oldTypeName)
        {
            foreach (var attr in field.MemberInfo.GetCustomAttributes<TypeConverterAttribute>())
            {
                if (attr.FromType == null)
                    return true;
                // Проверяем, что fromType совпадает
                var resolvedOld = ResolveType(oldTypeName);
                if (resolvedOld != null && attr.FromType.IsAssignableFrom(resolvedOld))
                    return true;
            }
            return false;
        }

        #endregion
    }
}
