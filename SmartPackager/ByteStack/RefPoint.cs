namespace SmartPackager.ByteStack
{
    /// <summary>
    /// Ссылка но объект (если Point>=0 то ссылка инача NULL или DATA)
    /// </summary>
    internal struct RefPoint
    {
        public const long NULL = -1;
        public const long DATA = -2;

        public long Point;
        public object Data;

        public RefPoint(long point, object data)
        {
            Point = point;
            Data = data;
        }
    }
}
