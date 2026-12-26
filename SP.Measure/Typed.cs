using SmartPackager;
using SP.Benchmarks;
using static SmartPackager.Generated.SP_MeasurePacks;
using static SP.Measurement.Timing;

namespace SP.Measurement;

// Same one-Action-per-operation loop as Run<T>. Keep the generated property
// type at each call site. A generic WireCodec<T> helper would erase it.
internal static class Typed
{
    internal static void Run(int number, Vec3B vector, PlayerData player, WorldChunk chunk)
    {
        int size = 0, written = 0;
        byte[] created = null!;

        {
            var codec = Number;
            var source = codec.Pack(number);
            var buffer = new byte[source.Length];
            int decoded = default!;
            Sample("Int32", "size-typed", source.Length, () => size = codec.Size(number));
            Sample("Int32", "pack-buffer-typed", source.Length, () => written = codec.Pack(number, buffer));
            Sample("Int32", "pack-new-typed", source.Length, () => created = codec.Pack(number));
            Sample("Int32", "read-typed", source.Length, () => decoded = codec.Unpack(source));
            Check(codec, source, buffer, decoded);
        }
        {
            var codec = Vector;
            var source = codec.Pack(vector);
            var buffer = new byte[source.Length];
            Vec3B decoded = default!;
            Sample("Vec3B", "size-typed", source.Length, () => size = codec.Size(vector));
            Sample("Vec3B", "pack-buffer-typed", source.Length, () => written = codec.Pack(vector, buffer));
            Sample("Vec3B", "pack-new-typed", source.Length, () => created = codec.Pack(vector));
            Sample("Vec3B", "read-typed", source.Length, () => decoded = codec.Unpack(source));
            Check(codec, source, buffer, decoded);
        }
        {
            var codec = Player;
            var source = codec.Pack(player);
            var buffer = new byte[source.Length];
            PlayerData decoded = default!;
            Sample("PlayerData", "size-typed", source.Length, () => size = codec.Size(player));
            Sample("PlayerData", "pack-buffer-typed", source.Length, () => written = codec.Pack(player, buffer));
            Sample("PlayerData", "pack-new-typed", source.Length, () => created = codec.Pack(player));
            Sample("PlayerData", "read-typed", source.Length, () => decoded = codec.Unpack(source));
            Check(codec, source, buffer, decoded);
        }
        {
            var codec = Chunk;
            var source = codec.Pack(chunk);
            var buffer = new byte[source.Length];
            WorldChunk decoded = default!;
            Sample("WorldChunk", "size-typed", source.Length, () => size = codec.Size(chunk));
            Sample("WorldChunk", "pack-buffer-typed", source.Length, () => written = codec.Pack(chunk, buffer));
            Sample("WorldChunk", "pack-new-typed", source.Length, () => created = codec.Pack(chunk));
            Sample("WorldChunk", "read-typed", source.Length, () => decoded = codec.Unpack(source));
            Check(codec, source, buffer, decoded);
        }

        void Check<T>(WireCodec<T> codec, byte[] source, byte[] buffer, T decoded)
        {
            if (size != source.Length || written != source.Length || !source.AsSpan().SequenceEqual(buffer) ||
                !source.AsSpan().SequenceEqual(created) || !source.AsSpan().SequenceEqual(codec.Pack(decoded)))
                throw new InvalidDataException($"Typed codec mismatch for {typeof(T).Name}");
        }
    }
}
