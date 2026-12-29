using System.Buffers;
using System.Buffers.Binary;
using System.IO.Pipelines;

namespace SmartPackager;

/// <summary>Raw messages and length-prefixed frames. A frame is a signed little-endian
/// Int32 byte count followed by exactly one ordinary Pack payload. The stream stays open.</summary>
public static class WireFrames
{
    public const int DefaultMaxFrameBytes = 64 << 20;
    private const int Header = sizeof(int);

    private static int Length<T>(WireCodec<T> codec, long count, int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(limit);
        if (count < 0 || count > limit || count > Array.MaxLength - Header ||
            codec.FixedSize >= 0 && count != codec.FixedSize)
            throw new InvalidDataException("Invalid or oversized message length.");
        return (int)count;
    }

    private static void CheckReader<T>(WireCodec<T> codec, int limit, long budget)
    {
        if (codec.Lifetime != PayloadLifetime.Independent)
            throw new NotSupportedException("Buffered input requires an independent payload lifetime.");
        ArgumentOutOfRangeException.ThrowIfNegative(limit);
        ArgumentOutOfRangeException.ThrowIfNegative(budget);
    }

    private static void Seek(Stream stream, long? offset)
    {
        if (offset is not long position) return;
        ArgumentOutOfRangeException.ThrowIfNegative(position);
        if (!stream.CanSeek) throw new NotSupportedException("Offset requires a seekable stream.");
        stream.Seek(position, SeekOrigin.Begin);
    }

    private static void Encode<T>(WireCodec<T> codec, T value, Span<byte> destination, bool framed)
    {
        if (framed)
        {
            BinaryPrimitives.WriteInt32LittleEndian(destination, destination.Length - Header);
            destination = destination[Header..];
        }
        if (codec.Pack(value, destination) != destination.Length)
            throw new InvalidDataException("Size changed during serialization.");
    }

    private static int Write<T>(WireCodec<T> codec, IBufferWriter<byte> writer, T value, int limit, bool framed)
    {
        int count = Length(codec, codec.Size(value), limit) + (framed ? Header : 0);
        Encode(codec, value, writer.GetSpan(count)[..count], framed);
        writer.Advance(count);
        return count;
    }

    public static int Pack<T>(this WireCodec<T> codec, T value, IBufferWriter<byte> writer,
        int maxMessageBytes = DefaultMaxFrameBytes) => Write(codec, writer, value, maxMessageBytes, false);

    public static int WriteFrame<T>(this WireCodec<T> codec, IBufferWriter<byte> writer, T value,
        int maxFrameBytes = DefaultMaxFrameBytes) => Write(codec, writer, value, maxFrameBytes, true);

    public static T Unpack<T>(this WireCodec<T> codec, in ReadOnlySequence<byte> message,
        long maxCollectionBytes = WireReader.DefaultCollectionBytes, int maxMessageBytes = DefaultMaxFrameBytes)
    {
        CheckReader(codec, maxMessageBytes, maxCollectionBytes);
        int size = Length(codec, message.Length, maxMessageBytes);
        if (message.IsSingleSegment) return codec.Unpack(message.FirstSpan, maxCollectionBytes);
        byte[] buffer = ArrayPool<byte>.Shared.Rent(size);
        try
        {
            var bytes = buffer.AsSpan(0, size);
            message.CopyTo(bytes);
            return codec.Unpack(bytes, maxCollectionBytes);
        }
        finally { ArrayPool<byte>.Shared.Return(buffer, clearArray: true); }
    }

    /// <summary>Consumes exactly one frame on success. An incomplete frame returns false.
    /// Invalid input throws. Both failure paths leave the sequence untouched.</summary>
    public static bool TryReadFrame<T>(this WireCodec<T> codec, ref ReadOnlySequence<byte> input, out T value,
        int maxFrameBytes = DefaultMaxFrameBytes, long maxCollectionBytes = WireReader.DefaultCollectionBytes)
    {
        CheckReader(codec, maxFrameBytes, maxCollectionBytes);
        value = default!;
        var cursor = new SequenceReader<byte>(input);
        if (!cursor.TryReadLittleEndian(out int size)) return false;
        Length(codec, size, maxFrameBytes);
        if (cursor.Remaining < size) return false;
        var payload = input.Slice(cursor.Position, size);
        value = codec.Unpack(payload, maxCollectionBytes, maxFrameBytes);
        input = input.Slice(payload.End);
        return true;
    }

    /// <summary>Raw record at a 64-bit offset. Store the returned size in the file index.</summary>
    public static int Pack<T>(this WireCodec<T> codec, Stream stream, long offset, T value,
        int maxMessageBytes = DefaultMaxFrameBytes) => Write(codec, stream, offset, value, maxMessageBytes, false);

    public static T Unpack<T>(this WireCodec<T> codec, Stream stream, long offset, int messageBytes,
        long maxCollectionBytes = WireReader.DefaultCollectionBytes, int maxMessageBytes = DefaultMaxFrameBytes)
    {
        CheckReader(codec, maxMessageBytes, maxCollectionBytes);
        int size = Length(codec, messageBytes, maxMessageBytes);
        Seek(stream, offset);
        return Read(codec, stream, size, maxCollectionBytes);
    }

