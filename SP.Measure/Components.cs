using System.Runtime.InteropServices;
using SP.Benchmarks;
using static SP.Measurement.Timing;
#if !LEGACY
using SmartPackager;
using System.Text;
using static SmartPackager.Generated.SP_MeasurePacks;
#endif

namespace SP.Measurement;

// Independent controls. They reuse the measured data and are not additive estimates.
internal static class Components
{
    internal static void VectorParts(Vec3B vector)
    {
#if LEGACY
        byte[] source = SmartPackager.Packager.Create<Vec3B>().PackUP(vector);
#else
        byte[] source = Vector.Pack(vector);
#endif
        int size = source.Length;
        var buffer = new byte[size];
        byte[] created = null!;
        Sample("Vec3B", "new-only", size, () => created = new byte[size]);
        if (created.Length != size) throw new InvalidDataException();
        Sample("Vec3B", "copy-only", size, () => source.AsSpan().CopyTo(buffer));
        if (!buffer.AsSpan().SequenceEqual(source)) throw new InvalidDataException();
#if !LEGACY
        Sample("Vec3B", "allocate-uninitialized", size, () => created = GC.AllocateUninitializedArray<byte>(size));
        if (created.Length != size) throw new InvalidDataException();
        Sample("Vec3B", "check-output", size, () =>
        {
            var writer = new WireWriter(buffer);
            writer.Take(12);
            writer.AssertSize(size);
        });
        Sample("Vec3B", "check-block", size, () =>
        {
            if (buffer.Length < 12) throw new InvalidDataException();
        });
        var codec = Vector;
        Sample("Vec3B", "pack-new-known-size", size, () =>
        {
            var output = GC.AllocateUninitializedArray<byte>(size);
            if (codec.Pack(vector, output) != output.Length) throw new InvalidDataException();
            created = output;
        });
        if (!created.AsSpan().SequenceEqual(source)) throw new InvalidDataException();
#endif
    }

    internal static void ChunkParts(WorldChunk input)
    {
        int rows = input.HeightMap!.GetLength(0), columns = input.HeightMap.GetLength(1);
        int lights = input.LightMap!.Length, chars = input.Biome!.Length;
        int[,] height = null!;
        float[] light = null!;
        WorldChunk graph = null!;
        Sample("WorldChunk", "new-height", 0, () => height = new int[rows, columns]);
        Sample("WorldChunk", "new-light", 0, () => light = new float[lights]);
        Sample("WorldChunk", "new-graph", 0, () => graph = new WorldChunk
        {
            Biome = new string('x', chars), HeightMap = new int[rows, columns], LightMap = new float[lights]
        });
        GC.KeepAlive(graph);

        // Copy both payloads into the same shapes used by the generated reader.
        var heightBytes = Bytes(input.HeightMap).ToArray();
        var lightBytes = MemoryMarshal.AsBytes(input.LightMap.AsSpan()).ToArray();
        Sample("WorldChunk", "copy-maps", heightBytes.Length + lightBytes.Length, () =>
        {
            heightBytes.AsSpan().CopyTo(Bytes(height));
            lightBytes.AsSpan().CopyTo(MemoryMarshal.AsBytes(light.AsSpan()));
        });
        if (!Bytes(height).SequenceEqual(heightBytes) ||
            !MemoryMarshal.AsBytes(light.AsSpan()).SequenceEqual(lightBytes)) throw new InvalidDataException();
#if !LEGACY
        var wire = Chunk.Pack(input);
        Sample("WorldChunk", "check-input", wire.Length, () => CheckGraphFixture(wire, input));
        Sample("WorldChunk", "check-tree-input", wire.Length, () => CheckTreeFixture(wire));
        string? text = null;
        ReadOnlyMemory<byte> biome = wire.AsMemory(1, sizeof(int) + chars);
        Sample("WorldChunk", "read-biome", biome.Length, () =>
        {
            var reader = new WireReader(biome.Span);
            text = reader.String();
            reader.Finish();
        });
        if (text != input.Biome) throw new InvalidDataException();
#endif
    }

    private static Span<byte> Bytes(int[,] matrix) =>
        MemoryMarshal.AsBytes(MemoryMarshal.CreateSpan(ref matrix[0, 0], matrix.Length));

#if !LEGACY
    // These controls only accept the non-null ASCII fixture. They isolate
    // input checks from allocating the result, copying maps and decoding text.
    private static void CheckTreeFixture(ReadOnlySpan<byte> wire)
    {
        var reader = new WireReader(wire);
        if (reader.Take(1)[0] != 1 || !Ascii.IsValid(reader.Bytes())) throw new InvalidDataException();

        if (reader.Take(1)[0] != 1) throw new InvalidDataException();
        int cells = checked(reader.Dimension() * reader.Dimension());
        reader.ReserveCollection<int>(cells, sizeof(int));
        reader.Take(checked(cells * sizeof(int)));

        if (reader.Take(1)[0] != 1) throw new InvalidDataException();
        int lights = reader.Int32();
        reader.ReserveCollection<float>(lights, sizeof(float));
        reader.Take(checked(lights * sizeof(float)));

        reader.Take(3 * sizeof(int));
        reader.Finish();
    }

    // Reuse objects for the reference table of a composable message.
    private static void CheckGraphFixture(ReadOnlySpan<byte> wire, WorldChunk existing)
    {
        var reader = new WireReader(wire);
        if (!reader.Begin<WorldChunk>(out _)) throw new InvalidDataException();
        reader.Register(existing);
        if (!Ascii.IsValid(reader.Bytes())) throw new InvalidDataException();

        if (!reader.Begin<int[,]>(out _)) throw new InvalidDataException();
        int cells = checked(reader.Dimension() * reader.Dimension());
        reader.ReserveCollection<int>(cells, sizeof(int));
        reader.Register(existing.HeightMap!);
        reader.Take(checked(cells * sizeof(int)));
        reader.End();

        if (!reader.Begin<float[]>(out _)) throw new InvalidDataException();
        int lights = reader.Dimension();
        reader.ReserveCollection<float>(lights, sizeof(float));
        reader.Register(existing.LightMap!);
        reader.Take(checked(lights * sizeof(float)));
        reader.End();

        reader.Take(3 * sizeof(int));
        reader.End();
        reader.Finish();
    }
#endif
}
