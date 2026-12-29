using SmartPackager.Schema;
using System;
using System.Linq;
using System.Text;
using static SmartPackager.Schema.SchemaModel;

namespace SmartPackager.Generator;

internal sealed partial class DocumentPlan
{
    private void Line(string text) => code.AppendLine(text);
    private static string Save(Node n, string value) => $"Save{n.Id}(d, {value});";
    private static string Load(Node n, string index) => $"Load{n.Id}(ref d, {index})";

    internal void Emit(StringBuilder destination)
    {
        Line($"public CompatibleCodec<{root.Type}> Compatible => Document.Instance;");
        Line("private static class Document {");
        Line($"internal static readonly CompatibleCodec<{root.Type}> Instance = new(new DocType[] {{");
        foreach (var n in nodes) Descriptor(n);
        Line($"}}, Save{root.Id}, Load{root.Id});");
        foreach (var n in nodes) WriteValue(n);
        foreach (var n in nodes.Concat(conversions.Values.SelectMany(l => l.Select(c => c.From))).Distinct()) ReadValue(n);
        Line("}");
        destination.Append(code);
    }

    private void WriteValue(Node n)
    {
        Line($"private static void Save{n.Id}(DocumentWriter d, {n.Type} v) {{");
        Line("d.Enter(); try {");
        bool constructed = n.Constructor != null || Atom(n);
        if (Reference(n)) Line($"if (!d.Begin<{n.Type}>(v, {(constructed ? "true" : "false")})) return;");
        if (Atom(n))
        {
            if (n.NeedsMeasureContext) Line("MeasureContext c = default;");
            Line($"int length = {n.Measure("v")};");
            if (n.Size < 0) Line("d.Int(length);");
            Line("var w = new WireWriter(d.Space(length));");
            Line(n.Write("v"));
            Line("w.AssertSize(length);");
        }
        else if (n.Shape == Shape.Object)
        {
            Line("int start;");
            foreach (var m in n.Members)
            {
                Line("start = d.Field();");
                Line(Save(Storage(m.Type), m.Access("v")));
                Line("d.FinishField(start);");
            }
        }
        else if (n.Shape == Shape.Nullable)
        {
            Line("d.Tag(v.HasValue ? 1 : 0);");
            Line("if (v.HasValue) " + Save(n.Item!, "v.Value"));
        }
        else if (n.Shape == Shape.Union)
        {
            Line("if (v is null) { d.Case(0); return; }");
            foreach (var arm in n.Alternatives)
            {
                Line($"if (((object)v).GetType() == typeof({arm.Value.Type})) {{ d.Case({arm.Key});");
                Line(Save(arm.Value, $"({arm.Value.Type})v") + " return; }");
            }
            Line("throw new InvalidDataException(\"Undeclared union member.\");");
        }
        else SaveCollection(n);
        if (Reference(n) && constructed) Line("d.Complete(v);");
        Line("} finally { d.Exit(); } }");
    }

    private void ReadValue(Node n)
    {
        Line($"private static {n.Type} Load{n.Id}(ref DocumentReader d, int s) {{");
        Line("d.Enter(); try {");
        if (Reference(n)) Line($"if (!d.Begin<{n.Type}>(out var v, out int slot)) return v;");
        else Line($"{n.Type} v;");
        if (Atom(n))
        {
            string target = Numeric(n) ? ", " + Literal(n.Type) : "";
            Line($"var r = new WireReader(d.Atom(s{target}), d.RemainingCollectionBytes);");
            Line($"v = {n.Read()};");
            Line("r.Finish(); d.ChargeAtom(r.RemainingCollectionBytes);");
        }
        else if (n.Shape == Shape.Object) ReadRecord(n);
        else if (n.Shape == Shape.Nullable)
            Line($"v = d.Tag() == 0 ? null : {Load(n.Item!, "d.Child(s)")};");
        else if (n.Shape == Shape.Union)
        {
            Line("ushort tag = d.Case(); switch (tag) { case 0: return null;");
            foreach (var arm in n.Alternatives)
            {
                Line($"case {arm.Key}: v = {Load(arm.Value, "d.Alternative(s, tag)")};");
                Line($"if (v is null || ((object)v).GetType() != typeof({arm.Value.Type})) throw new InvalidDataException(\"Union case mismatch.\"); break;");
            }
            Line("default: throw new InvalidDataException(\"Invalid document case.\"); }");
        }
        else LoadCollection(n);
        if (Reference(n)) Line("d.End(slot, v);");
        Line("return v; } finally { d.Exit(); } }");
    }

    private void ReadRecord(Node n)
    {
        if (n.Constructor == null)
        {
            Line(n.IsReference ? $"v = {n.Allocate}; d.Register(slot, v);" : "v = default;");
        }
        for (int i = 0; i < n.Members.Count; ++i)
        {
            var m = n.Members[i];
            Line($"{m.Type.Type} m{i} = {(defaults.TryGetValue(m, out var value) ? value : "default")};");
        }
        Line("foreach (var field in d.Fields(s)) { int end = d.FieldEnd(); switch (field.Target) {");
        for (int i = 0; i < n.Members.Count; ++i)
        {
            var m = n.Members[i];
            Line($"case {i}:");
            if (conversions.TryGetValue(m, out var list))
                for (int j = 0; j < list.Count; ++j)
                {
                    var (from, converter) = list[j];
                    Line($"if (field.Converter == {j + 1}) {{ m{i} = {converter}.Convert({Load(from, "field.SourceType")}); break; }}");
                }
            Line($"m{i} = {Load(Storage(m.Type), "field.SourceType")}; break;");
        }
        Line("default: d.Skip(end); break; } d.FinishField(end); }");
        if (n.Constructor != null)
        {
            string args = string.Join(", ", n.Constructor.Select(i => "m" + i));
            Line(n.Tuple ? $"v = ({args});" : $"v = new {n.Type}({args});");
        }
        for (int i = 0; i < n.Members.Count; ++i)
            if (n.Constructor?.Contains(i) != true) Line($"{n.Members[i].Access("v")} = m{i};");
    }
}
