using System.ComponentModel;

namespace SmartPackager.Compatible;

// The numeric values are part of SPC4. Only these closed operations are interpreted.
// No runtime types or methods are looked up using names supplied by a document.
[EditorBrowsable(EditorBrowsableState.Never)]
public enum DocKind : byte
{
    Atom = 1, Class, Struct, Nullable, Union, Array, List, Dictionary, SortedDictionary,
    HashSet, SortedSet, Queue, Stack, Memory, ReadOnlyMemory, ReferenceAtom
}

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed record DocField(int Id, string Name, int Type, string[]? Aliases = null,
    bool Critical = false, string[]? Conversions = null)
{
    public string? CriticalMessage { get; init; }
}

[EditorBrowsable(EditorBrowsableState.Never)]
public sealed record DocType(DocKind Kind, string Name, int Version, int Width, DocField[] Fields,
    string[]? Aliases = null, bool Critical = false)
{
    public string? CriticalMessage { get; init; }
    internal bool Reference => Kind is DocKind.Class or DocKind.ReferenceAtom or
        >= DocKind.Array and <= DocKind.Stack;
    internal bool Map => Kind is DocKind.Dictionary or DocKind.SortedDictionary;
    internal bool Indexed => Map || Kind is DocKind.HashSet or DocKind.SortedSet;
    internal Dictionary<int, int>? Cases { get; set; }
}

internal static class DocumentSchema
{
    internal const int MaxSchema = 4 << 20;
    private const int MaxTypes = 8192, MaxFields = 65536;

    internal static byte[] Encode(DocType[] types)
    {
        using var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer, MeasureContext.Utf8, true);
        void Text(string s)
        {
            byte[] bytes = MeasureContext.Utf8.GetBytes(s);
            writer.Write(bytes.Length);
            writer.Write(bytes);
        }
        writer.Write(types.Length);
        foreach (var type in types)
        {
            writer.Write((byte)((byte)type.Kind | (type.Critical ? 0x80 : 0)));
            Text(type.Name);
            writer.Write(type.Version);
            writer.Write(type.Width);
            writer.Write(type.Fields.Length);
            foreach (var field in type.Fields)
            {
                writer.Write(field.Id | (field.Critical ? int.MinValue : 0));
                Text(field.Name);
                writer.Write(field.Type);
            }
        }
        if (buffer.Length > MaxSchema) throw new InvalidDataException("Document schema too large.");
        return buffer.ToArray();
    }

    private static string Text(ref WireReader r)
    {
        string? value = r.String();
        if (string.IsNullOrWhiteSpace(value)) throw new InvalidDataException("Missing document name.");
        return value;
    }

    internal static DocType[] Decode(ReadOnlySpan<byte> bytes)
    {
        var r = new WireReader(bytes);
        int count = r.Int32();
        if (count < 1 || count > MaxTypes || count > r.Remaining / 18)
            throw new InvalidDataException("Invalid document type count.");
        var types = new DocType[count];
        int remaining = MaxFields;
        for (int i = 0; i < count; ++i)
        {
            byte flags = r.Take(1)[0];
            var kind = (DocKind)(flags & 127);
            string name = Text(ref r);
            int version = r.Int32(), width = r.Int32(), fields = r.Int32();
            if (version <= 0 || fields < 0 || fields > remaining || fields > r.Remaining / 13 ||
                !Valid(kind, fields, width)) throw new InvalidDataException("Invalid document type.");
            remaining -= fields;
            var t = types[i] = new(kind, name, version, width, new DocField[fields], Critical: flags >= 128);
            if (kind == DocKind.Union) t.Cases = new();
            var names = new HashSet<string>(StringComparer.Ordinal);
            var ids = new HashSet<int>();
            for (int j = 0; j < fields; ++j)
            {
                int number = r.Int32(), id = number & int.MaxValue;
                string member = Text(ref r);
                int type = r.Int32();
                if (id != 0 && !ids.Add(id) || !names.Add(member) || (uint)type >= (uint)count ||
                    kind == DocKind.Union && (id == 0 || id > ushort.MaxValue))
                    throw new InvalidDataException("Duplicate or invalid document field.");
                t.Fields[j] = new DocField(id, member, type, Critical: number < 0);
                t.Cases?.Add(id, type);
            }
        }
        r.Finish();
        return types;
    }

    private static bool Valid(DocKind kind, int fields, int width) => kind switch
    {
        DocKind.Atom or DocKind.ReferenceAtom => fields == 0 && width >= -1,
        DocKind.Class or DocKind.Struct or DocKind.Union => fields > 0 && width == 0,
        DocKind.Array => fields == 1 && width is >= 1 and <= 32,
        DocKind.SortedDictionary or DocKind.Dictionary => fields == 2 && width == 0,
        DocKind.Nullable or >= DocKind.List and <= DocKind.ReadOnlyMemory => fields == 1 && width == 0,
        _ => false
    };
}
