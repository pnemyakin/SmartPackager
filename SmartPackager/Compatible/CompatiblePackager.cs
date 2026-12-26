using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using SmartPackager.Automatic;
using SmartPackager.ByteStack;

namespace SmartPackager.Compatible
{
    /// <summary>
    /// Упаковка/распаковка с метаданными для обратной совместимости.
    /// Позволяет читать данные даже при изменении структуры типов.
    /// </summary>
    public static class CompatiblePackager
    {
        #region PackUP_Compatible

        /// <summary>Упаковывает данные в массив байт с метаданными схемы.</summary>
        public static unsafe byte[] PackUP_Compatible<T>(IPackagerMethod<T> packer, T value)
        {
            var schema = BuildSchemaRecursive(packer, value);
            int payloadSize = CalcPayloadSize(packer, value);
            int metaSize = CompatibleSchemaWriter.CalcMetadataSize(schema);
            int totalSize = metaSize + payloadSize;
            byte[] buffer = new byte[totalSize];

            using (var ms = new MemoryStream(buffer, 0, totalSize, true))
            {
                int payloadOffset = CompatibleSchemaWriter.Write(ms, schema);
                ms.Position = payloadOffset;
                var writer = new StackWriter(new UnsafeStream(ms, payloadOffset));
                packer.PackUP(ref writer, value);
            }
            return buffer;
        }

        /// <summary>Упаковывает данные в поток с метаданными схемы.</summary>
        public static void PackUP_Compatible<T>(IPackagerMethod<T> packer, Stream destination, long offset, T value)
        {
            var schema = BuildSchemaRecursive(packer, value);
            int metaSize = CompatibleSchemaWriter.CalcMetadataSize(schema);
            long absPayloadOffset = offset + metaSize;

            destination.Position = offset;
            CompatibleSchemaWriter.Write(destination, schema);

            var writer = new StackWriter(new UnsafeStream(destination, absPayloadOffset));
            packer.PackUP(ref writer, value);
        }

        #endregion

        #region UnPack_Compatible

        /// <summary>Распаковывает данные из массива байт (с авто-стратегией совместимости).</summary>
        public static unsafe void UnPack_Compatible<T>(IPackagerMethod<T> packer, byte[] source, int offset, out T result)
        {
            var readResult = CompatibleSchemaReader.Read(source, offset);
            var report = CompatibilityChecker.Check(readResult.Schema, typeof(T));

            if (!report.CanUnpack)
                throw new IncompatibleDataException(report);

            int absPayloadOffset = offset + readResult.PayloadOffset;

            if (report.Status == CompatibilityStatus.Compatible)
            {
                fixed (byte* ptr = source)
                {
                    var arr = UnsafeArray.Create(ptr + absPayloadOffset, source.Length - absPayloadOffset);
                    var reader = new StackReader(arr);
                    packer.UnPack(ref reader, out result);
                }
            }
            else
            {
                result = UnPackFieldByField<T>(source, absPayloadOffset, readResult.Schema);
            }
        }

        /// <summary>Распаковывает данные из потока (с авто-стратегией совместимости).</summary>
        public static void UnPack_Compatible<T>(IPackagerMethod<T> packer, Stream source, long offset, out T result)
        {
            var readResult = CompatibleSchemaReader.Read(source, offset);
            var report = CompatibilityChecker.Check(readResult.Schema, typeof(T));

            if (!report.CanUnpack)
                throw new IncompatibleDataException(report);

            long absPayloadOffset = offset + readResult.PayloadOffset;

            if (report.Status == CompatibilityStatus.Compatible)
            {
                var reader = new StackReader(new UnsafeStream(source, absPayloadOffset));
                packer.UnPack(ref reader, out result);
            }
            else
            {
                var rootTd = FindRootTypeDef(readResult.Schema, typeof(T))
                    ?? throw new InvalidOperationException("Root type not found in schema");
                int payloadSize = rootTd.TotalSize;
                if (payloadSize < 0 || payloadSize > source.Length - absPayloadOffset)
                    throw new FormatException("Invalid compatible payload length");
                byte[] payloadBuf = new byte[payloadSize];
                source.Position = absPayloadOffset;
                CompatibleSchemaReader.ReadExactly(source, payloadBuf);
                result = UnPackFieldByField<T>(payloadBuf, 0, readResult.Schema);
            }
        }

