namespace SmartPackager.Schema;

internal sealed partial class Emitter
{
    private static Node Integer(Node n) => n.Uncompressed!.Item ?? n.Uncompressed;
    private static string EncodeNumber(Node n, string value) =>
        n.Packing == "PackZigZag" ? $"WireNumbers.ZigZag({value})" :
            Integer(n).Size == 4 ? $"unchecked((uint){value})" : $"unchecked((ulong){value})";

    private static string DecodeNumber(Node n)
    {
        var item = Integer(n);
        string read = $"WireNumbers.Read(ref r, {item.Size * 8})";
        if (n.Packing == "PackZigZag") read = $"WireNumbers.Signed({read})";
        return $"unchecked(({item.Type}){read})";
    }

    private void MeasureCompact(Node n)
    {
        if (!n.IsReference)
        {
            Line($"return WireNumbers.Size({EncodeNumber(n, "v")});");
            return;
        }
        Line("if (!c.Begin(v, out int size)) return size;");
        Line("c.Reserve(v.Length); size += 4;");
        if (n.Packing == "PackBits") Line("size += (v.Length + 7) >> 3;");
        else Line($"foreach (var value in v) size += WireNumbers.Size({EncodeNumber(n, "value")});");
        Line("c.End(); return size;");
    }

    private void WriteCompact(Node n)
    {
        if (n.Packing == "PackRange") Line($"WireNumbers.WriteRange(ref w, v, {n.RangeArguments});");
        else if (!n.IsReference) Line($"WireNumbers.Write(ref w, {EncodeNumber(n, "v")});");
        else
        {
            Line("if (!w.Begin(v)) return;");
            Line("w.Reserve(v.Length); w.Int32(v.Length);");
            if (n.Packing == "PackBits") Line("WireNumbers.WriteBits(ref w, v);");
            else Line($"foreach (var value in v) WireNumbers.Write(ref w, {EncodeNumber(n, "value")});");
            Line("w.End();");
        }
    }

    private void ReadCompact(Node n)
    {
        if (n.Packing == "PackRange") Line($"return ({n.Type})WireNumbers.ReadRange(ref r, {n.RangeArguments});");
        else if (!n.IsReference) Line($"return {DecodeNumber(n)};");
        else
        {
            Line($"if (!r.Begin<{n.Type}>(out var v)) return v;");
            Line("int count = r.Int32();");
            if (n.Packing == "PackBits") Line("v = WireNumbers.ReadBits(ref r, count);");
            else
            {
                string type = Integer(n).Type;
                Line($"r.ReserveCollection<{type}>(count, 1); v = new {type}[count];");
                Line($"for (int i = 0; i < count; ++i) v[i] = {DecodeNumber(n)};");
            }
            Line("r.Register(v); r.End(); return v;");
        }
    }
}
