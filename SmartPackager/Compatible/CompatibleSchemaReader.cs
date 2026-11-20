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
            using var stream = new MemoryStream(data, false);
            return Read(stream, offset);
        }

        /// <summary>
        /// Читает метаданные из потока.
        /// </summary>
        public static ReadResult Read(Stream stream, long baseOffset)
        {
            stream.Position = baseOffset;
            byte[] magic = new byte[4];
            ReadExactly(stream, magic);
            int signature = ReadInt32LE(magic, 0);
            if (signature != ExpectedSignature)
                throw new FormatException($"Invalid signature: 0x{signature:X8}.");

            byte[] header = new byte[12];
            ReadExactly(stream, header);
            int formatVersion = ReadInt32LE(header, 0);
            int stringTableOffset = ReadInt32LE(header, 4);
            int payloadOffset = ReadInt32LE(header, 8);

            if (stringTableOffset < 16 || payloadOffset < stringTableOffset ||
                payloadOffset > stream.Length - baseOffset)
                throw new FormatException("Invalid compatible schema offsets");
            long end = baseOffset + payloadOffset;
            // Читаем StringTable
            stream.Position = baseOffset + stringTableOffset;
            var stringTable = ReadStringTable(stream, end);

            // Читаем TypeDefs (поток уже на нужной позиции после StringTable)
            var schema = ReadTypeDefs(stream, stringTable, end);

            if (stream.Position > end) throw new FormatException("Schema overlaps payload");
            return new ReadResult(formatVersion, payloadOffset, schema);
        }

        #region StringTable

        private static string[] ReadStringTable(Stream stream, long end)
        {
            byte[] buf4 = new byte[4];
            ReadExactly(stream, buf4);
            int count = ReadInt32LE(buf4, 0);
            ValidateCount(count, end - stream.Position, 4);
            var strings = new string[count];
            for (int i = 0; i < count; i++)
            {
                ReadExactly(stream, buf4);
                int byteLen = ReadInt32LE(buf4, 0);
                ValidateCount(byteLen, end - stream.Position, 1);
                byte[] utf8 = new byte[byteLen];
                ReadExactly(stream, utf8);
                strings[i] = Encoding.UTF8.GetString(utf8);
            }
            return strings;
        }

        #endregion

        #region TypeDefs

        private static TypeDefinition[] ReadTypeDefs(Stream stream, string[] stringTable, long end)
        {
            byte[] buf4 = new byte[4];
            ReadExactly(stream, buf4);
            int count = ReadInt32LE(buf4, 0);

            ValidateCount(count, end - stream.Position, 21);
            var types = new TypeDefinition[count];
            for (int i = 0; i < count; i++)
            {
                ReadExactly(stream, buf4);
                int nameIdx = ReadInt32LE(buf4, 0);
                ReadExactly(stream, buf4);
                int structureVersion = ReadInt32LE(buf4, 0);
                ReadExactly(stream, buf4);
                int fieldCount = ReadInt32LE(buf4, 0);

                int isRefByte = stream.ReadByte();
                if (isRefByte < 0) throw new EndOfStreamException();
                bool isRefType = isRefByte == 1;

                ReadExactly(stream, buf4);
                int payloadOffset = ReadInt32LE(buf4, 0);
                ReadExactly(stream, buf4);
                int totalSize = ReadInt32LE(buf4, 0);

                ValidateCount(fieldCount, end - stream.Position, 25);
                var fields = new FieldDefinition[fieldCount];
                for (int j = 0; j < fieldCount; j++)
                {
                    ReadExactly(stream, buf4); int fNameIdx = ReadInt32LE(buf4, 0);
                    ReadExactly(stream, buf4); int fTypeIdx = ReadInt32LE(buf4, 0);
                    ReadExactly(stream, buf4); int fPackerIdx = ReadInt32LE(buf4, 0);
                    ReadExactly(stream, buf4); int fPackerVer = ReadInt32LE(buf4, 0);
                    ReadExactly(stream, buf4); int fOffset = ReadInt32LE(buf4, 0);
                    ReadExactly(stream, buf4); int fSize = ReadInt32LE(buf4, 0);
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

        private static void ValidateCount(int count, long available, int elementSize)
        {
            if (count < 0 || (long)count * elementSize > available)
                throw new FormatException("Invalid compatible schema length");
        }

        internal static void ReadExactly(Stream stream, byte[] buffer)
        {
            int offset = 0;
            while (offset < buffer.Length)
            {
                int n = stream.Read(buffer, offset, buffer.Length - offset);
                if (n == 0) throw new EndOfStreamException();
                offset += n;
            }
        }

        private static int ReadInt32LE(byte[] buf, int offset) =>
            buf[offset] | (buf[offset + 1] << 8) | (buf[offset + 2] << 16) | (buf[offset + 3] << 24);

        #endregion
    }
}