        #endregion

        #region CheckCompatibility

        /// <summary>Проверяет совместимость пакета из массива байт без полной распаковки.</summary>
        public static CompatibilityReport CheckCompatibility<T>(byte[] source, int offset)
        {
            var readResult = CompatibleSchemaReader.Read(source, offset);
            return CompatibilityChecker.Check(readResult.Schema, typeof(T));
        }

        /// <summary>Проверяет совместимость пакета из потока без полной распаковки.</summary>
        public static CompatibilityReport CheckCompatibility<T>(Stream source, long offset)
        {
            var readResult = CompatibleSchemaReader.Read(source, offset);
            return CompatibilityChecker.Check(readResult.Schema, typeof(T));
        }

        #endregion

        #region Schema building (recursive)

        private static TypeDefinition[] BuildSchemaRecursive<T>(IPackagerMethod<T> packer, T value)
        {
            var result = new List<TypeDefinition>();
            var visited = new HashSet<Type>();
            CollectTypeDef(typeof(T), value, result, visited);
            return result.ToArray();
        }

        private static void CollectTypeDef(Type type, object? value, List<TypeDefinition> result, HashSet<Type> visited)
        {
            if (!visited.Add(type)) return;

            string fullName = type.GetFullName();
            var memberInfos = GetTypeMembers(type);

            var fields = new List<FieldDefinition>();
            int currentOffset = type.IsValueType ? 0 : 8;

            foreach (var member in memberInfos)
            {
                var fieldType = member.GetUnderlyingType();
                string fieldTypeName = fieldType.GetFullName();
                var fieldPacker = GetPackerForType(fieldType);
                string? packerClassName = GetPackerClassName(fieldPacker);
                int packerVersion = fieldPacker?.FormatVersion ?? 0;

                object? fieldValue = value != null ? GetMemberValue(member, value) : null;
                int fieldSize = ComputeFieldSizeFast(fieldPacker, fieldType, fieldValue);

                bool isFixed = fieldPacker?.IsFixedSize ?? fieldType.IsUnManaged();
                bool isValueType = fieldType.IsValueType;
                bool isNullable = !isValueType ||
                    (fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(Nullable<>));

                bool isCritical = member.GetCustomAttribute<CriticalForCompatibilityAttribute>() != null ||
                                  fieldType.GetCustomAttribute<CriticalForCompatibilityAttribute>() != null;

                fields.Add(new FieldDefinition(
                    name: member.Name, typeName: fieldTypeName,
                    packerClassName: packerClassName, packerFormatVersion: packerVersion,
                    byteOffset: currentOffset, byteSize: fieldSize,
                    isFixedSize: isFixed, isValueType: isValueType,
                    isNullable: isNullable, isCritical: isCritical));

                currentOffset += fieldSize;

                if (IsUserDefinedType(fieldType) && fieldValue != null)
                    CollectTypeDef(fieldType, fieldValue, result, visited);
            }

            result.Add(new TypeDefinition(
                typeName: fullName,
                structureVersion: ComputeStructureVersion(fields),
                fields: fields.ToArray(),
                payloadOffset: 0, totalSize: currentOffset,
                isReferenceType: !type.IsValueType));
        }

        private static bool IsUserDefinedType(Type type)
        {
            if (type.IsPrimitive || type.IsEnum || type == typeof(string)) return false;
            if (type.IsArray) return false;
            if (type.Namespace != null && type.Namespace.StartsWith("System")) return false;
            return true;
        }

