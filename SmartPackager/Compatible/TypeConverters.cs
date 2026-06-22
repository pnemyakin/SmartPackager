using System;
using System.Collections.Generic;

namespace SmartPackager.Compatible
{
    /// <summary>
    /// Интерфейс пользовательского конвертера типов.
    /// Реализуйте и укажите через [TypeConverter] на поле.
    /// </summary>
    public interface ITypeConverter
    {
        /// <summary>Может ли конвертер преобразовать from → to.</summary>
        bool CanConvert(Type from, Type to);

        /// <summary>Выполняет преобразование значения.</summary>
        object? Convert(object? value, Type from, Type to);
    }

    /// <summary>
    /// Встроенные автоматические конвертеры типов.
    /// Работают без атрибутов, применяются при изменении типа поля.
    /// </summary>
    internal static class AutoTypeConverters
    {
        // Безопасные конвертации (без потери данных) — не генерируют Warning
        private static readonly Dictionary<(Type, Type), Func<object, object>> Safe = new()
        {
            [(typeof(byte),   typeof(short))]   = v => (short)(byte)v,
            [(typeof(byte),   typeof(ushort))]  = v => (ushort)(byte)v,
            [(typeof(byte),   typeof(int))]     = v => (int)(byte)v,
            [(typeof(byte),   typeof(uint))]    = v => (uint)(byte)v,
            [(typeof(byte),   typeof(long))]    = v => (long)(byte)v,
            [(typeof(byte),   typeof(ulong))]   = v => (ulong)(byte)v,
            [(typeof(byte),   typeof(float))]   = v => (float)(byte)v,
            [(typeof(byte),   typeof(double))]  = v => (double)(byte)v,

            [(typeof(sbyte),  typeof(short))]   = v => (short)(sbyte)v,
            [(typeof(sbyte),  typeof(int))]     = v => (int)(sbyte)v,
            [(typeof(sbyte),  typeof(long))]    = v => (long)(sbyte)v,
            [(typeof(sbyte),  typeof(float))]   = v => (float)(sbyte)v,
            [(typeof(sbyte),  typeof(double))]  = v => (double)(sbyte)v,

            [(typeof(short),  typeof(int))]     = v => (int)(short)v,
            [(typeof(short),  typeof(long))]    = v => (long)(short)v,
            [(typeof(short),  typeof(float))]   = v => (float)(short)v,
            [(typeof(short),  typeof(double))]  = v => (double)(short)v,

            [(typeof(ushort), typeof(int))]     = v => (int)(ushort)v,
            [(typeof(ushort), typeof(uint))]    = v => (uint)(ushort)v,
            [(typeof(ushort), typeof(long))]    = v => (long)(ushort)v,
            [(typeof(ushort), typeof(ulong))]   = v => (ulong)(ushort)v,
            [(typeof(ushort), typeof(float))]   = v => (float)(ushort)v,
            [(typeof(ushort), typeof(double))]  = v => (double)(ushort)v,

            [(typeof(int),    typeof(long))]    = v => (long)(int)v,
            [(typeof(int),    typeof(float))]   = v => (float)(int)v,
            [(typeof(int),    typeof(double))]  = v => (double)(int)v,

            [(typeof(uint),   typeof(long))]    = v => (long)(uint)v,
            [(typeof(uint),   typeof(ulong))]   = v => (ulong)(uint)v,
            [(typeof(uint),   typeof(float))]   = v => (float)(uint)v,
            [(typeof(uint),   typeof(double))]  = v => (double)(uint)v,

            [(typeof(long),   typeof(double))]  = v => (double)(long)v,
            [(typeof(ulong),  typeof(double))]  = v => (double)(ulong)v,

            [(typeof(float),  typeof(double))]  = v => (double)(float)v,

            [(typeof(char),   typeof(ushort))]  = v => (ushort)(char)v,
            [(typeof(char),   typeof(int))]     = v => (int)(char)v,
        };

