using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SmartPackager
{
    /// <summary>
    /// Проверяет, является ли тип управляемым
    /// </summary>
    public static class UnmanagedTypeExtensios
    {
        private static readonly Dictionary<Type, bool> cachedTypes = new Dictionary<Type, bool>();
        private static readonly object _cacheLock = new object();

        /// <summary>
        /// Проверяет, является ли тип управляемым
        /// </summary>
        /// <param name="t"></param>
        /// <returns>returned true if type is unmanaged</returns>
        public static bool IsUnManaged(this Type t)
        {
            lock (_cacheLock)
            {
                if (cachedTypes.TryGetValue(t, out bool result))
                    return result;

                if (t.IsPrimitive || t.IsPointer || t.IsEnum)
                    result = true;
                else if (t.IsGenericType || !t.IsValueType)
                    result = false;
                else
                    result = t.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                              .All(x => x.FieldType.IsUnManaged());

                cachedTypes[t] = result;
                return result;
            }
        }
    }
}