using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SmartPackager.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static SmartPackager.Schema.SchemaModel;

namespace SmartPackager.Generator;

[Generator(LanguageNames.CSharp)]
public sealed partial class PackGenerator : IIncrementalGenerator
{
    private static void Generate(SourceProductionContext output, Compilation compilation,
        System.Collections.Immutable.ImmutableArray<AdditionalText> baselines,
        System.Collections.Immutable.ImmutableArray<SimpleNameSyntax> calls,
        System.Collections.Immutable.ImmutableArray<(INamedTypeSymbol Type, AttributeData Marker)> adapters)
    {
        var roots = new SortedDictionary<string, Node>(StringComparer.Ordinal);
        var model = new SchemaModel(compilation, output.ReportDiagnostic);
        foreach (var adapter in adapters) model.RegisterAdapter(adapter.Type, adapter.Marker);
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
        var groups = Groups(compilation, model, module, roots);
        if (model.Failed) return;
        var local = AddCalls(output, compilation, model, roots, groups, calls, module);
        if (model.Failed) return;
        var manifest = new SchemaManifest();
        if (roots.Count == 0 && groups.Count == 0)
        {
            if (baselines.Length != 0) manifest.Emit(output, "SmartPackager", baselines);
            return;
        }
        model.Complete();
        var documents = Documents(compilation, model, roots, groups);
        if (model.Failed) return;
        foreach (var item in groups.Values.SelectMany(g => g)) item.RequireOperations(false);
        foreach (var root in roots.Values)
        {
            root.RequireOperations(false);
            model.PlanTree(new[] { root });
        }
        var reserved = new HashSet<string>(roots.Keys.Concat(groups.Keys).Select(name => "Codec_" + name), StringComparer.Ordinal);
        foreach (var item in model.Nodes)
        {
            if (item.EmitContext)
            {
                if (item.CodecArguments != null)
                    foreach (var arg in item.CodecArguments) reserved.Add("NestedCodec" + arg.Id);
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
        foreach (var pair in groups)
            if (reserved.Contains(pair.Key))
                model.Error(pair.Value[0].Symbol.Locations.FirstOrDefault(l => l.IsInSource),
                    pair.Key, "This group name conflicts with a generated member");
        if (model.Failed) return;
        model.Complete();
        var code = new StringBuilder(Emitter.Header);
        if (documents.Count != 0) code.AppendLine("using global::SmartPackager.Compatible;");
        var declarations = new StringBuilder();
        var emitter = new Emitter();
        emitter.Emit(model.Nodes);
        foreach (var pair in roots)
        {
            var n = pair.Value;
            string name = pair.Key;
            string desc = Literal(Describe(n));
            string visibility = !local.Contains(name) && Public(n.Symbol) ? "public" : "internal";
            if (visibility == "public")
                code.AppendLine($"[assembly: PackExport(typeof({n.Type}), typeof(global::SmartPackager.Generated.{module}), {Literal(name)}, {desc}, {n.Size}, PayloadLifetime.{n.Lifetime})]");
            declarations.AppendLine($$"""
                {{visibility}} static Codec_{{name}} {{name}} { get; } = new();
                {{visibility}} sealed class Codec_{{name}} : WireCodec<{{n.Type}}>
                {
                    internal Codec_{{name}}() { }
                    public override string Schema => {{desc}};
                    public override int FixedSize => {{n.Size}};
                    public override int MinimumSize => {{n.MinimumSize}};
                    public override PayloadLifetime Lifetime => PayloadLifetime.{{n.Lifetime}};
                    public override int Measure(ref MeasureContext c, {{n.Type}} v) => {{n.Measure("v")}};
                    public override void Write(ref WireWriter w, {{n.Type}} v) => {{n.Write("v")}}
                    public override {{n.Type}} Read(scoped ref WireReader r) => {{n.Read()}};
                """);
            EntryPoints(declarations, n);
            ReusePlan.Emit(declarations, n);
            if (documents.TryGetValue(name, out var document)) document.Emit(declarations);
            declarations.AppendLine("}");
        }
        foreach (var pair in groups)
            Group(declarations, pair.Key, pair.Value, documents.TryGetValue(pair.Key, out var plan) ? plan : null);
        code.AppendLine($"namespace SmartPackager.Generated {{ public static class {module} {{")
            .Append(declarations).Append(emitter).AppendLine("} }");
        output.AddSource("SmartPackager.g.cs", code.ToString());
        foreach (var pair in roots) manifest.Root(local.Contains(pair.Key) ? "local/" + pair.Value.Type : "root/" + pair.Key, pair.Value);
        foreach (var pair in groups)
            for (int i = 0; i < pair.Value.Length; ++i)
                manifest.Root("group/" + pair.Key + "/" + i, pair.Value[i]);
        foreach (var document in documents.Values) document.Manifest(manifest);
        manifest.Emit(output, "SmartPackager", baselines);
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
