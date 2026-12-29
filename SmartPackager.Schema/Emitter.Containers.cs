using System;
using static System.Globalization.CultureInfo;

namespace SmartPackager.Schema;

internal sealed partial class Emitter
{
    private static string AsText(Node n) => n.Symbol.Name == "Uri" ? "WireScalar.UriText(v)" : "v?.ToString()";

    internal static bool Indexed(Node n) => n.Key != null || n.Container is "HashSet" or "SortedSet";
    internal static bool Sorted(Node n) => n.Container is "SortedSet" or "SortedDictionary";
    internal static string Comparer(Node n) => $"WireCollections.{(Sorted(n) ? "Ordering" : "Equality")}<{(n.Key ?? n.Item!).Type}>";
    private static string Extent(Node n) => n.IsReference ? "v.Count" : "v.Length";
    private static string Items(Node n) => n.IsReference ? "v" : "v.Span";

    private void StartContainer(Node n, bool measure)
    {
        if (n.IsReference)
        {
            Line($"if (v != null && v.GetType() != typeof({n.Type})) throw new InvalidDataException(\"Unexpected collection subtype.\");");
            Line(measure ? "if (!c.Begin(v, out int size)) return size;" : "if (!w.Begin(v)) return;");
        }
        else if (measure) Line("int size = 0;");
        Line($"{(measure ? "c" : "w")}.Reserve({Extent(n)});");
    }

    private void MeasureContainer(Node n)
    {
        StartContainer(n, true);
        var item = n.Item!;
        Line("size += 4;");
        if (Indexed(n))
        {
            Line($"{Comparer(n)}(v.Comparer);");
            Line("size++;");
        }
        long width = (long)Math.Max(0, item.Size) + Math.Max(0, n.Key?.Size ?? 0);
        if (width > 0) Line($"size += (int)({Extent(n)} * {width.ToString(InvariantCulture)}L);");
        if (item.Size < 0 || n.Key?.Size < 0)
        {
            Line($"foreach (var entry in {Items(n)}) {{");
            if (n.Key?.Size < 0) Line($"size += {n.Key.Measure("entry.Key")};");
            if (item.Size < 0) Line($"size += {item.Measure(n.Key == null ? "entry" : "entry.Value")};");
            Line("}");
        }
        if (n.IsReference) Line("c.End();");
        Line("return size;");
    }

    private void WriteContainer(Node n)
    {
        StartContainer(n, false);
        if (Indexed(n)) Line($"w.Take(1)[0] = {Comparer(n)}(v.Comparer);");
        Line($"w.Int32({Extent(n)});");
        Line($"foreach (var entry in {Items(n)}) {{");
        if (n.Key != null) Line(n.Key.Write("entry.Key"));
        Line(n.Item!.Write(n.Key == null ? "entry" : "entry.Value"));
        Line("}");
        if (n.IsReference) Line("w.End();");
    }

    private void ReadContainer(Node n)
    {
        var item = n.Item!;
        if (n.IsReference) Line($"if (!r.Begin<{n.Type}>(out var v)) return v;");
        if (Indexed(n)) Line($"var comparer = {Comparer(n)}(r.Take(1)[0]);");
        Line("int count = r.Int32();");
        int min = (int)Math.Min(int.MaxValue, (long)item.MinimumSize + (n.Key?.MinimumSize ?? 0));
        if (Indexed(n))
        {
            string entry = n.Key == null ? item.Type : $"global::System.Collections.Generic.KeyValuePair<{n.Key.Type},{item.Type}>";
            Line($"WireCollections.ReserveIndex<{entry}>(ref r, count, {min}, {(Sorted(n) ? "true" : "false")});");
        }
        else Line($"r.ReserveCollection<{item.Type}>(count, {min});");
        if (!n.IsReference)
        {
            Line($"var values = global::System.GC.AllocateUninitializedArray<{item.Type}>(count);");
            Line($"for (int i = 0; i < count; ++i) values[i] = {item.Read()};");
            Line($"return new {n.Type}(values);");
            return;
        }

        string args = Sorted(n) ? "comparer" : Indexed(n) ? "count, comparer" : "count";
        if (n.Container == "Stack")
        {
            // Stack enumeration is top first. Charge both the stack and temporary
            // array and register the stack before decoding its possibly cyclic items.
            Line($"r.ChargeStorage<{item.Type}>(count);");
            Line($"var values = global::System.GC.AllocateUninitializedArray<{item.Type}>(count);");
        }
        Line($"v = new {n.Type}({args});");
        Line("r.Register(v);");
        Line("for (int i = 0; i < count; ++i) {");
        if (n.Key != null)
        {
            Line($"var key = {n.Key.Read()};");
            if (n.Key.IsReference || n.Key.Shape == Shape.Nullable)
                Line("if (key is null) throw new InvalidDataException(\"Null map key.\");");
            Line("if (v.ContainsKey(key)) throw new InvalidDataException(\"Duplicate map key.\");");
            Line($"v.Add(key, {item.Read()});");
        }
        else if (n.Container == "Queue") Line($"v.Enqueue({item.Read()});");
        else if (n.Container == "Stack") Line($"values[i] = {item.Read()};");
        else Line($"if (!v.Add({item.Read()})) throw new InvalidDataException(\"Duplicate set entry.\");");
        Line("}");
        if (n.Container == "Stack") Line("for (int i = count - 1; i >= 0; --i) v.Push(values[i]);");
        Line("r.End();");
        Line("return v;");
    }
}
