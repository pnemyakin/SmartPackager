using Microsoft.CodeAnalysis;
using SmartPackager.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static SmartPackager.Schema.SchemaModel;

namespace SmartPackager.Generator;

// A tree proven unique by PlanTree needs no alias table. Stage all decoded values
// and validated slices first. Commit only field assignments and copies that cannot
// invoke application code. Arbitrary setters, graphs, and opaque codecs fall back
// to the base class's complete replacement.
internal sealed class ReusePlan
{
    private readonly StringBuilder locals = new(), read = new(), commit = new();
    private int next;
    private const string Marshal = "global::System.Runtime.InteropServices.MemoryMarshal";
    private const string Lists = "global::System.Runtime.InteropServices.CollectionsMarshal";

    internal static void Emit(StringBuilder code, Node root)
    {
        if (!root.EmitTree) return;
        var plan = new ReusePlan();
        if (!plan.Stage(root, "destination")) return;
        code.AppendLine($$"""
            public override bool SupportsReuse => BitConverter.IsLittleEndian;
            public override void UnpackInto(ReadOnlySpan<byte> message, ref {{root.Type}} destination,
                long maxCollectionBytes = WireReader.DefaultCollectionBytes)
            {
                if (!BitConverter.IsLittleEndian) { base.UnpackInto(message, ref destination, maxCollectionBytes); return; }
                var r = new WireReader(message, maxCollectionBytes);
                {{plan.locals}}
                {{plan.read}}
                r.Finish();
                {{plan.commit}}
                destination = next0;
            }
            """);
    }

    private bool Stage(Node n, string prior)
    {
        if (next >= 256 || n.Symbol.IsRefLikeType) return false;
        int id = next++;
        string value = "next" + id;
        locals.AppendLine($"{n.Type} {value} = default;");
        if (!n.NeedsIdentity)
        {
            string decode = n.IsBlock ? Emitter.ReadBlock(n, $"r.Take({n.Size})") : n.Read(true);
            read.AppendLine($"{value} = {decode};");
            return true;
        }
        if (n.IsReference)
        {
            read.AppendLine($"byte tag{id} = r.Take(1)[0];");
            read.AppendLine($"if (tag{id} > 1) throw new InvalidDataException(\"Invalid tree reference.\");");
            read.AppendLine($"if (tag{id} == 1) {{ var old{id} = {prior};");
            commit.AppendLine($"if ({value} is not null) {{");
        }
        if (n.Shape is Shape.List or Shape.Array)
        {
            if (!Emitter.BulkElement(n.Item!)) return false;
            Collection(n, id);
        }
        else
        {
            if (n.Shape != Shape.Object || n.Constructor != null ||
                n.Members.Any(m => m.Private || m.Symbol is not IFieldSymbol { IsReadOnly: false, IsVolatile: false })) return false;
            read.AppendLine(n.IsReference ?
                $"{value} = old{id} is not null && ((object)old{id}).GetType() == typeof({n.Type}) ? old{id} : {n.Allocate};" :
                $"{value} = {prior};");
            foreach (var m in n.Members)
            {
                string field = m.Access(value);
                int child = next;
                if (!Stage(m.Type, field)) return false;
                commit.AppendLine($"{field} = next{child};");
            }
        }
        if (n.IsReference)
        {
            read.AppendLine("}");
            commit.AppendLine("}");
        }
        return true;
    }

    private void Collection(Node n, int id)
    {
        string type = n.Item!.Type, value = "next" + id, count = "count" + id;
        bool list = n.Shape == Shape.List;
        locals.AppendLine($"int {count} = 0; ReadOnlySpan<byte> data{id} = default;");
        var dims = Enumerable.Range(0, n.Rank).Select(i => $"d{id}_{i}").ToArray();
        if (n.Rank <= 1) read.AppendLine($"{count} = r.Int32();");
        else
        {
            foreach (string d in dims) read.AppendLine($"int {d} = r.Dimension();");
            read.AppendLine($"{count} = checked({string.Join(" * ", dims)});");
        }
        read.AppendLine($"r.ReserveCollection<{type}>({count}, {n.Item.Size});");
        read.AppendLine($"data{id} = r.Take(checked({count} * {n.Item.Size}));");
        string matches = $"old{id} is not null && ((object)old{id}).GetType() == typeof({n.Type})";
        if (list)
        {
            // A list may expose its backing array to the caller. Never overwrite
            // message bytes that a following staged field still needs to read.
            matches += $" && old{id}.Capacity >= {count} && !message.Overlaps({Marshal}.AsBytes({Lists}.AsSpan(old{id})))";
            read.AppendLine($"{value} = {matches} ? old{id} : new {n.Type}({count});");
            commit.AppendLine($"{Lists}.SetCount({value}, {count});");
            commit.AppendLine($"data{id}.CopyTo({Marshal}.AsBytes({Lists}.AsSpan({value})));");
            return;
        }
        string sizes = n.Rank == 1 ? count : string.Join(", ", dims);
        if (n.Rank == 1) matches += $" && old{id}.Length == {count}";
        else for (int i = 0; i < dims.Length; i++)
            matches += $" && old{id}.GetLowerBound({i}) == 0 && old{id}.GetLength({i}) == {dims[i]}";
        string Span(string array) => n.Rank == 1 ? $"{array}.AsSpan()" :
            $"{Marshal}.CreateSpan(ref {array}[{string.Join(",", dims.Select(_ => "0"))}], {count})";
        matches += $" && ({count} == 0 || !message.Overlaps({Marshal}.AsBytes({Span("old" + id)})))";
        read.AppendLine($"{value} = {matches} ? old{id} : {Emitter.NewArray(n, sizes)};");
        commit.AppendLine($"if ({count} != 0) data{id}.CopyTo({Marshal}.AsBytes({Span(value)}));");
    }
}