        private static MemberInfo[] GetTypeMembers(Type type)
        {
            var osf = type.GetCustomAttribute<SearchPrivateFieldsAttribute>();
            var flags = osf == null
                ? BindingFlags.Public | BindingFlags.Instance
                : BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

            var fieldQuery =
                from field in type.GetFields(flags)
                where !field.IsDefined(typeof(NonSerializedAttribute), inherit: false)
                   && !field.IsLiteral && !field.IsInitOnly && !field.IsStatic
                where field.GetCustomAttribute<NotPackAttribute>() == null
                where !field.Name.Contains("k__BackingField")
                select (MemberInfo)field;

            var propQuery =
                from property in type.GetProperties(flags)
                where property.CanWrite && property.CanRead
                where property.GetGetMethod(false) != null
                where property.GetCustomAttribute<NotPackAttribute>() == null
                where !IsStaticProperty(property)
                select (MemberInfo)property;

            return (from m in fieldQuery.Union(propQuery) orderby m.Name ascending select m).ToArray();
        }

        private static bool IsStaticProperty(PropertyInfo p)
        {
            var g1 = p.GetGetMethod(false); var g2 = p.GetGetMethod(true);
            var s1 = p.GetSetMethod(false); var s2 = p.GetSetMethod(true);
            return (g1 != null && g1.IsStatic) || (g2 != null && g2.IsStatic) ||
                   (s1 != null && s1.IsStatic) || (s2 != null && s2.IsStatic);
        }

        private static IPackagerMethodGeneric? GetPackerForType(Type type)
        {
            try
            {
                if (PackMethods.PackMethodsDictionary.TryGetValue(type, out var ipm)) return ipm;
                if (Automatic.GenericFactoryExtension.Cache.TryGetValue(type, out var cached)) return cached;
                return null;
            }
            catch { return null; }
        }

        private static string? GetPackerClassName(IPackagerMethodGeneric? packer)
        {
            if (packer == null) return null;
            var pt = packer.GetType();
            if (pt.IsGenericType)
            {
                var gd = pt.GetGenericTypeDefinition();
                if (gd == typeof(Automatic.PackUnmanagedAutomatic<>) ||
                    gd == typeof(Automatic.PackManagedAutomatic<>))
                    return null;
            }
            return pt.FullName;
        }

        #endregion

        #region Fast field size (cached delegates)

        private static readonly Dictionary<Type, object> _getSizeDelegates = new();
        private static readonly object _lockDel = new();

        private static int ComputeFieldSizeFast(IPackagerMethodGeneric? packer, Type fieldType, object? fieldValue)
        {
            if (fieldType.IsUnManaged())
            {
                var m = new StackMeter();
                m.AddFixedSize(System.Runtime.InteropServices.Marshal.SizeOf(fieldType));
                return m.GetCalcLengthInt();
            }
            if (fieldValue == null && !fieldType.IsValueType)
                return 8;
            if (packer == null) return 0;

            var pt = packer.GetType();
            if (!_getSizeDelegates.TryGetValue(pt, out var d))
            {
                lock (_lockDel)
                {
                    if (!_getSizeDelegates.TryGetValue(pt, out d))
                    {
                        d = BuildGetSizeDelegate(packer);
                        _getSizeDelegates[pt] = d;
                    }
                }
            }
            return ((Func<object?, int>)d)(fieldValue);
        }

        private static Func<object?, int> BuildGetSizeDelegate(IPackagerMethodGeneric packer)
        {
            var gsMethod = packer.GetType().GetMethod("GetSize", BindingFlags.Public | BindingFlags.Instance);
            if (gsMethod == null) return _ => 0;
            return value =>
            {
                var meter = new StackMeter();
                try
                {
                    var args = new object?[] { meter, value };
                    gsMethod.Invoke(packer, args);
                    meter = (StackMeter)args[0]!;
                }
                catch { }
                return meter.GetCalcLengthInt();
            };
        }

        private static int CalcPayloadSize<T>(IPackagerMethod<T> packer, T value)
        {
            var meter = new StackMeter();
            packer.GetSize(ref meter, value);
            return meter.GetCalcLengthInt();
        }

        private static int ComputeStructureVersion(List<FieldDefinition> fields)
        {
            uint hash = 0x811C9DC5;
            foreach (var f in fields) { hash = HashString(hash, f.Name); hash = HashString(hash, f.TypeName); }
            return unchecked((int)hash);
        }

