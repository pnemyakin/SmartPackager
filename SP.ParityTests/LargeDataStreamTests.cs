namespace SP.ParityTests;

[TestClass]
public class LargeDataStreamTests
{
    public class IndexedBlob
    {
        public long    Index;
        public byte[]? Data;
    }

    private const int ChunkDataBytes = 10_000_000;
    private const int ChunkCount     = 220;

    private static IndexedBlob CreateBlob(int index)
    {
        var data = new byte[ChunkDataBytes];

        for (int i = 0; i < data.Length; i++)
            data[i] = (byte)((index * 31 + i) & 0xFF);
        return new IndexedBlob { Index = index, Data = data };
    }

    private static void AssertBlobMatches(IndexedBlob blob, int expectedIndex)
    {
        Assert.AreEqual((long)expectedIndex, blob.Index,
            $"Chunk {expectedIndex}: Index mismatch");
        Assert.IsNotNull(blob.Data,
            $"Chunk {expectedIndex}: Data is null");
        Assert.AreEqual(ChunkDataBytes, blob.Data!.Length,
            $"Chunk {expectedIndex}: Data length mismatch");

        var span = blob.Data.AsSpan();
        for (int i = 0; i < span.Length; i++)
        {
            byte expected = (byte)((expectedIndex * 31 + i) & 0xFF);
            if (span[i] != expected)
            {
                Assert.Fail(
                    $"Chunk {expectedIndex}: Data mismatch at offset {i} " +
                    $"(expected 0x{expected:X2}, got 0x{span[i]:X2})");
            }
        }
    }

    [TestMethod]
    [TestCategory("LargeData")]
    public void Stream_File_LargerThan2GiB_RoundTrip()
    {
        var packer = ForIndexedBlob;

        var offsets = new long[ChunkCount + 1];

        string tempFile = Path.GetTempFileName();
        try
        {
            long currentOffset = 0;

            using (var fs = new FileStream(tempFile, FileMode.Create,
                       FileAccess.ReadWrite, FileShare.None, bufferSize: 65536))
            {
                for (int i = 0; i < ChunkCount; i++)
                {
                    offsets[i] = currentOffset;

                    IndexedBlob blob  = CreateBlob(i);
                    int         size  = packer.Size(blob);

                    packer.Pack(fs, currentOffset, blob);

                    Assert.AreEqual(currentOffset + size, fs.Position,
                        $"Chunk {i}: Stream.Position mismatch after Pack");

                    currentOffset += size;
                }

                offsets[ChunkCount] = currentOffset;
                long totalSize = fs.Length;
                Assert.IsTrue(totalSize > 2_147_483_648L,
                    $"Total file size is {totalSize} bytes – " +
                    $"expected > 2 GiB (2 147 483 648). " +
                    $"Increase ChunkCount or ChunkDataBytes.");
            }

            using (var fs = new FileStream(tempFile, FileMode.Open,
                       FileAccess.Read, FileShare.Read, bufferSize: 65536))
            {
                for (int i = 0; i < ChunkCount; i++)
                {
                    int length = checked((int)(offsets[i + 1] - offsets[i]));
                    var result = packer.Unpack(fs, offsets[i], length);
                    AssertBlobMatches(result, i);
                }
            }
        }
        finally
        {
            File.Delete(tempFile);
        }
    }
}
