namespace SP.Tests.Tests;

[TestClass]
public class LargeDataStreamTests
{
    // ── Test data class ──────────────────────────────────────────────────────
    public class IndexedBlob
    {
        public long    Index;
        public byte[]? Data;
    }

    // 10 MB per chunk – small enough to stay in memory, large enough to hit >2 GB total quickly.
    private const int ChunkDataBytes = 10_000_000;                     // 10 MB
    private const int ChunkCount     = 220;                            // 220 × ~10 MB ≈ 2.2 GB

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static IndexedBlob CreateBlob(int index)
    {
        var data = new byte[ChunkDataBytes];
        // Deterministic pattern depending on index so we can verify later.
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

        // Compare byte-by-byte via Span – vectorised, fast.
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

    // ── The actual test ──────────────────────────────────────────────────────

    /// <summary>
    /// Packs ≥ 2 GiB of data sequentially into a FileStream via the Stream-based
    /// API, then reads every chunk back and verifies its content byte‑for‑byte.
    /// </summary>
    [TestMethod]
    [TestCategory("LargeData")]
    public void Stream_File_LargerThan2GiB_RoundTrip()
    {
        var packer = Packager.Create<IndexedBlob>();

        // Record the offset of each packed blob so we can seek back later.
        var offsets  = new long[ChunkCount];

        string tempFile = Path.GetTempFileName();
        try
        {
            // ── Phase 1 : Pack ───────────────────────────────────────────
            long currentOffset = 0;

            using (var fs = new FileStream(tempFile, FileMode.Create,
                       FileAccess.ReadWrite, FileShare.None, bufferSize: 65536))
            {
                for (int i = 0; i < ChunkCount; i++)
                {
                    offsets[i] = currentOffset;

                    IndexedBlob blob  = CreateBlob(i);
                    int         size  = packer.CalcNeedSize(blob);   // per-blob size fits in int

                    packer.PackUP(fs, currentOffset, blob);

                    // Sanity: the stream advanced exactly by the calculated size.
                    Assert.AreEqual(currentOffset + size, fs.Position,
                        $"Chunk {i}: Stream.Position mismatch after PackUP");

                    currentOffset += size;
                }

                long totalSize = fs.Length;
                Assert.IsTrue(totalSize > 2_147_483_648L,              // 2 GiB
                    $"Total file size is {totalSize} bytes – " +
                    $"expected > 2 GiB (2 147 483 648). " +
                    $"Increase ChunkCount or ChunkDataBytes.");
            }

            // ── Phase 2 : Unpack & verify ───────────────────────────────
            using (var fs = new FileStream(tempFile, FileMode.Open,
                       FileAccess.Read, FileShare.Read, bufferSize: 65536))
            {
                for (int i = 0; i < ChunkCount; i++)
                {
                    packer.UnPack(fs, offsets[i], out IndexedBlob result);
                    AssertBlobMatches(result, i);
                }
            }
        }
        finally
        {
            try { File.Delete(tempFile); } catch { /* best effort */ }
        }
    }
}
