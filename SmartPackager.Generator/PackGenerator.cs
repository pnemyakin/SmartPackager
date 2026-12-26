using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SmartPackager.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static SmartPackager.Schema.SchemaModel;

namespace SmartPackager.Generator;

[Generator(LanguageNames.CSharp)]
public sealed class PackGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context) =>
        context.RegisterSourceOutput(context.CompilationProvider, Generate);

    private static void Generate(SourceProductionContext output, Compilation compilation)
    {
        var roots = new SortedDictionary<string, Node>(StringComparer.Ordinal);
        var model = new SchemaModel(compilation, output.ReportDiagnostic);
        string module = new string(compilation.AssemblyName!.Select(c => SyntaxFacts.IsIdentifierPartCharacter(c) ? c : '_').ToArray()) + "Packs";
        if (!SyntaxFacts.IsIdentifierStartCharacter(module[0])) module = "_" + module;
        foreach (var a in compilation.Assembly.GetAttributes())
        {
            if (a.AttributeClass?.ToDisplayString() != "SmartPackager.PackRootAttribute") continue;
            var location = a.ApplicationSyntaxReference?.GetSyntax(output.CancellationToken).GetLocation();
            if (a.ConstructorArguments.Length != 2 || !(a.ConstructorArguments[0].Value is ITypeSymbol type) ||
                !(a.ConstructorArguments[1].Value is string name) || !SyntaxFacts.IsValidIdentifier(name) ||
                SyntaxFacts.GetKeywordKind(name) != SyntaxKind.None || name == module || roots.ContainsKey(name))
            {
                model.Error(location, "PackRoot", "Specify a closed type and a unique C# identifier");
                continue;
            }
            roots.Add(name, model.Add(type, location, name));
        }
        if (roots.Count == 0 || model.Failed) return;
        foreach (var root in roots.Values)
        {
            root.RequireOperations(false);
            model.PlanTree(new[] { root });
        }
        var reserved = new HashSet<string>(roots.Keys.Select(name => "Codec_" + name), StringComparer.Ordinal);
        foreach (var item in model.Nodes)
        {
            if (item.EmitContext)
            {
                reserved.Add("Write" + item.Id);
                reserved.Add("Read" + item.Id);
                if (item.Size < 0) reserved.Add("Size" + item.Id);
            }
            if (item.IsBlock && item.Shape == Shape.Object)
            {
                reserved.Add("WriteBlock" + item.Id);
                reserved.Add("ReadBlock" + item.Id);
            }
            if (item.EmitTree)
            {
                reserved.Add("SizeTree" + item.Id);
                reserved.Add("WriteTree" + item.Id);
                reserved.Add("ReadTree" + item.Id);
            }
            foreach (var field in item.Members.Where(m => m.Private)) reserved.Add(field.Accessor);
        }
        foreach (var pair in roots)
            if (reserved.Contains(pair.Key))
                model.Error(pair.Value.Symbol.Locations.FirstOrDefault(l => l.IsInSource),
                    pair.Key, "This root name conflicts with a generated member");
        if (model.Failed) return;
        model.Complete();
        var code = new StringBuilder(Emitter.Header);
        var declarations = new StringBuilder();
        var emitter = new Emitter();
        emitter.Emit(model.Nodes);
        foreach (var pair in roots)
        {
            var n = pair.Value;
            string name = pair.Key;
            string desc = Literal(Describe(n));
            string visibility = Public(n.Symbol) ? "public" : "internal";
            if (visibility == "public")
                code.AppendLine($"[assembly: PackExport(typeof({n.Type}), typeof(global::SmartPackager.Generated.{module}), {Literal(name)}, {desc}, {n.Size}, PayloadLifetime.{n.Lifetime})]");
            declarations.AppendLine($$"""
                {{visibility}} static Codec_{{name}} {{name}} { get; } = new();
                {{visibility}} sealed class Codec_{{name}} : WireCodec<{{n.Type}}>
                {
                    internal Codec_{{name}}() { }
                    public override string Schema => {{desc}};
                    public override int FixedSize => {{n.Size}};
                    public override PayloadLifetime Lifetime => PayloadLifetime.{{n.Lifetime}};
                    public override int Measure(ref MeasureContext c, {{n.Type}} v) => {{n.Measure("v")}};
                    public override void Write(ref WireWriter w, {{n.Type}} v) => {{n.Write("v")}}
                    public override {{n.Type}} Read(scoped ref WireReader r) => {{n.Read()}};
                """);
            EntryPoints(declarations, n);
            declarations.AppendLine("}");
        }
        code.AppendLine($"namespace SmartPackager.Generated {{ public static class {module} {{")
            .Append(declarations).Append(emitter).AppendLine("} }");
        output.AddSource("SmartPackager.g.cs", code.ToString());
    }

    // Each public root is also a WireCodec<T>. The composable methods keep
    // accepting the caller's context. These entry points always start a message.
    private static void EntryPoints(StringBuilder code, Node n)
    {
        string type = n.Type;
        if (!n.NeedsMeasureContext)
            code.AppendLine($"public override int Size({type} value) => {n.Measure("value")};");
        else
            code.AppendLine($$"""
                public override int Size({{type}} value)
                {
                    MeasureContext c = default;
                    return {{n.Measure("value", true)}};
                }
                """);

        if (n.IsBlock)
        {
            code.AppendLine($$"""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public override int Pack({{type}} value, Span<byte> destination)
                {
                    if (destination.Length < {{n.Size}}) throw new InvalidDataException("Insufficient output space.");
                    {{Emitter.WriteBlock(n, "value", "destination")}}
                    return {{n.Size}};
                }
                public override byte[] Pack({{type}} value)
                {
                    var bytes = global::System.GC.AllocateUninitializedArray<byte>({{n.Size}});
                    {{Emitter.WriteBlock(n, "value", "bytes.AsSpan()")}}
                    return bytes;
                }
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public override {{type}} Unpack(ReadOnlySpan<byte> message)
                {
                    if (message.Length != {{n.Size}}) throw new InvalidDataException("Codec size mismatch.");
                    return {{Emitter.ReadBlock(n, "message")}};
                }
                public override {{type}} Unpack(ReadOnlySpan<byte> message, long maxCollectionBytes)
                {
                    global::System.ArgumentOutOfRangeException.ThrowIfNegative(maxCollectionBytes);
                    return Unpack(message);
                }
                """);
            return;
        }

        string check = n.Size >= 0 ? $"w.AssertSize({n.Size});" : "";
        string length = n.Size >= 0 ? n.Measure("value") : "Size(value)";
        // Keep a large writer whole for both Pack overloads. Embedding it
        // inside allocation + measurement can exhaust the inlining budget
        // half way through a composite DTO in NativeAOT.
        if (n.Shape == Shape.Object && n.Members.Any(m => m.Type.Size < 0))
            code.AppendLine("[MethodImpl(MethodImplOptions.NoInlining)]");
        code.AppendLine($$"""
            public override int Pack({{type}} value, Span<byte> destination)
            {
                var w = new WireWriter(destination);
                {{n.Write("value", true)}}
                {{check}}
                return w.Position;
            }
            public override byte[] Pack({{type}} value)
            {
                var bytes = global::System.GC.AllocateUninitializedArray<byte>({{length}});
                if (Pack(value, bytes) != bytes.Length)
                    throw new InvalidDataException("Size changed during serialization.");
                return bytes;
            }
            public override {{type}} Unpack(ReadOnlySpan<byte> message)
            {
                var r = new WireReader(message);
                var value = {{n.Read(true)}};
                r.Finish();
                return value;
            }
            public override {{type}} Unpack(ReadOnlySpan<byte> message, long maxCollectionBytes)
            {
                var r = new WireReader(message, maxCollectionBytes);
                var value = {{n.Read(true)}};
                r.Finish();
                return value;
            }
            """);
    }
}
