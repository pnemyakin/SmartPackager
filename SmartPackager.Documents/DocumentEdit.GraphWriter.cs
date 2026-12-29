using System.Buffers.Binary;
using SmartPackager.Compatible;

namespace SmartPackager.Documents;

public sealed partial class DocumentEdit
{
    // One dry run checks budgets and captures changed field sizes. The second
    // pass can write directly to a non-seekable stream, including when a former
    // back-reference must become the first definition in the new traversal.
    private sealed class GraphPlan
    {
        internal readonly Dictionary<int, int> Ids = [];
        internal readonly Dictionary<int, int> FieldLengths = [];
        internal readonly int[] AtomOffsets;
        internal readonly int Length;

        internal GraphPlan(DocumentEdit edit, ReadOnlySpan<byte> source)
        {
            AtomOffsets = edit.changes.Keys.Where(k => k >= 0).Order().ToArray();
            Length = new GraphWriter(edit, this, source, default, true).Write();
        }
    }

    private ref struct GraphWriter(DocumentEdit edit, GraphPlan plan, ReadOnlySpan<byte> sourceBytes,
        Output destination, bool measuring)
    {
        private readonly ReadOnlySpan<byte> source = sourceBytes;
        private Output output = destination;
        private int position, definitions, elements, steps;

        internal int Write()
        {
            Bytes(source[..edit.document.Body]);
            Visit(edit.Root, 1);
            if (!measuring && (position != plan.Length || definitions != plan.Ids.Count))
                throw new InvalidDataException("Document changed during commit.");
            return position;
        }

        private void Reserve(int length)
        {
            if (length > edit.document.Limits.MaxDocumentBytes - position)
                throw new InvalidDataException("Document size limit exceeded.");
            position += length;
        }

        private void Bytes(scoped ReadOnlySpan<byte> bytes)
        {
            Reserve(bytes.Length);
            if (!measuring) output.Write(bytes);
        }

        private void Int(int value)
        {
            Reserve(4);
            if (!measuring) output.Prefix(value);
        }

        private void Tag(int value, int width)
        {
            Span<byte> tag = stackalloc byte[2];
            BinaryPrimitives.WriteUInt16LittleEndian(tag, (ushort)value);
            Bytes(tag[..width]);
        }

        private void Visit(PackNode node, int depth)
        {
            if (depth > MeasureContext.MaxDepth || ++steps > 4 * MeasureContext.MaxElements)
                throw new InvalidDataException("Excessive document depth or complexity.");
            var type = node.Descriptor;
            if (type.Reference)
            {
                int id = node.ReferenceId;
                if (id == 0) { Int(0); return; }
                if (!plan.Ids.TryGetValue(id, out int number))
                {
                    if (!measuring || definitions == MeasureContext.MaxReferences)
                        throw new InvalidDataException("Invalid reference count.");
                    plan.Ids.Add(id, number = definitions + 1);
                }
                if (number <= definitions) { Int(number); return; }
                if (number != ++definitions) throw new InvalidDataException("Invalid reference order.");
                Int(-number);
                int expected = node.TypeIndex;
                node = edit.Lookup(id);
                if (node.TypeIndex != expected) throw new InvalidDataException("Incompatible reference target.");
            }

            switch (type.Kind)
            {
                case DocKind.Atom:
                case DocKind.ReferenceAtom:
                    var payload = node.Payload(source);
                    if (type.Width < 0) Int(payload.Length);
                    Bytes(payload);
                    break;
                case DocKind.Nullable:
                case DocKind.Union:
                    int tag = node.Marker;
                    Tag(tag, type.Kind == DocKind.Nullable ? 1 : 2);
                    if (tag == 0) break;
                    var child = node.Unwrap(tag);
                    if (type.Kind == DocKind.Union && child.IsNull)
                        throw new InvalidDataException("A selected union case cannot be null. Clear the union instead.");
                    Visit(child, depth + 1);
                    break;
                case DocKind.Class:
                case DocKind.Struct:
                    int offset = node.Start + (type.Reference ? 4 : 0);
                    foreach (var field in type.Fields)
                    {
                        var value = node.Start < 0
                            ? edit.Graph!.Field(node, field, materialize: false)
                            : node.FieldAt(field, offset);
                        offset = value.End;
                        int prefix = position;
                        // Negative keys name type defaults. Other sizes are specific
                        // to a single field in the output traversal.
                        int key = value.Start == EditGraph.Implicit ? ~value.TypeIndex : prefix;
                        int length = plan.FieldLengths.GetValueOrDefault(key, value.EncodedLength);
                        Int(length);
                        Visit(value, depth + 1);
                        int actual = position - prefix - 4;
                        if (length == actual) continue;
                        if (!measuring) throw new InvalidDataException("Field length mismatch.");
                        plan.FieldLengths.Add(key, actual);
                    }
                    break;
                default:
                    Collection(node, depth);
                    break;
            }
        }

        private void Collection(PackNode node, int depth)
        {
            var type = node.Descriptor;
            if (type.Indexed) Tag(node.ComparerTag, 1);
            var (offset, count) = node.Collection();
            if (count > MeasureContext.MaxElements - elements)
                throw new InvalidDataException("Too many collection elements.");
            elements += count;
            if (type.Kind == DocKind.Array && type.Width > 1)
            {
                foreach (int dimension in node.Dimensions) Int(dimension);
            }
            else Int(count);

            var edited = edit.Graph!.Collection(node);
            if (edited == null) Run(node, offset, count, depth);
            else foreach (var run in edited.Runs)
            {
                if (run.Offset >= 0) Run(node, run.Offset, run.Count, depth);
                else Item(type, run.Added, depth);
            }
        }

        private void Run(PackNode node, int offset, int count, int depth)
        {
            var type = node.Descriptor;
            if (!type.Map && edit.document.Types[type.Fields[0].Type] is { Kind: DocKind.Atom, Width: >= 0 } atom)
            {
                // A fixed-width run needs no per-element handles, even if it moved.
                int size = checked(count * atom.Width);
                if (size == 0) return;
                if (measuring) { Reserve(size); return; }
                int end = offset + size;
                int index = Array.BinarySearch(plan.AtomOffsets, offset);
                if (index < 0) index = ~index;
                while (index < plan.AtomOffsets.Length && plan.AtomOffsets[index] < end)
                {
                    var patch = edit.changes[plan.AtomOffsets[index++]];
                    Bytes(source[offset..patch.Start]);
                    Bytes(patch.Bytes);
                    offset = patch.End;
                }
                Bytes(source[offset..end]);
                return;
            }
            for (int i = 0; i < count; i++) Item(type, node.NextItem(ref offset), depth);
        }

        private void Item(DocType type, KeyValuePair<PackNode, PackNode> item, int depth)
        {
            if (type.Map) Visit(item.Key, depth + 1);
            Visit(item.Value, depth + 1);
        }
    }
}
