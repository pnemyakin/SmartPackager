using System.Linq;

namespace SmartPackager.Schema;

internal sealed partial class Emitter
{
    private void MeasureUnion(Node n)
    {
        Line("if (v is null) return 2;");
        foreach (var arm in n.Alternatives)
            Line($"if (((object)v).GetType() == typeof({arm.Value.Type})) return 2 + {arm.Value.Measure("((" + arm.Value.Type + ")v)")};");
        Line("throw new InvalidDataException(\"Undeclared union member.\");");
    }

    private void WriteUnion(Node n)
    {
        Line("var tag = w.Take(2);");
        Line("if (v is null) { tag.Clear(); return; }");
        foreach (var arm in n.Alternatives)
        {
            Line($"if (((object)v).GetType() == typeof({arm.Value.Type})) {{");
            Line($"BinaryPrimitives.WriteUInt16LittleEndian(tag, {arm.Key});");
            Line(arm.Value.Write($"(({arm.Value.Type})v)"));
            Line("return; }");
        }
        Line("throw new InvalidDataException(\"Undeclared union member.\");");
    }

    private void ReadUnion(Node n)
    {
        Line("switch (BinaryPrimitives.ReadUInt16LittleEndian(r.Take(2))) { case 0: return null;");
        foreach (var arm in n.Alternatives)
        {
            Line($"case {arm.Key}: {{ var value = {arm.Value.Read()};");
            Line($"if (value is null || ((object)value).GetType() != typeof({arm.Value.Type})) throw new InvalidDataException(\"Union case mismatch.\");");
            Line("return value; }");
        }
        Line("default: throw new InvalidDataException(\"Unknown union tag.\"); }");
    }

    // Consume in wire order, then construct in parameter order. A reference slot
    // reserved up front keeps indices stable while nested values are read.
    private void Construct(Node n, bool block, bool tree)
    {
        bool tracked = n.IsReference && !tree;
        if (tracked) Line("int slot = r.ReserveInstance();");
        int offset = 0;
        for (int i = 0; i < n.Members.Count; ++i)
        {
            var field = n.Members[i].Type;
            string read = field.IsBlock
                ? ReadBlock(field, block ? $"block.Slice({offset})" : $"r.Take({field.Size})")
                : field.Read(tree);
            Line($"{field.Type} member{i} = {read};");
            if (block) offset += field.Size;
        }
        string parameters = string.Join(", ", n.Constructor!.Select(i => "member" + i));
        string invocation = n.Tuple ? $"({parameters})" : $"new {n.Type}({parameters})";
        Line($"{(n.IsReference ? "" : n.Type + " ")}v = {invocation};");
        if (tracked) Line("r.CompleteInstance(slot, v);");
        for (int i = 0; i < n.Members.Count; ++i)
            if (!n.Constructor.Contains(i))
                Line($"{n.Members[i].Access("v")} = member{i};");
    }
}
