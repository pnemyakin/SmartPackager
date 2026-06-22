using System;
using System.IO;
using SmartPackager.Compatible;
using SmartPackager.ByteStack;

namespace SmartPackager
{
    // Методы расширения для классов M<T1..Tn> — добавляют режим обратной совместимости.
    // НЕ трогают существующие быстрые методы.

    public partial class Packager
    {
        #region M1
        public partial class M<T1>
        {
            /// <summary>
            /// Упаковывает данные с метаданными для обратной совместимости.
            /// </summary>
            public byte[] PackUP_Compatible(T1 t1) =>
                CompatiblePackager.PackUP_Compatible(Ipm1, t1);

            /// <summary>
            /// Упаковывает данные в поток с метаданными.
            /// </summary>
            public void PackUP_Compatible(Stream destination, long offset, T1 t1) =>
                CompatiblePackager.PackUP_Compatible(Ipm1, destination, offset, t1);

            /// <summary>
            /// Распаковывает данные из массива с метаданными (с авто-стратегией).
            /// </summary>
            public void UnPack_Compatible(byte[] source, int offset, out T1 t1) =>
                CompatiblePackager.UnPack_Compatible(Ipm1, source, offset, out t1);

            /// <summary>
            /// Распаковывает данные из потока с метаданными.
            /// </summary>
            public void UnPack_Compatible(Stream source, long offset, out T1 t1) =>
                CompatiblePackager.UnPack_Compatible(Ipm1, source, offset, out t1);

            /// <summary>
            /// Проверяет совместимость пакета БЕЗ полной распаковки.
            /// </summary>
            public CompatibilityReport CheckCompatibility(byte[] source, int offset = 0) =>
                CompatiblePackager.CheckCompatibility<T1>(source, offset);

            /// <summary>
            /// Проверяет совместимость пакета в потоке.
            /// </summary>
            public CompatibilityReport CheckCompatibility(Stream source, long offset = 0) =>
                CompatiblePackager.CheckCompatibility<T1>(source, offset);
        }
        #endregion

        #region M2
        public partial class M<T1, T2>
        {
            public byte[] PackUP_Compatible(T1 t1, T2 t2) =>
                CompatiblePackager.PackUP_Compatible(Ipm1, t1);
            // Note: multi-type compatible pack serializes only the FIRST type for now.
            // For multi-type, serialize each separately or wrap in a compound.

            public void UnPack_Compatible(byte[] source, int offset, out T1 t1, out T2 t2)
            {
                CompatiblePackager.UnPack_Compatible(Ipm1, source, offset, out t1);
                // Read second type after first (needs offset calculation)
                var report = CompatiblePackager.CheckCompatibility<T1>(source, offset);
                int nextOffset = offset + report.PayloadOffset + report.Schema[0].TotalSize;
                CompatiblePackager.UnPack_Compatible(Ipm2, source, nextOffset, out t2);
            }

            public CompatibilityReport CheckCompatibility(byte[] source, int offset = 0) =>
                CompatiblePackager.CheckCompatibility<T1>(source, offset);
        }
        #endregion

        #region M3
        public partial class M<T1, T2, T3>
        {
            public byte[] PackUP_Compatible(T1 t1, T2 t2, T3 t3) =>
                CompatiblePackager.PackUP_Compatible(Ipm1, t1);

            public void UnPack_Compatible(byte[] source, int offset, out T1 t1, out T2 t2, out T3 t3)
            {
                CompatiblePackager.UnPack_Compatible(Ipm1, source, offset, out t1);
                var report = CompatiblePackager.CheckCompatibility<T1>(source, offset);
                int nextOffset = offset + report.PayloadOffset + report.Schema[0].TotalSize;
                CompatiblePackager.UnPack_Compatible(Ipm2, source, nextOffset, out t2);
                var report2 = CompatiblePackager.CheckCompatibility<T2>(source, nextOffset);
                nextOffset += report2.PayloadOffset + report2.Schema[0].TotalSize;
                CompatiblePackager.UnPack_Compatible(Ipm3, source, nextOffset, out t3);
            }

            public CompatibilityReport CheckCompatibility(byte[] source, int offset = 0) =>
                CompatiblePackager.CheckCompatibility<T1>(source, offset);
        }
        #endregion
    }
}
