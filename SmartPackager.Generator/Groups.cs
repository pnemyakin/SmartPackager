using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SmartPackager.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static System.Globalization.CultureInfo;
using static SmartPackager.Schema.SchemaModel;

namespace SmartPackager.Generator;

public sealed partial class PackGenerator
{
    private static SortedDictionary<string, Node[]> Groups(Compilation compilation, SchemaModel model,
        string module, SortedDictionary<string, Node> roots)
    {
        var result = new SortedDictionary<string, Node[]>(StringComparer.Ordinal);
        foreach (var a in compilation.Assembly.GetAttributes())
        {
            if (a.AttributeClass?.ToDisplayString() != "SmartPackager.PackGroupAttribute") continue;
            var location = a.ApplicationSyntaxReference?.GetSyntax().GetLocation();
            if (a.ConstructorArguments.Length != 2 || a.ConstructorArguments[0].Value is not string name ||
                !SyntaxFacts.IsValidIdentifier(name) || SyntaxFacts.GetKeywordKind(name) != SyntaxKind.None ||
                name == module || roots.ContainsKey(name) || result.ContainsKey(name) ||
                a.ConstructorArguments[1].Kind != TypedConstantKind.Array || a.ConstructorArguments[1].IsNull ||
                a.ConstructorArguments[1].Values.Length < 2 ||
                a.ConstructorArguments[1].Values.Any(t => t.Value is not ITypeSymbol))
            {
                model.Error(location, "PackGroup", "Specify a unique C# identifier and at least two closed types");
                continue;
            }
            var elements = a.ConstructorArguments[1].Values.Select((t, i) =>
                model.Add((ITypeSymbol)t.Value!, location, name + "[" + i.ToString(InvariantCulture) + "]")).ToArray();
            if (elements.Sum(t => (long)Math.Max(0, t.Size)) > int.MaxValue)
                model.Error(location, name, "Group exceeds Int32.MaxValue");
            result.Add(name, elements);
        }
        return result;
    }

    private static void Group(StringBuilder code, string name, Node[] nodes, DocumentPlan? document)
    {
        string visibility = nodes.All(n => Public(n.Symbol)) ? "public" : "internal";
        string parameters = string.Join(", ", nodes.Select((n, i) => n.Type + " arg" + i));
        string values = string.Join(", ", nodes.Select((_, i) => "arg" + i));
        string outputs = string.Join(", ", nodes.Select((n, i) => "out " + n.Type + " arg" + i));
        string schema = "SP4/group/" + string.Concat(nodes.Select(n =>
        {
            string s = Describe(n);
            return s.Length.ToString(InvariantCulture) + ":" + s;
        }));
        int length = nodes.Any(n => n.Size < 0) ? -1 : nodes.Sum(n => n.Size);
        bool canTuple = nodes.All(n => !n.Symbol.IsRefLikeType);
        string tuple = "(" + string.Join(", ", nodes.Select(n => n.Type)) + ")";
        string contract = canTuple ? $" : WireCodec<{tuple}>" : "";
        string modifier = canTuple ? "override " : "";
        code.AppendLine($$"""
            {{visibility}} static Codec_{{name}} {{name}} { get; } = new();
            {{visibility}} sealed class Codec_{{name}}{{contract}}
            {
                internal Codec_{{name}}() { }
                public {{modifier}}string Schema => {{Literal(schema)}};
                public {{modifier}}int FixedSize => {{length}};
                public int Size({{parameters}})
                {
            """);
        if (nodes.Any(n => n.NeedsMeasureContext)) code.AppendLine("MeasureContext c = default;");
        code.AppendLine("return checked(" + string.Join(" + ", nodes.Select((n, i) => n.Measure("arg" + i))) + "); }");
        code.AppendLine($$"""
            public byte[] Pack({{parameters}})
            {
                var bytes = GC.AllocateUninitializedArray<byte>(Size({{values}}));
                if (Pack(bytes, {{values}}) != bytes.Length) throw new InvalidDataException("Group size changed.");
                return bytes;
            }
            public int Pack(Span<byte> destination, {{parameters}})
            {
                var w = new WireWriter(destination);
            """);
        for (int i = 0; i < nodes.Length; ++i) code.AppendLine(nodes[i].Write("arg" + i));
        code.AppendLine($$"""
                return w.Position;
            }
            public void Unpack(ReadOnlySpan<byte> message, {{outputs}}, long maxCollectionBytes = WireReader.DefaultCollectionBytes)
            {
                var r = new WireReader(message, maxCollectionBytes);
            """);
        for (int i = 0; i < nodes.Length; ++i) code.AppendLine($"{nodes[i].Type} result{i} = {nodes[i].Read()};");
        code.AppendLine("r.Finish();");
        for (int i = 0; i < nodes.Length; ++i) code.AppendLine($"arg{i} = result{i};");
        code.AppendLine("}");
        if (canTuple)
        {
            var lifetimes = nodes.Select(n => n.Lifetime).Where(l => l != Lifetime.Independent).Distinct().ToArray();
            var lifetime = lifetimes.Length == 0 ? Lifetime.Independent : lifetimes.Length == 1 ? lifetimes[0] : Lifetime.Unknown;
            code.AppendLine($"public override PayloadLifetime Lifetime => PayloadLifetime.{lifetime};");
            code.AppendLine($"public override int Measure(ref MeasureContext c, {tuple} v) => checked(" +
                string.Join(" + ", nodes.Select((n, i) => n.Measure("v.Item" + (i + 1)))) + ");");
            code.AppendLine($"public override void Write(ref WireWriter w, {tuple} v) {{");
            for (int i = 0; i < nodes.Length; ++i) code.AppendLine(nodes[i].Write("v.Item" + (i + 1)));
            code.AppendLine("}");
            code.AppendLine($"public override {tuple} Read(scoped ref WireReader r) => (" +
                string.Join(", ", nodes.Select(n => n.Read())) + ");");
        }
        document?.Emit(code);
        code.AppendLine("}");
    }
}
