using SmartPackager.Compatible;

namespace SmartPackager.Documents;

/// <summary>A range in an SPC4 snapshot. Resolve follows aliases, nullable values and union cases.</summary>
public readonly partial record struct PackNode
{
    private readonly PackDocument document;
    private readonly DocumentEdit? edit;
    // A definition handle keeps its identity even when the slot where it first
    // appeared is redirected. A negative start identifies a slot created in this edit.
    internal readonly int Start, End, BodyId;
    public int TypeIndex { get; }
    public SavedType Type => document.Schema.Types[TypeIndex];
    internal DocType Descriptor => document.Types[TypeIndex];
    public DocKind Kind => Descriptor.Kind;
    /// <summary>Length in the original snapshot, including any prefixes.</summary>
    public int EncodedLength => End - Start;

    internal PackNode(PackDocument document, DocumentEdit? edit, int type, int start, int end, int bodyId = 0)
    {
        this.document = document;
        this.edit = edit;
        TypeIndex = type;
        Start = start;
        End = end;
        BodyId = bodyId;
    }

    private DocumentSource.Lease Acquire()
    {
        edit?.EnsureReadable();
        return document.Acquire();
    }

    internal int Marker
    {
        get
        {
            using var data = Acquire();
            if (BodyId != 0) return -BodyId;
            if (edit?.Graph is { } graph && graph.TryMarker(this, out int replacement)) return replacement;
            var reader = new WireReader(data.Bytes[Start..End]);
            if (Descriptor.Reference)
            {
                int id = reader.Int32();
                if (id < -MeasureContext.MaxReferences || id > MeasureContext.MaxReferences)
                    throw new InvalidDataException("Invalid reference number.");
                if (id >= 0) reader.Finish();
                return id;
            }
            if (Kind == DocKind.Nullable)
            {
                byte tag = reader.Take(1)[0];
                if (tag > 1) throw new InvalidDataException("Invalid presence marker.");
                return tag;
            }
            if (Kind == DocKind.Union) return System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(reader.Take(2));
            return -1;
        }
    }

    public int ReferenceId => Descriptor.Reference ? Math.Abs(Marker) : 0;
    public bool IsReference => Descriptor.Reference && Marker > 0;
    public bool IsNull
    {
        get
        {
            if (Marker == 0) return true;
            if (!Scalars.IsText(Descriptor)) return false;
            using var data = Acquire();
            var reader = new WireReader(Payload(data.Bytes));
            return reader.Int32() == -1;
        }
    }

    public PackNode Resolve()
    {
        var node = this;
        for (int i = 0; i < MeasureContext.MaxDepth; i++)
        {
            int marker = node.Marker;
            if (marker == 0 || node.BodyId != 0) return node;
            if (node.Descriptor.Reference)
            {
                if (edit != null) return marker > 0 ? edit.Lookup(marker) :
                    new(document, edit, node.TypeIndex, node.Start, node.End, -marker);
                return marker < 0 ? node : document.GetObject(marker);
            }
            if (marker < 0) return node;
            node = node.Unwrap(marker);
        }
        throw new InvalidDataException("Excessive document depth.");
    }

    internal PackNode Unwrap(int marker)
    {
        if (edit?.Graph is { } graph && graph.TryChild(Start, out var value)) return value;
        int child = Descriptor.Fields[0].Type;
        if (Kind == DocKind.Union && !Descriptor.Cases!.TryGetValue(marker, out child))
            throw new InvalidDataException("Invalid union case.");
        return new(document, edit, child, Start + (Kind == DocKind.Union ? 2 : 1), End);
    }

    public PackNode this[string name] => GetField(name);

    public PackNode GetField(string name)
    {
        var node = Resolve();
        var type = node.Descriptor;
        if (type.Kind is not (DocKind.Class or DocKind.Struct) || node.Marker == 0)
            throw new InvalidOperationException("Expected a non-null record.");
        if (node.Start < 0)
        {
            foreach (var member in type.Fields)
                if (member.Name == name) return edit!.Graph!.Field(node, member);
            throw new KeyNotFoundException(name);
        }
        using var data = Acquire();
        var reader = new WireReader(data.Bytes[node.Start..node.End]);
        if (type.Reference) reader.Int32();
        foreach (var field in type.Fields)
        {
            int length = reader.Int32();
            int start = node.Start + reader.Position;
            reader.Take(length);
            if (field.Name == name) return new(document, edit, field.Type, start, start + length);
        }
        throw new KeyNotFoundException(name);
    }

    public IEnumerable<KeyValuePair<string, PackNode>> Fields
    {
        get
        {
            var node = Resolve();
            if (node.Kind is not (DocKind.Class or DocKind.Struct))
                throw new InvalidOperationException("Expected a record.");
            if (node.IsNull) yield break;
            int offset = node.Start + (node.Descriptor.Reference ? 4 : 0);
            foreach (var member in node.Descriptor.Fields)
            {
                var value = node.FieldAt(member, offset);
                offset = value.End;
                yield return new(member.Name, value);
            }
        }
    }

    internal PackNode FieldAt(DocField field, int offset)
    {
        using var data = Acquire();
        if (Start < 0) return edit!.Graph!.Field(this, field);
        var reader = new WireReader(data.Bytes[offset..End]);
        int length = reader.Int32();
        reader.Take(length);
        return new(document, edit, field.Type, offset + 4, offset + 4 + length);
    }

    public IEnumerable<PackNode> Elements
    {
        get
        {
            var node = Resolve();
            if (node.Descriptor.Map) throw new InvalidOperationException("Use Entries for maps.");
            foreach (var entry in node.Items()) yield return entry.Value;
        }
    }

    public IEnumerable<KeyValuePair<PackNode, PackNode>> Entries
    {
        get
        {
            var node = Resolve();
            if (!node.Descriptor.Map) throw new InvalidOperationException("Expected a dictionary.");
            return node.Items();
        }
    }

    internal (int Offset, int Count) Collection(Span<int> dimensions = default)
    {
        var type = Descriptor;
        if (type.Kind is < DocKind.Array or > DocKind.ReadOnlyMemory)
            throw new InvalidOperationException("Expected a collection.");
        if (IsNull) return (End, 0);
        if (edit?.Graph?.Collection(this) is { } edited)
        {
            if (!dimensions.IsEmpty) dimensions[0] = edited.Count;
            return (0, edited.Count);
        }
        if (Start < 0) return (0, 0);
        int offset = Start + (type.Reference ? 4 : 0);
        using var data = Acquire();
        var reader = new WireReader(data.Bytes[offset..End]);
        if (type.Indexed && reader.Take(1)[0] > 2) throw new InvalidDataException("Invalid comparer.");
        int count = 1;
        int rank = Kind == DocKind.Array ? type.Width : 1;
        for (int i = 0; i < rank; i++)
        {
            int length = reader.Int32();
            count = DocumentReader.Product(count, length);
            if (!dimensions.IsEmpty) dimensions[i] = length;
        }
        return (offset + reader.Position, count);
    }

    public int Count => Resolve().Collection().Count;

    public int[] Dimensions
    {
        get
        {
            var node = Resolve();
            var dimensions = new int[node.Kind == DocKind.Array ? node.Descriptor.Width : 1];
            node.Collection(dimensions);
            return dimensions;
        }
    }

    /// <summary>Linear index in wire order. Fixed-width scalar arrays support direct access.</summary>
    public PackNode this[int index]
    {
        get
        {
            var node = Resolve();
            var (offset, count) = node.Collection();
            if ((uint)index >= (uint)count) throw new ArgumentOutOfRangeException(nameof(index));
            if (node.Descriptor.Map) throw new InvalidOperationException("Use Entries for maps.");
            if (edit?.Graph?.Collection(node) is { } edited) return edited.At(index).Value;
            int type = node.Descriptor.Fields[0].Type;
            if (document.Types[type] is { Kind: DocKind.Atom, Width: >= 0 } atom)
            {
                if ((long)count * atom.Width != node.End - offset)
                    throw new InvalidDataException("Array length mismatch.");
                int start = offset + index * atom.Width;
                return new(document, edit, type, start, start + atom.Width);
            }
            return node.Elements.ElementAt(index);
        }
    }

    internal IEnumerable<KeyValuePair<PackNode, PackNode>> Items()
    {
        var (offset, count) = Collection();
        if (count != 0 && edit?.Graph?.Collection(this) is { } edited)
        {
            foreach (var item in edited.Items()) yield return item;
            yield break;
        }
        document.Validate();
        for (int i = 0; i < count; ++i) yield return NextItem(ref offset);
    }

    internal KeyValuePair<PackNode, PackNode> NextItem(ref int offset)
    {
        var type = Descriptor;
        PackNode key = type.Map ? Next(type.Fields[0].Type, ref offset) : default;
        return new(key, Next(type.Fields[^1].Type, ref offset));
    }

    internal int Advance(int offset, int count)
    {
        if (!Descriptor.Map && document.Types[Descriptor.Fields[0].Type] is { Kind: DocKind.Atom, Width: >= 0 } atom)
            return offset + count * atom.Width;
        for (int i = 0; i < count; i++) NextItem(ref offset);
        return offset;
    }

    private PackNode Next(int type, ref int offset)
    {
        using var data = Acquire();
        int start = offset;
        if (document.Types[type] is { Kind: DocKind.Atom, Width: >= 0 } atom)
        {
            if (atom.Width > End - start) throw new InvalidDataException("Truncated element.");
            offset += atom.Width;
        }
        else offset = document.EndOf(data.Bytes, type, start);
        if (offset > End) throw new InvalidDataException("Element exceeds collection boundary.");
        return new(document, edit, type, start, offset);
    }

    private PackNode Atom()
    {
        var node = Resolve();
        if (node.Kind is not (DocKind.Atom or DocKind.ReferenceAtom) || node.Marker == 0)
            throw new InvalidOperationException("Expected an atom.");
        return node;
    }

    internal ReadOnlySpan<byte> Payload(ReadOnlySpan<byte> data)
    {
        if (edit != null && (Start < 0 || Descriptor.Width != 0) &&
            edit.TryRead(Start, out var changed)) return changed;
        if (Start < 0) return Scalars.Default(Descriptor);
        var reader = new WireReader(data[Start..End]);
        if (Descriptor.Reference) reader.Int32();
        var bytes = Descriptor.Width < 0 ? reader.Bytes() : reader.Take(Descriptor.Width);
        reader.Finish();
        return bytes;
    }

    public T Read<T>()
    {
        var node = Atom();
        using var data = Acquire();
        return Scalars.Read<T>(node.Descriptor, node.Payload(data.Bytes));
    }

    /// <summary>Atom bytes excluding the SPC4 reference and outer length prefixes.</summary>
    public int PayloadLength
    {
        get
        {
            var node = Atom();
            using var data = Acquire();
            return node.Payload(data.Bytes).Length;
        }
    }

    public byte[] ReadRaw()
    {
        var node = Atom();
        using var data = Acquire();
        return node.Payload(data.Bytes).ToArray();
    }

    public byte[] ReadRaw(int offset, int length)
    {
        var node = Atom();
        using var data = Acquire();
        var bytes = node.Payload(data.Bytes);
        if (offset < 0 || length < 0 || offset > bytes.Length - length)
            throw new InvalidDataException("Range outside atom payload.");
        return bytes.Slice(offset, length).ToArray();
    }

    public void Set<T>(T value)
    {
        var node = Atom();
        node.Replace(Scalars.Write(node.Descriptor, value));
    }

    public void SetRaw(ReadOnlySpan<byte> value) => Atom().Replace(value.ToArray());

    private void Replace(byte[] value)
    {
        if (edit == null) throw new InvalidOperationException("Call BeginEdit first.");
        if (Descriptor.Width >= 0 && value.Length != Descriptor.Width)
            throw new ArgumentException("Fixed atom size mismatch.", nameof(value));
        if (Descriptor.Width == 0 && Start >= 0) return;
        edit.Replace(this, Descriptor, value);
    }

    public override string ToString() => $"{Type.Name} at {Start} ({EncodedLength} bytes)";
}
