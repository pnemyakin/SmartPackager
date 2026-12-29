using SmartPackager.Compatible;

namespace SmartPackager.Documents;

public readonly partial record struct PackNode
{
    private DocumentEdit Editor => edit ?? throw new InvalidOperationException("Call BeginEdit first.");

    private EditGraph EditSlot()
    {
        if (BodyId != 0) throw new InvalidOperationException("Change the field or element that points to this object.");
        return Editor.EditStructure();
    }

    private PackNode Target(PackNode target)
    {
        if (Editor != target.edit) throw new ArgumentException("Expected a target from the same edit.", nameof(target));
        return target.Resolve();
    }

    /// <summary>Redirect this slot. A union selects the case matching the target type.</summary>
    public void SetReference(PackNode target)
    {
        var body = Target(target);
        EditSlot().Connect(this, body);
    }

    public void SetNull()
    {
        if (Scalars.IsText(Descriptor)) Replace([255, 255, 255, 255]);
        else EditSlot().Clear(this);
    }

    /// <summary>Replace this reference or nullable slot with a fresh value.</summary>
    public PackNode SetNew()
    {
        if (!Descriptor.Reference && Kind != DocKind.Nullable)
            throw new InvalidOperationException("Expected a reference or nullable slot.");
        return EditSlot().Initialize(this);
    }

    public PackNode SetCase(int tag)
    {
        if (Kind != DocKind.Union) throw new InvalidOperationException("Expected a union.");
        return EditSlot().SetCase(this, tag);
    }

    public PackNode SetCase(string name)
    {
        if (Kind != DocKind.Union) throw new InvalidOperationException("Expected a union.");
        return EditSlot().SetCase(this, name);
    }

    private PackNode Resizable()
    {
        Editor.EnsureOpen();
        var node = Resolve();
        if (node.Kind == DocKind.Array && node.Descriptor.Width != 1)
            throw new NotSupportedException("Multidimensional arrays retain their shape.");
        if (node.Kind is < DocKind.Array or > DocKind.ReadOnlyMemory)
            throw new InvalidOperationException("Expected a collection.");
        return node;
    }

    private static void CheckIndex(int index, int count, string name)
    {
        if ((uint)index >= (uint)count) throw new ArgumentOutOfRangeException(name);
    }

    /// <summary>Indices are in wire order, including for maps and sets.</summary>
    public void RemoveAt(int index)
    {
        var node = Resizable();
        CheckIndex(index, node.Count, nameof(index));
        Editor.EditStructure().EditItems(node).RemoveAt(index);
    }

    /// <summary>Move an element to its final zero-based index in wire order.</summary>
    public void Move(int from, int to)
    {
        var node = Resizable();
        if (node.Descriptor.Indexed) throw new InvalidOperationException("Expected an ordered sequence.");
        int count = node.Count;
        CheckIndex(from, count, nameof(from));
        CheckIndex(to, count, nameof(to));
        if (from != to) Editor.EditStructure().EditItems(node).Move(from, to);
    }

    private PackNode Insertion(int index, bool allowSet = false)
    {
        var node = Resizable();
        if (node.Descriptor.Map || node.Descriptor.Indexed && !allowSet)
            throw new InvalidOperationException("Use AddEntry for dictionaries and Add(value) for sets.");
        CheckIndex(index, node.Count + 1, nameof(index));
        return node;
    }

    public PackNode AddNew() => InsertNew(Count);
    public PackNode AddNew(string caseName) => InsertNew(Count, caseName);

    /// <summary>Initialize a new element. For a union, pass the desired case name
    /// or call SetCase on the returned empty slot.</summary>
    public PackNode InsertNew(int index, string? caseName = null)
    {
        var node = Insertion(index);
        var graph = Editor.EditStructure();
        var slot = graph.Slot(node.Descriptor.Fields[0].Type);
        var value = caseName == null ? graph.Initialize(slot) : slot.SetCase(caseName);
        graph.EditItems(node).Insert(index, new(default, slot));
        return value;
    }

    public void Add(PackNode target) => Insert(Count, target);

    public void Insert(int index, PackNode target)
    {
        var node = Insertion(index);
        var body = Target(target);
        var graph = Editor.EditStructure();
        var slot = graph.Slot(node.Descriptor.Fields[0].Type);
        graph.Connect(slot, body);
        graph.EditItems(node).Insert(index, new(default, slot));
    }

    public void Add<T>(T value) => InsertScalar(Count, value, true);
    public void Insert<T>(int index, T value) => InsertScalar(index, value, false);

    private void InsertScalar<T>(int index, T value, bool allowSet)
    {
        var node = Insertion(index, allowSet);
        int type = node.Descriptor.Fields[0].Type;
        var payload = Scalars.Write(document.Types[type], value);
        if (node.Descriptor.Indexed) node.CheckUnique(value);
        var graph = Editor.EditStructure();
        var slot = graph.Slot(type);
        slot.Replace(payload);
        graph.EditItems(node).Insert(index, new(default, slot));
    }

    /// <summary>Add a built-in scalar key and return the new value slot.</summary>
    public PackNode AddEntry<TKey>(TKey key) where TKey : notnull
    {
        ArgumentNullException.ThrowIfNull(key);
        var node = Resizable();
        if (!node.Descriptor.Map) throw new InvalidOperationException("Expected a dictionary.");
        int type = node.Descriptor.Fields[0].Type;
        var payload = Scalars.Write(document.Types[type], key);
        node.CheckUnique(key);
        var graph = Editor.EditStructure();
        var keySlot = graph.Slot(type);
        keySlot.Replace(payload);
        var slot = graph.Slot(node.Descriptor.Fields[1].Type);
        var items = graph.EditItems(node);
        items.Insert(items.Count, new(keySlot, slot));
        return slot;
    }

    internal byte ComparerTag
    {
        get
        {
            if (Start < 0 || IsNull) return 0;
            using var data = Acquire();
            return data.Bytes[Start + 4];
        }
    }

    private void CheckUnique<T>(T value)
    {
        byte tag = ComparerTag;
        bool sorted = Kind is DocKind.SortedDictionary or DocKind.SortedSet;
        var order = sorted ? WireCollections.Ordering<T>(tag) : null;
        var equality = sorted ? null : WireCollections.Equality<T>(tag);
        foreach (var item in Items())
        {
            var key = (Descriptor.Map ? item.Key : item.Value).Read<T>();
            if (sorted ? order!.Compare(value, key) == 0 : equality!.Equals(value, key))
                throw new ArgumentException("Duplicate key or set element.", nameof(value));
        }
    }
}