        // Конвертации с возможной потерей данных — генерируют Warning
        private static readonly Dictionary<(Type, Type), Func<object, object>> Lossy = new()
        {
            [(typeof(short),  typeof(byte))]    = v => (byte)(short)v,
            [(typeof(short),  typeof(sbyte))]   = v => (sbyte)(short)v,
            [(typeof(int),    typeof(byte))]    = v => (byte)(int)v,
            [(typeof(int),    typeof(sbyte))]   = v => (sbyte)(int)v,
            [(typeof(int),    typeof(short))]   = v => (short)(int)v,
            [(typeof(int),    typeof(ushort))]  = v => (ushort)(int)v,
            [(typeof(long),   typeof(int))]     = v => (int)(long)v,
            [(typeof(long),   typeof(uint))]    = v => (uint)(long)v,
            [(typeof(long),   typeof(float))]   = v => (float)(long)v,
            [(typeof(ulong),  typeof(long))]    = v => (long)(ulong)v,
            [(typeof(float),  typeof(int))]     = v => (int)(float)v,
            [(typeof(float),  typeof(long))]    = v => (long)(float)v,
            [(typeof(double), typeof(float))]   = v => (float)(double)v,
            [(typeof(double), typeof(int))]     = v => (int)(double)v,
            [(typeof(double), typeof(long))]    = v => (long)(double)v,
        };

        /// <summary>
        /// Проверяет, можно ли автоматически сконвертировать from → to.
        /// </summary>
        public static bool CanConvertAuto(Type from, Type to)
        {
            if (from == to) return true;
            if (Safe.ContainsKey((from, to))) return true;
            if (Lossy.ContainsKey((from, to))) return true;
            // string ↔ примитивы
            if (to == typeof(string)) return true;
            if (from == typeof(string) && IsStringParsable(to)) return true;
            return false;
        }

        /// <summary>
        /// Пытается автоматически сконвертировать значение.
        /// </summary>
        /// <returns>Сконвертированное значение или исходное, если конвертация невозможна.</returns>
        public static object? TryConvertAuto(object? value, Type from, Type to, out bool wasLossy)
        {
            wasLossy = false;
            if (value == null) return null;
            if (from == to) return value;

            // String → T
            if (from == typeof(string) && value is string s)
            {
                wasLossy = true; // парсинг всегда lossy
                return ParseString(s, to) ?? value;
            }

            // T → String
            if (to == typeof(string))
            {
                wasLossy = true;
                return value.ToString();
            }

            if (Safe.TryGetValue((from, to), out var safeFunc))
                return safeFunc(value);

            if (Lossy.TryGetValue((from, to), out var lossyFunc))
            {
                wasLossy = true;
                return lossyFunc(value);
            }

            return value;
        }

        /// <summary>
        /// Возвращает true, если конвертация является lossy (с потенциальной потерей данных).
        /// </summary>
        public static bool IsLossyConversion(Type from, Type to)
        {
            if (from == to) return false;
            if (to == typeof(string)) return true;
            if (from == typeof(string)) return true;
            return Lossy.ContainsKey((from, to));
        }

        private static bool IsStringParsable(Type type)
        {
            return type == typeof(int) || type == typeof(long) || type == typeof(float) ||
                   type == typeof(double) || type == typeof(bool) || type == typeof(short) ||
                   type == typeof(byte) || type == typeof(uint) || type == typeof(ulong) ||
                   type == typeof(ushort) || type == typeof(sbyte) || type == typeof(decimal);
        }

        private static object? ParseString(string s, Type to)
        {
            try
            {
                if (to == typeof(int)) return int.Parse(s);
                if (to == typeof(long)) return long.Parse(s);
                if (to == typeof(float)) return float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
                if (to == typeof(double)) return double.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
                if (to == typeof(bool)) return bool.Parse(s);
                if (to == typeof(short)) return short.Parse(s);
                if (to == typeof(byte)) return byte.Parse(s);
                if (to == typeof(uint)) return uint.Parse(s);
                if (to == typeof(ulong)) return ulong.Parse(s);
                if (to == typeof(ushort)) return ushort.Parse(s);
                if (to == typeof(sbyte)) return sbyte.Parse(s);
                if (to == typeof(decimal)) return decimal.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
            }
            catch { }
            return null;
        }
    }
}