        private static uint HashString(uint hash, string s)
        {
            foreach (char c in s) { hash ^= c; hash *= 0x01000193; }
            return hash;
        }

        #endregion

        #region FieldByField unpacking (single reader + Seek)

        private static unsafe T UnPackFieldByField<T>(byte[] source, int payloadOffset, TypeDefinition[] schema)
        {
            T result = typeof(T).IsValueType ? default! : (T)Activator.CreateInstance(typeof(T))!;
            var rootTypeDef = FindRootTypeDef(schema, typeof(T))
                ?? throw new InvalidOperationException($"Root type {typeof(T).FullName} not found in schema");

            fixed (byte* ptr = source)
            {
                var fullArray = UnsafeArray.Create(ptr + payloadOffset, source.Length - payloadOffset);
                var reader = new StackReader(fullArray);

                foreach (var oldField in rootTypeDef.Fields)
                {
                    var currentMember = FindMember(typeof(T), oldField.Name);
                    if (currentMember == null) continue;

                    var curType = currentMember.GetUnderlyingType();
                    bool typesMatch = curType.GetFullName() == oldField.TypeName;

                    if (typesMatch)
                    {
                        try
                        {
                            reader.Seek(oldField.ByteOffset);
                            var value = ReadValueOfTypeCached(ref reader, curType);
                            SetMemberValue(currentMember, ref result, value);
                        }
                        catch { }
                    }
                    else
                    {
                        var oldType = ResolveTypeByName(oldField.TypeName);
                        if (oldType != null && AutoTypeConverters.CanConvertAuto(oldType, curType))
                        {
                            try
                            {
                                reader.Seek(oldField.ByteOffset);
                                var oldVal = ReadValueOfTypeCached(ref reader, oldType);
                                var conv = AutoTypeConverters.TryConvertAuto(oldVal, oldType, curType, out _);
                                SetMemberValue(currentMember, ref result, conv);
                            }
                            catch { }
                        }
                    }
                }
            }

            ApplyDefaultsForNewFields(rootTypeDef, ref result);
            return result;
        }

        private static void ApplyDefaultsForNewFields<T>(TypeDefinition oldTypeDef, ref T result)
        {
            var flags = BindingFlags.Public | BindingFlags.Instance;
            var allMembers = typeof(T).GetFields(flags).Cast<MemberInfo>()
                .Concat(typeof(T).GetProperties(flags))
                .Where(m => m.GetCustomAttribute<NotPackAttribute>() == null);

            foreach (var member in allMembers)
            {
                if (!oldTypeDef.Fields.Any(f => IsMatchingFieldName(f.Name, member)))
                {
                    var da = member.GetCustomAttribute<DefaultWhenMissingAttribute>();
                    if (da != null) SetMemberValue(member, ref result, da.Value);
                }
            }
        }

        private static MemberInfo? FindMember(Type type, string fieldName)
        {
            var flags = BindingFlags.Public | BindingFlags.Instance;
            if (type.GetCustomAttribute<SearchPrivateFieldsAttribute>() != null)
                flags |= BindingFlags.NonPublic;

            foreach (var fi in type.GetFields(flags))
                if (fi.Name == fieldName) return fi;
            foreach (var pi in type.GetProperties(flags))
                if (pi.Name == fieldName) return pi;

            foreach (var fi in type.GetFields(flags))
                foreach (var a in fi.GetCustomAttributes<FormerlyNamedAttribute>())
                    if (a.OldName == fieldName) return fi;
            foreach (var pi in type.GetProperties(flags))
                foreach (var a in pi.GetCustomAttributes<FormerlyNamedAttribute>())
                    if (a.OldName == fieldName) return pi;

            return null;
        }

        private static bool IsMatchingFieldName(string oldFieldName, MemberInfo member)
        {
            if (member.Name == oldFieldName) return true;
            foreach (var a in member.GetCustomAttributes<FormerlyNamedAttribute>())
                if (a.OldName == oldFieldName) return true;
            return false;
        }

