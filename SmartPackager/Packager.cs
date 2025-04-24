using System;

namespace SmartPackager
{
    using ByteStack;

    /// <summary>
    /// Создает упаковщик для выбранного набора типов
    /// </summary>
    public static partial class Packager
    {
        internal static bool SetupDone = false;

        internal readonly static object _lock = new object();

        /// <summary>
        /// Генерирует или ищит метод упаковки (для внутренего использования)
        /// </summary>
        /// <typeparam name="T">тип для которого будет сгенерирован упаковщик</typeparam>
        /// <returns>метод упаковки</returns>
        public static IPackagerMethod<T> GetMethod<T>()
        {
            lock (_lock)//Потокобезопасность - если из разных потоков попытаются сгенерить упаковщик
            { 
                if (!SetupDone)
                {
                    PackMethods.SetupPackMethods();
                    SetupDone = true;
                }

                Type needType = typeof(T);

                //searches for a method implementation for this type or tries to generate
                if (PackMethods.PackMethodsDictionary.TryGetValue(needType, out IPackagerMethodGeneric ipm))
                {
                    return (IPackagerMethod<T>)ipm;
                }
                //поиск среди закэшеированных созданных универсальных типов из PackMethods.PackGenericNoCreatedMethodsDictionary
                else if (Automatic.GenericFactoryExtension.Cache.TryGetValue(needType, out var type))
                {
                    return (IPackagerMethod<T>)type;
                }
                //поиск среди найденных универсальных типов
                else if (PackMethods.PackGenericNoCreatedMethodsDictionary.TryGetValue(needType.GetFullName(), out var genType))
                {
                    return (IPackagerMethod<T>)Automatic.GenericFactoryExtension.Make<T>(genType);
                }
                else if (needType.IsUnManaged())
                {
                    //создаёт новый упаковщик неуправляймого типа
                    return (IPackagerMethod<T>)Automatic.PackUnmanagedAutomaticExtension.Make<T>();
                }
                else
                {
                    //создаёт новый упаковщик управляймого типа
                    return (IPackagerMethod<T>)Automatic.PackManagedAutomaticExtension.Make<T>();
                }
            }
        }

        #region Utilites
        /// <summary>
        ///Имеет ли этот тип статический размер
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static bool IsFixedType<T>()
        {
            return GetMethod<T>().IsFixedSize;
        }
        #endregion
    }
}
