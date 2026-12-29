using SmartPackager.Schema;
using System;
using System.Linq;
using static SmartPackager.Schema.Emitter;

namespace SmartPackager.Generator;

internal sealed partial class DocumentPlan
{
    private void SaveCollection(Node n)
    {
        if (Indexed(n)) Line($"d.Tag({Comparer(n)}(v.Comparer));");
        string count = n.Shape == Shape.Array || !n.IsReference ? "v.Length" : "v.Count";
        Line($"d.Reserve({count});");
        if (n.Rank <= 1) Line($"d.Int({count});");
        else for (int i = 0; i < n.Rank; ++i)
        {
            Line($"if (v.GetLowerBound({i}) != 0) throw new InvalidDataException(\"Non-zero lower bound.\");");
            Line($"MeasureContext.CheckLength(v.GetLength({i})); d.Int(v.GetLength({i}));");
        }
        string entries = n.IsReference ? "v" : "v.Span";
        if (Indexed(n)) entries = n.Key == null ? "d.SetItems(v)" : "d.MapItems(v)";
        Line($"foreach (var entry in {entries}) {{");
        if (n.Key != null) Line(Save(n.Key, "entry.Key"));
        Line(Save(n.Item!, n.Key == null ? "entry" : "entry.Value"));
        Line("}");
    }

    private void LoadCollection(Node n)
    {
        var item = n.Item!;
        string read = Load(item, n.Key == null ? "d.Child(s)" : "d.Child(s, 1)");
        if (Indexed(n)) Line($"var comparer = {Comparer(n)}(d.Tag());");
        var dims = Enumerable.Range(0, Math.Max(1, n.Rank)).ToArray();
        if (n.Rank <= 1) Line("int count = d.Int();");
        else
        {
            Line("int count = 1;");
            foreach (int i in dims) Line($"int d{i} = d.Int(); count = DocumentReader.Product(count, d{i});");
        }
        if (Indexed(n))
        {
            string entry = n.Key == null ? item.Type : $"global::System.Collections.Generic.KeyValuePair<{n.Key.Type},{item.Type}>";
            Line($"d.ReserveIndex<{entry}>(count, {(Sorted(n) ? "true" : "false")});");
        }
        else Line($"d.Reserve<{item.Type}>(count);");
        if (n.Shape == Shape.Array)
        {
            string sizes = n.Rank == 1 ? "count" : string.Join(",", dims.Select(i => "d" + i));
            Line($"v = {NewArray(n, sizes)}; d.Register(slot, v);");
            Line("if (count != 0) {");
            if (n.Rank == 1) Line("for (int i0 = 0; i0 < count; ++i0)");
            else foreach (int i in dims) Line($"for (int i{i} = 0; i{i} < d{i}; ++i{i})");
            Line($"v[{string.Join(",", dims.Select(i => "i" + i))}] = {read}; }}");
            return;
        }
        if (n.Container == "Stack") Line($"d.ChargeStorage<{item.Type}>(count);");
        if (!n.IsReference || n.Container == "Stack")
            Line($"var values = global::System.GC.AllocateUninitializedArray<{item.Type}>(count);");
        if (!n.IsReference)
        {
            Line($"for (int i = 0; i < count; ++i) values[i] = {read};");
            Line($"v = new {n.Type}(values);");
            return;
        }
        string args = Sorted(n) ? "comparer" : Indexed(n) ? "count, comparer" : "count";
        Line($"v = new {n.Type}({args}); d.Register(slot, v);");
        Line("for (int i = 0; i < count; ++i) {");
        if (n.Key != null)
        {
            Line($"var key = {Load(n.Key, "d.Child(s)")};");
            if (n.Key.IsReference || n.Key.Shape == Shape.Nullable)
                Line("if (key is null) throw new InvalidDataException(\"Null map key.\");");
            Line("if (v.ContainsKey(key)) throw new InvalidDataException(\"Duplicate map key.\");");
            Line($"v.Add(key, {read});");
        }
        else if (n.Shape == Shape.List) Line($"v.Add({read});");
        else if (n.Container == "Queue") Line($"v.Enqueue({read});");
        else if (n.Container == "Stack") Line($"values[i] = {read};");
        else Line($"if (!v.Add({read})) throw new InvalidDataException(\"Duplicate set entry.\");");
        Line("}");
        if (n.Container == "Stack") Line("for (int i = count - 1; i >= 0; --i) v.Push(values[i]);");
    }
}
