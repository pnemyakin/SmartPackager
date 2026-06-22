using System;
using System.Collections.Generic;

namespace SmartPackager.ByteStack
{

    /// <summary>
    /// Хранит в себе массив ссылок на объекты.
    /// Используется линейный поиск O(n) — для типичных графов (1-10 ссылок)
    /// это быстрее хеш-таблицы за счёт отсутствия аллокаций и хеширования.
    /// </summary>
    internal struct RefArray
    {
        private List<RefPoint> List;

        public static RefArray AddRef(RefArray array, RefPoint point)
        {
            if (array.List == null)
                array.List = new List<RefPoint>(25);

            array.List.Add(point);
            return array;
        }

        public bool Exists(object val, out RefPoint point)
        {
            if (List == null)
            {
                point = default;
                return false;
            }

            for (int i = 0; i < List.Count; i++)
            {
                if (List[i].Data == val)
                {
                    point = List[i];
                    return true;
                }
            }

            point = default;
            return false;
        }

        public object GetObject(long pos)
        {
            if (List == null)
                return null;
            for (int i = 0; i < List.Count; i++)
            {
                if (List[i].Point == pos)
                {
                    return List[i].Data;
                }
            }

            throw new Exception("Ошибка поиска ссылки, возможно данные повреждены!");
        }
    }
}