        private static TypeDefinition? FindRootTypeDef(TypeDefinition[] schema, Type targetType)
        {
            string targetName = targetType.GetFullName();
            foreach (var td in schema)
                if (td.TypeName == targetName)
                    return td;

            // Поиск через TypeAlias
            foreach (var alias in targetType.GetCustomAttributes<TypeAliasAttribute>())
                foreach (var td in schema)
                    if (td.TypeName == alias.OldFullName)
                        return td;

            return null;
        }

        #endregion

        #region Cached UnPack delegates (with ref struct support)

        private delegate object? UnPackDelegate(ref StackReader reader);

        private static readonly Dictionary<Type, UnPackDelegate> _unpackDelegates = new();

        private static object? ReadValueOfTypeCached(ref StackReader reader, Type type)
        {
            if (!_unpackDelegates.TryGetValue(type, out var d))
            {
                lock (_lockDel)
                {
                    if (!_unpackDelegates.TryGetValue(type, out d))
                    {
                        d = BuildUnPackDelegate(type);
                        _unpackDelegates[type] = d;
                    }
                }
            }
            return d(ref reader);
        }

        private static UnPackDelegate BuildUnPackDelegate(Type type)
        {
            var gmGeneric = typeof(Packager).GetMethod(nameof(Packager.GetMethod),
                BindingFlags.Public | BindingFlags.Static);
            var gmTyped = gmGeneric!.MakeGenericMethod(type);
            var packer = gmTyped.Invoke(null, null);
            if (packer == null) return (ref StackReader _) => null;

            // Получаем UnPack метод: void UnPack(ref StackReader reader, out T destination)
            var upMethod = packer.GetType().GetMethod("UnPack", BindingFlags.Public | BindingFlags.Instance);
            if (upMethod == null) return (ref StackReader _) => null;

            return (ref StackReader reader) =>
            {
                // Передаём reader как ref (через boxing в object[] с последующим извлечением)
                var args = new object?[] { reader, null };
                try
                {
                    upMethod.Invoke(packer, args);
                    reader = (StackReader)args[0]!; // извлекаем модифицированный reader
                    return args[1];
                }
                catch
                {
                    reader = (StackReader)args[0]!;
                    return null;
                }
            };
        }

        #endregion

        #region Helpers

        private static Type? ResolveTypeByName(string fullName)
        {
            int colon = fullName.IndexOf(':');
            if (colon < 0) return Type.GetType(fullName);
            string tn = fullName.Substring(0, colon) + "." + fullName.Substring(colon + 1);
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try { var t = asm.GetType(tn); if (t != null) return t; } catch { }
            }
            return null;
        }

        private static object? GetMemberValue(MemberInfo member, object container) =>
            member switch
            {
                FieldInfo fi => fi.GetValue(container),
                PropertyInfo pi => pi.GetValue(container),
                _ => null
            };

        private static void SetMemberValue<T>(MemberInfo member, ref T container, object? value)
        {
            try
            {
                switch (member)
                {
                    case FieldInfo fi:
                        if (typeof(T).IsValueType) { object b = container!; fi.SetValue(b, value); container = (T)b; }
                        else fi.SetValue(container, value);
                        break;
                    case PropertyInfo pi:
                        if (typeof(T).IsValueType) { object b = container!; pi.SetValue(b, value); container = (T)b; }
                        else pi.SetValue(container, value);
                        break;
                }
            }
            catch { }
        }

        #endregion
    }

    /// <summary>Исключение при невозможности распаковать данные из-за несовместимости схемы.</summary>
    public class IncompatibleDataException : Exception
    {
        /// <summary>Отчёт о несовместимости.</summary>
        public CompatibilityReport Report { get; }
        /// <summary>Создаёт исключение на основе отчёта о совместимости.</summary>
        public IncompatibleDataException(CompatibilityReport report)
            : base(FormatMessage(report)) { Report = report; }

        private static string FormatMessage(CompatibilityReport report)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Cannot unpack data: incompatible schema.");
            foreach (var e in report.Errors) sb.AppendLine($"  Error: {e}");
            return sb.ToString();
        }
    }
}
