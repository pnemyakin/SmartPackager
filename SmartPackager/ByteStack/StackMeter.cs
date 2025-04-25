namespace SmartPackager.ByteStack
{
    /// <summary>
    /// Расчитывает размер данных, которые необходимо упаковать
    /// </summary>
    public struct StackMeter
    {
        private long Length;
        private RefArray RefArray;

        /// <summary>
        /// Получить расчитанный размер
        /// </summary>
        /// <returns>размер необходимый для упаковки данных</returns>
        public long GetCalcLength() => Length;

        /// <summary>
        /// Получить расчитанный размер
        /// </summary>
        /// <returns></returns>
        /// <exception cref="System.OutOfMemoryException">Невозможно упаковать/распаковать данные в массив, используйте Stream для упаковки!</exception>
        public int GetCalcLengthInt()
        {
            if(Length > 2147483591 || Length < 0)
                throw new System.OutOfMemoryException();

            return (int)Length;
        }

        /// <summary>
        /// Добавить в расчёт указанный неуправляймый тип
        /// </summary>
        /// <typeparam name="T">тип для которого будет расчитан размер</typeparam>
        public unsafe void Add<T>() where T : unmanaged
        {
            Length += sizeof(T);
        }

        /// <summary>
        /// Добавить в расчёт указанный массив неуправляймого типа
        /// </summary>
        /// <typeparam name="T">тип для которого будет расчитан размер</typeparam>
        /// <param name="count">размер массива (кол-во элементов)</param>
        public unsafe void Add<T>(long count) where T : unmanaged
        {
            Length += sizeof(T) * count;
        }

        /// <summary>
        /// Добавить в расчёт число длинны
        /// </summary>
        public void AddLength()
        {
            Length += sizeof(int);
        }

        /// <summary>
        /// Добавляет размер который был посчитан зарание
        /// </summary>
        public void AddFixedSize(int size)
        {
            Length += size;
        }

        /// <summary>
        /// Создаёт ссылку на объект
        /// </summary>
        /// <returns>вернёт true если данный объект упаковывается в первые и не null (иначе упаковывать не надо)</returns>
        public bool MakeReference(object val)
        {
            Length += sizeof(long);
            if (val == null)
            {
                return false;
            }
            else
            {
                if (RefArray.Exists(val, out _))
                {
                    return false;
                }
                else
                {
                    RefArray = RefArray.AddRef(RefArray,new RefPoint(Length, val));
                    return true;
                }
            }
        }
    }
}