    public static int WriteFrame<T>(this WireCodec<T> codec, Stream stream, T value,
        long? offset = null, int maxFrameBytes = DefaultMaxFrameBytes) =>
        Write(codec, stream, offset, value, maxFrameBytes, true);

    private static int Write<T>(WireCodec<T> codec, Stream stream, long? offset, T value, int limit, bool framed)
    {
        int count = Length(codec, codec.Size(value), limit) + (framed ? Header : 0);
        byte[] buffer = ArrayPool<byte>.Shared.Rent(count);
        try
        {
            var bytes = buffer.AsSpan(0, count);
            Encode(codec, value, bytes, framed);
            Seek(stream, offset);
            stream.Write(bytes);
            return count;
        }
        finally { ArrayPool<byte>.Shared.Return(buffer, clearArray: true); }
    }

    public static T ReadFrame<T>(this WireCodec<T> codec, Stream stream, long? offset = null,
        int maxFrameBytes = DefaultMaxFrameBytes, long maxCollectionBytes = WireReader.DefaultCollectionBytes)
    {
        CheckReader(codec, maxFrameBytes, maxCollectionBytes);
        Seek(stream, offset);
        Span<byte> header = stackalloc byte[Header];
        stream.ReadExactly(header);
        int size = Length(codec, BinaryPrimitives.ReadInt32LittleEndian(header), maxFrameBytes);
        return Read(codec, stream, size, maxCollectionBytes);
    }

    private static T Read<T>(WireCodec<T> codec, Stream stream, int size, long budget)
    {
        byte[] buffer = ArrayPool<byte>.Shared.Rent(size);
        try
        {
            var bytes = buffer.AsSpan(0, size);
            stream.ReadExactly(bytes);
            return codec.Unpack(bytes, budget);
        }
        finally { ArrayPool<byte>.Shared.Return(buffer, clearArray: true); }
    }

    public static async ValueTask<int> WriteFrameAsync<T>(this WireCodec<T> codec, Stream stream, T value,
        long? offset = null, int maxFrameBytes = DefaultMaxFrameBytes, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        int count = Length(codec, codec.Size(value), maxFrameBytes) + Header;
        byte[] buffer = ArrayPool<byte>.Shared.Rent(count);
        try
        {
            Encode(codec, value, buffer.AsSpan(0, count), true);
            Seek(stream, offset);
            await stream.WriteAsync(buffer.AsMemory(0, count), cancellationToken).ConfigureAwait(false);
            return count;
        }
        finally { ArrayPool<byte>.Shared.Return(buffer, clearArray: true); }
    }

    public static async ValueTask<T> ReadFrameAsync<T>(this WireCodec<T> codec, Stream stream, long? offset = null,
        int maxFrameBytes = DefaultMaxFrameBytes, long maxCollectionBytes = WireReader.DefaultCollectionBytes,
        CancellationToken cancellationToken = default)
    {
        CheckReader(codec, maxFrameBytes, maxCollectionBytes);
        cancellationToken.ThrowIfCancellationRequested();
        Seek(stream, offset);
        var header = new byte[Header];
        await stream.ReadExactlyAsync(header, cancellationToken).ConfigureAwait(false);
        int size = Length(codec, BinaryPrimitives.ReadInt32LittleEndian(header), maxFrameBytes);
        byte[] buffer = ArrayPool<byte>.Shared.Rent(size);
        try
        {
            await stream.ReadExactlyAsync(buffer.AsMemory(0, size), cancellationToken).ConfigureAwait(false);
            return codec.Unpack(buffer.AsSpan(0, size), maxCollectionBytes);
        }
        finally { ArrayPool<byte>.Shared.Return(buffer, clearArray: true); }
    }

    // Consume partial frames as data arrives. Waiting for an entire frame in the pipe
    // can deadlock a producer when the frame exceeds PauseWriterThreshold.
    public static ValueTask<T> ReadFrameAsync<T>(this WireCodec<T> codec, PipeReader reader,
        int maxFrameBytes = DefaultMaxFrameBytes, long maxCollectionBytes = WireReader.DefaultCollectionBytes,
        CancellationToken cancellationToken = default) =>
        codec.ReadFrameAsync(reader.AsStream(leaveOpen: true), null, maxFrameBytes, maxCollectionBytes, cancellationToken);

    public static async ValueTask<int> WriteFrameAsync<T>(this WireCodec<T> codec, PipeWriter writer, T value,
        int maxFrameBytes = DefaultMaxFrameBytes, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        int count = codec.WriteFrame(writer, value, maxFrameBytes);
        var flush = await writer.FlushAsync(cancellationToken).ConfigureAwait(false);
        if (flush.IsCanceled) throw new OperationCanceledException(cancellationToken);
        if (flush.IsCompleted) throw new EndOfStreamException("The pipe reader has completed.");
        return count;
    }
}
