using System.Buffers;
using System.IO.Pipelines;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SmartPackager;
using static SmartPackager.Generated.SP_WireTestsPacks;

[assembly: PackRoot(typeof(int), "IntCodec")]

namespace SP.WireTests;

[TestClass]
public sealed class FrameTests
{
    [TestMethod]
    public void RawStreamOffsetsAndBoundary()
    {
        using var stream = new MemoryStream(new byte[64]);
        Assert.AreEqual(4, IntCodec.Pack(stream, 0, 567));
        IntCodec.Pack(stream, 8, 999);
        Assert.AreEqual(12L, stream.Position);
        stream.Position = 41;
        Assert.AreEqual(567, IntCodec.Unpack(stream, 0, 4));
        Assert.AreEqual(999, IntCodec.Unpack(stream, 8, 4));
        for (int i = 0; i < 5; i++) IntCodec.Pack(stream, i * 4, i * 10);
        for (int i = 4; i >= 0; i--) Assert.AreEqual(i * 10, IntCodec.Unpack(stream, i * 4, 4));
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => IntCodec.Pack(stream, -1, 0));
        Assert.ThrowsException<InvalidDataException>(() => IntCodec.Unpack(stream, 0, 5));
    }

    [TestMethod]
    public void StringNullAndArray()
    {
        using var s = new MemoryStream();
        int a = Utf8.Pack(s, 0, "StreamTest😀"), b = Utf8.Pack(s, a, null!);
        int c = ItemsCodec.Pack(s, a + b, [1, 2, 3]);
        Assert.AreEqual("StreamTest😀", Utf8.Unpack(s, 0, a));
        Assert.IsNull(Utf8.Unpack(s, a, b));
        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, ItemsCodec.Unpack(s, a + b, c));
        Assert.ThrowsException<CollectionLimitException>(() => ItemsCodec.Unpack(s, a + b, c, 11));
        Assert.ThrowsException<InvalidDataException>(() => Utf8.Unpack(s, 0, a + b));
    }

    [TestMethod]
    public void GroupKeepsEveryArgumentAndFramePosition()
    {
        using var s = new MemoryStream();
        int first = PairMessage.WriteFrame(s, (42,"multi"));
        Assert.AreEqual(PairMessage.Size(42, "multi") + 4, first);
        int second = PairMessage.WriteFrame(s, (7,"two"));
        Assert.AreEqual(first + second, s.Length);
        Assert.AreEqual((42,"multi"), PairMessage.ReadFrame(s, 0));
        Assert.AreEqual((7,"two"), PairMessage.ReadFrame(s));
        Assert.ThrowsException<EndOfStreamException>(() => PairMessage.ReadFrame(s));
        Assert.AreEqual((7,"two"), PairMessage.ReadFrame(s, first));
        CollectionAssert.AreEqual(PairMessage.Pack(42,"multi"), s.ToArray()[4..first]);
    }

    // Only the window around the 2 GiB boundary needs real storage.
    private sealed class Window() : MemoryStream(256)
    {
        internal const long Start = (long)int.MaxValue - 7;
        public override long Seek(long offset, SeekOrigin origin) =>
            Start + base.Seek(origin == SeekOrigin.Begin ? offset - Start : offset, origin);
        public override long Position { get => Start + base.Position; set => base.Position = value - Start; }
        public override long Length => Start + base.Length;
    }

    [TestMethod]
    public async Task RecordsAcrossTwoGiB()
    {
        using var s = new Window();
        int first = ItemsCodec.WriteFrame(s, [1, 2, 3], Window.Start);
        long offset = Window.Start + first;
        Assert.IsTrue(offset > int.MaxValue);
        Assert.AreEqual(offset, s.Position);
        int second = await Utf8.WriteFrameAsync(s, "past", offset);
        Assert.AreEqual(offset + second, s.Length);
        IntCodec.Pack(s, offset + second, 42);
        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, await ItemsCodec.ReadFrameAsync(s, Window.Start));
        Assert.AreEqual("past", await Utf8.ReadFrameAsync(s, offset));
        Assert.AreEqual(42, IntCodec.Unpack(s, offset + second, 4));
    }

    private sealed class OneByteStream : MemoryStream
    {
        public override bool CanSeek => false;
        public override int Read(Span<byte> buffer) => base.Read(buffer[..Math.Min(1, buffer.Length)]);
        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(Read(buffer.Span));
        public void Rewind() => base.Position = 0;
    }

    [TestMethod]
    public async Task NonSeekableShortReads()
    {
        using var s = new OneByteStream();
        Utf8.WriteFrame(s, "one");
        await Utf8.WriteFrameAsync(s, "два");
        s.Rewind();
        Assert.AreEqual("one", Utf8.ReadFrame(s));
        Assert.AreEqual("два", await Utf8.ReadFrameAsync(s));
        Assert.ThrowsException<NotSupportedException>(() => Utf8.ReadFrame(s, offset: 0));
        Assert.ThrowsException<NotSupportedException>(() => Utf8.Pack(s, 0L, "x"));
    }

    [TestMethod]
    public async Task FrameLimitsBeforePayloadAndCancellation()
    {
        using var s = new MemoryStream();
        Assert.ThrowsException<InvalidDataException>(() => Utf8.WriteFrame(s, "abc", maxFrameBytes: 4));
        Assert.AreEqual(0, s.Length);
        ItemsCodec.WriteFrame(s, [1, 2]);
        Assert.ThrowsException<InvalidDataException>(() => ItemsCodec.ReadFrame(s, 0, 4));
        Assert.AreEqual(4L, s.Position);
        Assert.ThrowsException<CollectionLimitException>(() => ItemsCodec.ReadFrame(s, 0, maxCollectionBytes: 7));
        await Assert.ThrowsExceptionAsync<InvalidDataException>(async () => await Bool.ReadFrameAsync(s, 0));
        var cancel = new CancellationToken(true);
        await Assert.ThrowsExceptionAsync<OperationCanceledException>(async () => await Bool.ReadFrameAsync(s, 0, cancellationToken: cancel));
        await Assert.ThrowsExceptionAsync<OperationCanceledException>(async () => await Bool.WriteFrameAsync(s, true, 0, cancellationToken: cancel));
        Assert.AreEqual(4L, s.Position);
        Assert.ThrowsException<NotSupportedException>(() => Variable.ReadFrame(s, 0));
    }

    [TestMethod]
    public async Task TruncatedAndNegativeLength()
    {
        foreach (var bytes in new byte[][] { [], [1, 0, 0], [1, 0, 0, 0] })
        {
            using var s = new MemoryStream(bytes);
            Assert.ThrowsException<EndOfStreamException>(() => Bool.ReadFrame(s));
            await Assert.ThrowsExceptionAsync<EndOfStreamException>(async () => await Bool.ReadFrameAsync(s, 0));
        }
        Assert.ThrowsException<InvalidDataException>(() => Utf8.ReadFrame(new MemoryStream([255,255,255,255])));
    }

    private sealed class Segment(ReadOnlyMemory<byte> data, long index) : ReadOnlySequenceSegment<byte>
    {
        public Segment Init() { Memory = data; RunningIndex = index; return this; }
        public Segment Append(Segment next) { Next = next; return next; }
    }

    private static ReadOnlySequence<byte> Split(ReadOnlyMemory<byte> data)
    {
        var first = new Segment(default, 0).Init();
        var last = first;
        for (int i = 0; i < data.Length; ++i) last = last.Append(new Segment(data.Slice(i, 1), i).Init());
        return new(first, 0, last, last.Memory.Length);
    }

    [TestMethod]
    public void RawSequenceMatchesSpanAndWriter()
    {
        var output = new ArrayBufferWriter<byte>();
        int size = Utf8.Pack("текст", output);
        Assert.AreEqual(size, output.WrittenCount);
        CollectionAssert.AreEqual(Utf8.Pack("текст"), output.WrittenSpan.ToArray());
        Assert.AreEqual("текст", Utf8.Unpack(new ReadOnlySequence<byte>(output.WrittenMemory)));
        Assert.AreEqual("текст", Utf8.Unpack(Split(output.WrittenMemory)));
        Assert.ThrowsException<InvalidDataException>(() => Utf8.Unpack(Split(output.WrittenMemory), maxMessageBytes: size - 1));
        Assert.ThrowsException<InvalidDataException>(() => Utf8.Pack("text", output, 3));
        Assert.AreEqual(size, output.WrittenCount);
    }

    [TestMethod]
    public void FragmentedFramesConsumeOnlyOnSuccess()
    {
        var writer = new ArrayBufferWriter<byte>();
        int n = Utf8.WriteFrame(writer, "first");
        Utf8.WriteFrame(writer, "second");
        var input = Split(writer.WrittenMemory);
        for (int i = 0; i < n; ++i)
        {
            var partial = input.Slice(0, i);
            Assert.IsFalse(Utf8.TryReadFrame(ref partial, out _));
            Assert.AreEqual(i, partial.Length);
        }
        Assert.ThrowsException<InvalidDataException>(() => Utf8.TryReadFrame(ref input, out _, 1));
        Assert.AreEqual(writer.WrittenCount, input.Length);
        Assert.IsTrue(Utf8.TryReadFrame(ref input, out var first));
        Assert.AreEqual("first", first);
        Assert.IsTrue(Utf8.TryReadFrame(ref input, out var second));
        Assert.AreEqual("second", second);
        Assert.IsTrue(input.IsEmpty);
        var invalid = Split(new byte[] { 1, 0, 0, 0, 2 });
        Assert.ThrowsException<InvalidDataException>(() => Bool.TryReadFrame(ref invalid, out _));
        Assert.AreEqual(5, invalid.Length);
    }

    [TestMethod]
    public async Task PipeConsumesIncrementallyUnderBackPressure()
    {
        var pipe = new Pipe(new PipeOptions(pauseWriterThreshold: 16, resumeWriterThreshold: 8));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var token = timeout.Token;
        string text = new('a', 8192);
        var writer = new ArrayBufferWriter<byte>();
        Utf8.WriteFrame(writer, text);
        var read = Utf8.ReadFrameAsync(pipe.Reader, cancellationToken: token);
        var bytes = writer.WrittenMemory;
        while (!bytes.IsEmpty)
        {
            int length = Math.Min(37, bytes.Length);
            await pipe.Writer.WriteAsync(bytes[..length], token);
            bytes = bytes[length..];
        }
        Assert.AreEqual(text, await read);
        var next = Utf8.ReadFrameAsync(pipe.Reader, cancellationToken: token);
        await Utf8.WriteFrameAsync(pipe.Writer, text, cancellationToken: token);
        Assert.AreEqual(text, await next);
        await pipe.Writer.CompleteAsync();
        await pipe.Reader.CompleteAsync();
    }
}
