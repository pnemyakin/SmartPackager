extern alias V31;
using System.Buffers.Binary;
using SmartPackager.Compatible;
using Old = V31::SmartPackager;

namespace SP.Migrate31;

/// <summary>Offline bridge for trusted, single-root 3.1 compatible saves. Only this
/// project loads the legacy runtime. Supply the original DTO and its original codecs.</summary>
public static class Migration
{
    public static byte[] Convert<TSource, TTarget>(byte[] trustedSave,
        Func<TSource, TTarget> map, CompatibleCodec<TTarget> target, Action<TSource, TTarget> verify)
    {
        if (trustedSave.Length < 16 || !trustedSave.AsSpan(0, 4).SequenceEqual("SPMC"u8) ||
            BinaryPrimitives.ReadInt32LittleEndian(trustedSave.AsSpan(4)) != 1)
            throw new InvalidDataException("Expected a version 1 SPMC document from SmartPackager 3.1.");

        var source = Old.Packager.Create<TSource>();
        var report = source.CheckCompatibility(trustedSave);
        if (report.Status != Old.Compatible.CompatibilityStatus.Compatible)
            throw new InvalidDataException("Supply the exact 3.1 type. Automatic legacy recovery is disabled.");

        source.UnPack_Compatible(trustedSave, 0, out TSource old);
        // Reject unconsumed tails, dropped fields, noncanonical data and any codec
        // for which this profile cannot reproduce the original 3.1 representation.
        if (!trustedSave.AsSpan().SequenceEqual(source.PackUP_Compatible(old)))
            throw new InvalidDataException("3.1 bytes did not round-trip with the supplied model.");

        var bytes = target.Pack(map(old));
        if (target.CheckCompatibility(bytes).Status != CompatibilityStatus.Compatible)
            throw new InvalidDataException("Generated schema mismatch after migration.");
        verify(old, target.Unpack(bytes));
        return bytes;
    }

    public static void WriteNew(string path, byte[] document)
    {
        string final = Path.GetFullPath(path);
        string temporary = final + "." + Guid.NewGuid().ToString("N") + ".tmp";
        var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        try
        {
            using (file)
            {
                file.Write(document);
                file.Flush(flushToDisk: true);
            }
            File.Move(temporary, final, overwrite: false);
        }
        catch
        {
            File.Delete(temporary);
            throw;
        }
    }
}
