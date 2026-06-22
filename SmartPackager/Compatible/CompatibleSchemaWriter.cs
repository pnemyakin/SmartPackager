using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SmartPackager.Compatible
{
    /// <summary>
    /// Записывает заголовок + StringTable + TypeDefs в бинарный поток.
    /// Формат:
    ///   [4] сигнатура "SPMC"
    ///   [4] версия формата
    ///   [4] offsetToStringTable
    ///   [4] offsetToPayload
    ///   ... StringTable ...
    ///   ... TypeDefs ...
    ///   ... Payload (данные) ...
    /// </summary>
    internal static class CompatibleSchemaWriter
    {
        private const int Signature = 0x434D5053; // "SPMC" в little-endian
        private const int FormatVersion = 1;

        /// <summary>
        /// Записывает полные метаданные пакета в поток.
        /// </summary>
        /// <param name="stream">Целевой поток (должен поддерживать запись).</param>
        /// <param name="schema">Массив описаний типов для записи.</param>
        /// <returns>Смещение в потоке, с которого начинается Payload.</returns>
        public static int Write(Stream stream, TypeDefinition[] schema)
        {
            // 1. Строим StringTable (дедуплицированные строки)
            var stringTable = BuildStringTable(schema);
            byte[] stringTableBytes = SerializeStringTable(stringTable);

            // 2. Сериализуем TypeDefs
            byte[] typeDefsBytes = SerializeTypeDefs(schema, stringTable);

            // 3. Вычисляем смещения
            int headerSize = 16;
            int stringTableOffset = headerSize;
            int typeDefsOffset = stringTableOffset + stringTableBytes.Length;
            int payloadOffset = typeDefsOffset + typeDefsBytes.Length;

            // 4. Пишем заголовок
            byte[] header = new byte[headerSize];
            WriteInt32LE(header, 0, Signature);
            WriteInt32LE(header, 4, FormatVersion);
            WriteInt32LE(header, 8, stringTableOffset);
            WriteInt32LE(header, 12, payloadOffset);
            stream.Write(header, 0, headerSize);

            // 5. Пишем StringTable
            stream.Write(stringTableBytes, 0, stringTableBytes.Length);

            // 6. Пишем TypeDefs
            stream.Write(typeDefsBytes, 0, typeDefsBytes.Length);

            return payloadOffset;
        }

        /// <summary>
        /// Вычисляет полный размер метаданных (заголовок + StringTable + TypeDefs)
        /// без записи в поток. Используется для CalcNeedSize.
        /// </summary>
        public static int CalcMetadataSize(TypeDefinition[] schema)
        {
            var stringTable = BuildStringTable(schema);
            byte[] stringTableBytes = SerializeStringTable(stringTable);
            byte[] typeDefsBytes = SerializeTypeDefs(schema, stringTable);

            return 16 + stringTableBytes.Length + typeDefsBytes.Length;
        }

        #region StringTable

        private static List<string> BuildStringTable(TypeDefinition[] schema)
        {
            var set = new HashSet<string>();
            foreach (var td in schema)
            {
                set.Add(td.TypeName);
                foreach (var fd in td.Fields)
                {
                    set.Add(fd.Name);
                    set.Add(fd.TypeName);
                    if (!string.IsNullOrEmpty(fd.PackerClassName))
                        set.Add(fd.PackerClassName);
                }
            }
            return new List<string>(set);
        }

        private static byte[] SerializeStringTable(List<string> strings)
        {
            using var ms = new MemoryStream();
            byte[] countBuf = new byte[4];
            WriteInt32LE(countBuf, 0, strings.Count);
            ms.Write(countBuf, 0, 4);

            foreach (var s in strings)
            {
                byte[] utf8 = Encoding.UTF8.GetBytes(s ?? "");
                WriteInt32LE(countBuf, 0, utf8.Length);
                ms.Write(countBuf, 0, 4);
                ms.Write(utf8, 0, utf8.Length);
            }
            return ms.ToArray();
        }

        #endregion

        #region TypeDefs

        private static byte[] SerializeTypeDefs(TypeDefinition[] schema, List<string> stringTable)
        {
            using var ms = new MemoryStream();
            byte[] buf = new byte[4];
            WriteInt32LE(buf, 0, schema.Length);
            ms.Write(buf, 0, 4);

            foreach (var td in schema)
            {
                // typeNameIdx
                WriteInt32LE(buf, 0, stringTable.IndexOf(td.TypeName));
                ms.Write(buf, 0, 4);
                // structureVersion
                WriteInt32LE(buf, 0, td.StructureVersion);
                ms.Write(buf, 0, 4);
                // fieldCount
                WriteInt32LE(buf, 0, td.Fields.Length);
                ms.Write(buf, 0, 4);
                // isReferenceType
                ms.WriteByte((byte)(td.IsReferenceType ? 1 : 0));
                // payloadOffset
                WriteInt32LE(buf, 0, td.PayloadOffset);
                ms.Write(buf, 0, 4);
                // totalSize
                WriteInt32LE(buf, 0, td.TotalSize);
                ms.Write(buf, 0, 4);

                foreach (var fd in td.Fields)
                {
                    // nameIdx
                    WriteInt32LE(buf, 0, stringTable.IndexOf(fd.Name));
                    ms.Write(buf, 0, 4);
                    // typeNameIdx
                    WriteInt32LE(buf, 0, stringTable.IndexOf(fd.TypeName));
                    ms.Write(buf, 0, 4);
                    // packerClassNameIdx (-1 if null/empty)
                    int packerIdx = string.IsNullOrEmpty(fd.PackerClassName) ? -1 : stringTable.IndexOf(fd.PackerClassName);
                    WriteInt32LE(buf, 0, packerIdx);
                    ms.Write(buf, 0, 4);
                    // packerFormatVersion
                    WriteInt32LE(buf, 0, fd.PackerFormatVersion);
                    ms.Write(buf, 0, 4);
                    // byteOffset
                    WriteInt32LE(buf, 0, fd.ByteOffset);
                    ms.Write(buf, 0, 4);
                    // byteSize
                    WriteInt32LE(buf, 0, fd.ByteSize);
                    ms.Write(buf, 0, 4);
                    // flags
                    byte flags = 0;
                    if (fd.IsFixedSize) flags |= 0x01;
                    if (fd.IsValueType) flags |= 0x02;
                    if (fd.IsNullable) flags |= 0x04;
                    if (fd.IsCritical) flags |= 0x08;
                    ms.WriteByte(flags);
                }
            }
            return ms.ToArray();
        }

        #endregion

        #region Helpers

        private static void WriteInt32LE(byte[] buf, int offset, int value)
        {
            buf[offset] = (byte)value;
            buf[offset + 1] = (byte)(value >> 8);
            buf[offset + 2] = (byte)(value >> 16);
            buf[offset + 3] = (byte)(value >> 24);
        }

        #endregion
    }
}
