using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SmartPackager.Compatible
{
    /// <summary>
    /// Читает заголовок + StringTable + TypeDefs из бинарного потока.
    /// </summary>
    internal static class CompatibleSchemaReader
    {
        private const int ExpectedSignature = 0x434D5053; // "SPMC"

        public sealed class ReadResult
        {
            public int FormatVersion { get; }
            public int PayloadOffset { get; }
            public TypeDefinition[] Schema { get; }

            public ReadResult(int formatVersion, int payloadOffset, TypeDefinition[] schema)
            {
                FormatVersion = formatVersion;
                PayloadOffset = payloadOffset;
                Schema = schema;
            }
        }

        /// <summary>
        /// Читает метаданные из массива байт начиная с offset.
        /// Не читает Payload.
        /// </summary>
        public static ReadResult Read(byte[] data, int offset)
        {
            int pos = offset;

            // Header
            int signature = ReadInt32LE(data, pos); pos += 4;
            if (signature != ExpectedSignature)
                throw new FormatException($"Invalid signature: 0x{signature:X8}. Expected 'SPMC' (0x{ExpectedSignature:X8}).");

            int formatVersion = ReadInt32LE(data, pos); pos += 4;
            int stringTableOffset = ReadInt32LE(data, pos); pos += 4;
            int payloadOffset = ReadInt32LE(data, pos); pos += 4;

            // StringTable
            pos = offset + stringTableOffset;
            var stringTable = ReadStringTable(data, ref pos);

            // TypeDefs (pos теперь указывает на начало TypeDefs после StringTable)
            var schema = ReadTypeDefs(data, ref pos, stringTable);

            return new ReadResult(formatVersion, payloadOffset, schema);
        }

        /// <summary>
        /// Читает метаданные из потока.
        /// </summary>
        public static ReadResult Read(Stream stream, long baseOffset)
        {
            byte[] header = new byte[16];
            if (stream.Read(header, 0, 16) != 16)
                throw new EndOfStreamException("Failed to read header.");

            int signature = ReadInt32LE(header, 0);
            if (signature != ExpectedSignature)
                throw new FormatException($"Invalid signature: 0x{signature:X8}.");

            int formatVersion = ReadInt32LE(header, 4);
            int stringTableOffset = ReadInt32LE(header, 8);
            int payloadOffset = ReadInt32LE(header, 12);

            // Читаем StringTable
            stream.Position = baseOffset + stringTableOffset;
            var stringTable = ReadStringTable(stream);

            // Читаем TypeDefs (поток уже на нужной позиции после StringTable)
            var schema = ReadTypeDefs(stream, stringTable);

            return new ReadResult(formatVersion, payloadOffset, schema);
        }

        #region StringTable

        private static string[] ReadStringTable(byte[] data, ref int pos)
        {
            int count = ReadInt32LE(data, pos); pos += 4;
            var strings = new string[count];
            for (int i = 0; i < count; i++)
            {
                int byteLen = ReadInt32LE(data, pos); pos += 4;
                strings[i] = Encoding.UTF8.GetString(data, pos, byteLen);
                pos += byteLen;
            }
            return strings;
        }

        private static string[] ReadStringTable(Stream stream)
        {
            byte[] buf4 = new byte[4];
            stream.Read(buf4, 0, 4);
            int count = ReadInt32LE(buf4, 0);
            var strings = new string[count];
            for (int i = 0; i < count; i++)
            {
                stream.Read(buf4, 0, 4);
                int byteLen = ReadInt32LE(buf4, 0);
                byte[] utf8 = new byte[byteLen];
                stream.Read(utf8, 0, byteLen);
                strings[i] = Encoding.UTF8.GetString(utf8);
            }
            return strings;
        }

        #endregion

        #region TypeDefs

        private static TypeDefinition[] ReadTypeDefs(byte[] data, ref int pos, string[] stringTable)
        {
            int count = ReadInt32LE(data, pos); pos += 4;
            var types = new TypeDefinition[count];
            for (int i = 0; i < count; i++)
            {
                int nameIdx = ReadInt32LE(data, pos); pos += 4;
                int structureVersion = ReadInt32LE(data, pos); pos += 4;
                int fieldCount = ReadInt32LE(data, pos); pos += 4;
                bool isRefType = data[pos] == 1; pos += 1;
                int payloadOffset = ReadInt32LE(data, pos); pos += 4;
                int totalSize = ReadInt32LE(data, pos); pos += 4;

                var fields = new FieldDefinition[fieldCount];
                for (int j = 0; j < fieldCount; j++)
                {
                    int fNameIdx = ReadInt32LE(data, pos); pos += 4;
                    int fTypeIdx = ReadInt32LE(data, pos); pos += 4;
                    int fPackerIdx = ReadInt32LE(data, pos); pos += 4;
                    int fPackerVer = ReadInt32LE(data, pos); pos += 4;
                    int fOffset = ReadInt32LE(data, pos); pos += 4;
                    int fSize = ReadInt32LE(data, pos); pos += 4;
                    byte fFlags = data[pos]; pos += 1;

                    fields[j] = new FieldDefinition(
                        name: stringTable[fNameIdx],
                        typeName: stringTable[fTypeIdx],
                        packerClassName: fPackerIdx >= 0 ? stringTable[fPackerIdx] : null,
                        packerFormatVersion: fPackerVer,
                        byteOffset: fOffset,
                        byteSize: fSize,
                        isFixedSize: (fFlags & 0x01) != 0,
                        isValueType: (fFlags & 0x02) != 0,
                        isNullable: (fFlags & 0x04) != 0,
                        isCritical: (fFlags & 0x08) != 0
                    );
                }

                types[i] = new TypeDefinition(
                    typeName: stringTable[nameIdx],
                    structureVersion: structureVersion,
                    fields: fields,
                    payloadOffset: payloadOffset,
                    totalSize: totalSize,
                    isReferenceType: isRefType
                );
            }
            return types;
        }

        private static TypeDefinition[] ReadTypeDefs(Stream stream, string[] stringTable)
        {
            byte[] buf4 = new byte[4];
            stream.Read(buf4, 0, 4);
            int count = ReadInt32LE(buf4, 0);

            var types = new TypeDefinition[count];
            for (int i = 0; i < count; i++)
            {
                stream.Read(buf4, 0, 4);
                int nameIdx = ReadInt32LE(buf4, 0);
                stream.Read(buf4, 0, 4);
                int structureVersion = ReadInt32LE(buf4, 0);
                stream.Read(buf4, 0, 4);
                int fieldCount = ReadInt32LE(buf4, 0);

                int isRefByte = stream.ReadByte();
                if (isRefByte < 0) throw new EndOfStreamException();
                bool isRefType = isRefByte == 1;

                stream.Read(buf4, 0, 4);
                int payloadOffset = ReadInt32LE(buf4, 0);
                stream.Read(buf4, 0, 4);
                int totalSize = ReadInt32LE(buf4, 0);

                var fields = new FieldDefinition[fieldCount];
                for (int j = 0; j < fieldCount; j++)
                {
                    stream.Read(buf4, 0, 4); int fNameIdx = ReadInt32LE(buf4, 0);
                    stream.Read(buf4, 0, 4); int fTypeIdx = ReadInt32LE(buf4, 0);
                    stream.Read(buf4, 0, 4); int fPackerIdx = ReadInt32LE(buf4, 0);
                    stream.Read(buf4, 0, 4); int fPackerVer = ReadInt32LE(buf4, 0);
                    stream.Read(buf4, 0, 4); int fOffset = ReadInt32LE(buf4, 0);
                    stream.Read(buf4, 0, 4); int fSize = ReadInt32LE(buf4, 0);
                    int fFlagsByte = stream.ReadByte();
                    if (fFlagsByte < 0) throw new EndOfStreamException();
                    byte fFlags = (byte)fFlagsByte;

                    fields[j] = new FieldDefinition(
                        name: stringTable[fNameIdx],
                        typeName: stringTable[fTypeIdx],
                        packerClassName: fPackerIdx >= 0 ? stringTable[fPackerIdx] : null,
                        packerFormatVersion: fPackerVer,
                        byteOffset: fOffset,
                        byteSize: fSize,
                        isFixedSize: (fFlags & 0x01) != 0,
                        isValueType: (fFlags & 0x02) != 0,
                        isNullable: (fFlags & 0x04) != 0,
                        isCritical: (fFlags & 0x08) != 0
                    );
                }

                types[i] = new TypeDefinition(
                    typeName: stringTable[nameIdx],
                    structureVersion: structureVersion,
                    fields: fields,
                    payloadOffset: payloadOffset,
                    totalSize: totalSize,
                    isReferenceType: isRefType
                );
            }
            return types;
        }

        #endregion

        #region Helpers

        private static int ReadInt32LE(byte[] buf, int offset) =>
            buf[offset] | (buf[offset + 1] << 8) | (buf[offset + 2] << 16) | (buf[offset + 3] << 24);

        #endregion
    }
}
