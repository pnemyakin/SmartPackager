using SmartPackager.Compatible;

namespace SmartPackager.Documents;

// The source index stays immutable. Edges belong to slots, while object bodies
// belong to edit-local IDs. Either may outlive removal of a collection element.
internal sealed class EditGraph(PackDocument document, DocumentEdit edit)
{
    private readonly int originalCount = document.ReferenceCount;
    private readonly List<PackNode> created = [];
    private readonly Dictionary<int, int> references = [];
    private readonly Dictionary<int, (int Tag, PackNode Value)> wrappers = [];
    private readonly Dictionary<(int Start, string Name), PackNode> fields = [];
    private readonly Dictionary<int, EditedCollection> collections = [];
    private int nextSlot;
    // Unvisited fields of new records share an immutable default per schema type.
    // Even a wide nested struct need not allocate an edit slot for every leaf.
    internal const int Implicit = int.MinValue;

    internal int ReferenceCount => originalCount + created.Count;

    internal PackNode Lookup(int id)
    {
        if (id <= originalCount) return document.GetObject(id, edit);
        if (id > ReferenceCount) throw new ArgumentOutOfRangeException(nameof(id));
        return created[id - originalCount - 1];
    }

    internal PackNode Slot(int type, int bodyId = 0)
    {
        if (nextSlot == Implicit + 1) throw new InvalidOperationException("Too many edit slots.");
        int start = --nextSlot;
        return new(document, edit, type, start, start, bodyId);
    }

    internal PackNode Field(PackNode parent, DocField field, bool materialize = true)
    {
        var key = (parent.Start, field.Name);
        if (fields.TryGetValue(key, out var value)) return value;
        if (!materialize) return new(document, edit, field.Type, Implicit, Implicit);
        // A stream callback must not turn a planned default into a distinct
        // edit slot between the measuring and writing passes.
        edit.EnsureOpen();
        fields.Add(key, value = Slot(field.Type));
        return value;
    }

    internal PackNode Create(string name)
    {
        var candidates = Enumerable.Range(0, document.Types.Length).Where(i => document.Types[i].Reference);
        return Create(FindType(name, candidates));
    }

    private int FindType(string name, IEnumerable<int> candidates)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        string suffix = "." + name;
        int exact = -1, shortName = -1;
        foreach (int i in candidates)
        {
            string identity = document.Types[i].Name;
            if (identity == name) exact = exact == -1 ? i : -2;
            else if (identity.EndsWith(suffix, StringComparison.Ordinal))
                shortName = shortName == -1 ? i : -2;
        }
        int match = exact == -1 ? shortName : exact;
        if (match == -2) throw new ArgumentException("Ambiguous name. Use the schema index or case ID.", nameof(name));
        if (match == -1) throw new KeyNotFoundException(name);
        return match;
    }

    internal PackNode Create(int typeIndex)
    {
        if ((uint)typeIndex >= (uint)document.Types.Length) throw new ArgumentOutOfRangeException(nameof(typeIndex));
        if (!document.Types[typeIndex].Reference)
            throw new InvalidOperationException("Only reference types have independent definitions.");
        var node = Slot(typeIndex, checked(ReferenceCount + 1));
        created.Add(node);
        return node;
    }

    internal bool TryMarker(PackNode slot, out int marker)
    {
        if (slot.Descriptor.Reference)
        {
            if (references.TryGetValue(slot.Start, out marker)) return true;
        }
        else if (slot.Kind is DocKind.Nullable or DocKind.Union)
        {
            if (wrappers.TryGetValue(slot.Start, out var wrapper))
            {
                marker = wrapper.Tag;
                return true;
            }
            marker = 0;
        }
        else marker = -1;
        return slot.Start < 0;
    }

    internal bool TryChild(int start, out PackNode child)
    {
        bool found = wrappers.TryGetValue(start, out var wrapper);
        child = wrapper.Value;
        return found;
    }

    internal void Clear(PackNode slot)
    {
        if (slot.Descriptor.Reference) references[slot.Start] = 0;
        else if (slot.Kind is DocKind.Union or DocKind.Nullable) wrappers[slot.Start] = default;
        else throw new InvalidOperationException("This slot cannot be null.");
    }

    internal void Connect(PackNode slot, PackNode target)
    {
        if (target.BodyId == 0) throw new InvalidOperationException("Expected a non-null reference target.");
        if (slot.Kind == DocKind.Union)
        {
            int tag = CaseId(slot, target.TypeIndex);
            var child = Slot(target.TypeIndex);
            references[child.Start] = target.BodyId;
            wrappers[slot.Start] = (tag, child);
            return;
        }
        if (!slot.Descriptor.Reference || slot.TypeIndex != target.TypeIndex)
            throw new InvalidCastException("The reference target must have the exact saved slot type.");
        references[slot.Start] = target.BodyId;
    }

    private static int CaseId(PackNode union, int typeIndex)
    {
        int tag = 0;
        foreach (var arm in union.Descriptor.Fields)
        {
            if (arm.Type != typeIndex) continue;
            if (tag != 0) throw new InvalidOperationException("Ambiguous union case. Use the case ID.");
            tag = arm.Id;
        }
        return tag == 0 ? throw new InvalidCastException("Type is not a case of this union.") : tag;
    }

    internal PackNode SetCase(PackNode union, string name) =>
        SetCase(union, CaseId(union, FindType(name, union.Descriptor.Fields.Select(f => f.Type))));

    internal PackNode SetCase(PackNode union, int tag)
    {
        if (!union.Descriptor.Cases!.TryGetValue(tag, out int type))
            throw new ArgumentOutOfRangeException(nameof(tag), "Unknown case ID.");
        var child = Slot(type);
        var value = Initialize(child);
        wrappers[union.Start] = (tag, child);
        return value;
    }

    internal PackNode Initialize(PackNode slot)
    {
        if (slot.Descriptor.Reference)
        {
            var body = Create(slot.TypeIndex);
            Connect(slot, body);
            return body;
        }
        if (slot.Kind == DocKind.Nullable)
        {
            var child = Slot(slot.Descriptor.Fields[0].Type);
            wrappers[slot.Start] = (1, child);
            return child;
        }
        return slot;
    }

    internal EditedCollection? Collection(PackNode node) => collections.GetValueOrDefault(node.Start);

    internal EditedCollection EditItems(PackNode node)
    {
        if (node.IsNull) node = Initialize(node);
        if (!collections.TryGetValue(node.Start, out var items))
            collections.Add(node.Start, items = new EditedCollection(node));
        return items;
    }
}
