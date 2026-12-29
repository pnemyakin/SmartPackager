using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using SmartPackager.Generator;
using System.Text;

// Keep the driver alive across edits, as the IDE does. Only the original
// source trees belong to the next input compilation.
internal static class Incremental
{
    internal static void Verify(IEnumerable<MetadataReference> references)
    {
        var trees = new Dictionary<string, SyntaxTree>();
        var app = CSharpCompilation.Create("UserApp", references: references,
            options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        GeneratorDriver driver = Fresh();
        int edits = 0;

        void Edit(string file, string? code)
        {
            if (code == null)
            {
                app = app.RemoveSyntaxTrees(trees[file]);
                trees.Remove(file);
                return;
            }
            var text = SourceText.From("using SmartPackager;\n" + code, Encoding.UTF8);
            if (trees.TryGetValue(file, out var old))
            {
                var next = old.WithChangedText(text);
                app = app.ReplaceSyntaxTree(old, next);
                trees[file] = next;
            }
            else
            {
                var next = CSharpSyntaxTree.ParseText(text, path: file + ".cs");
                app = app.AddSyntaxTrees(next);
                trees.Add(file, next);
            }
        }

        static GeneratorDriver Fresh() => CSharpGeneratorDriver.Create(new PackGenerator());
        static string Sources(GeneratorDriver d) => string.Join("\n", d.GetRunResult().GeneratedTrees
            .OrderBy(t => t.FilePath, StringComparer.Ordinal).Select(t => t.ToString()));
        static string? Manifest(GeneratorDriver d) => d.GetRunResult().GeneratedTrees
            .SingleOrDefault(t => t.FilePath.EndsWith("SmartPackager.schema.g.cs", StringComparison.Ordinal))?.ToString();
        static string Details(IEnumerable<Diagnostic> errors) =>
            string.Join("\n", errors.Select(e => e.ToString()).OrderBy(e => e, StringComparer.Ordinal));

        string Check(string step, int? roots, params string[] expected)
        {
            ++edits;
            driver = driver.RunGeneratorsAndUpdateCompilation(app, out var output, out var diagnostics);
            var clean = Fresh().RunGenerators(app);
            var source = Sources(driver);
            if (driver.GetRunResult().Results.Any(r => r.Exception != null) ||
                source != Sources(clean) || Details(diagnostics) != Details(clean.GetRunResult().Diagnostics))
                throw new Exception($"{step}: incremental output diverged from a clean build. {Details(diagnostics)}");
            if (roots == null)
            {
                if (!diagnostics.Any(d => d.Id == "SP4001"))
                    throw new Exception($"{step}: expected a schema error. {Details(diagnostics)}");
                return source;
            }
            using var dll = new MemoryStream();
            var emit = output.Emit(dll);
            if (!emit.Success || diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error))
                throw new Exception($"{step}: {Details(diagnostics.Concat(emit.Diagnostics))}");
            if (source.Split(" : WireCodec<").Length != roots + 1 || expected.Any(token => !source.Contains(token)))
                throw new Exception($"{step}: unexpected codecs or layout");
            var reversed = app.RemoveAllSyntaxTrees().AddSyntaxTrees(app.SyntaxTrees.Reverse());
            if ((roots > 0 && Manifest(driver) == null) || Manifest(driver) != Manifest(Fresh().RunGenerators(reversed)))
                throw new Exception($"{step}: manifest depends on syntax tree order");
            return source;
        }

        const string api = """
            public static class Api
            {
                public static byte[] Send<T>(T value) => Encode(value);
                private static byte[] Encode<U>(U value) => Packager.Pack(value);
            }
            """;
        const string model = "public readonly record struct Id(int Value); public sealed class Point { public float X,Y,Z; }";
        const string first = "class Calls { public byte[] Run() => Api.Send(new Point()); }";
        const string second = "class Calls { public byte[] Run() => Api.Send(new Id(200)); }";
        const string both = "class Calls { public void Run() { Api.Send(new Id(200)); Api.Send(new Point()); } }";
        const string adapter = """
            [PackAs<Id, ushort>(version: 1)]
            static class Adapter
            {
                public static ushort ToWire(Id v) => checked((ushort)v.Value);
                public static Id FromWire(ushort value) => new Id(value);
            }
            """;

        Edit("Api", api);
        Edit("Model", model);
        Edit("Calls", first);
        var original = Check("initial", 1, "WireCodec<global::Point>");
        Edit("Calls", second);
        var plain = Check("caller only", 1, "WireCodec<global::Id>", "FixedSize => 4");
        Edit("Calls", both);
        Check("two requests", 2, "WireCodec<global::Id>", "WireCodec<global::Point>");
        Edit("Format", adapter);
        var mapped = Check("add adapter", 2, "global::Adapter:1:", "FixedSize => 2");
        Edit("Format", adapter.Replace("version: 1", "version: 3"));
        Check("change version", 2, "global::Adapter:3:");
        Edit("Format", adapter.Replace("FromWire", "OldName"));
        Check("invalid signature", null);
        Edit("Format", adapter);
        if (mapped != Check("fix adapter", 2)) throw new Exception("Stale adapter diagnostic");
        Edit("Format", null);
        Edit("Calls", second);
        if (plain != Check("remove adapter", 1)) throw new Exception("Stale adapter code");
        Edit("Calls", null);
        Check("missing caller", null);
        Edit("Calls", first);
        if (original != Check("restore caller", 1)) throw new Exception("Stale caller");
        Edit("Model", model.Replace("X,Y,Z", "X,Y,Z,W"));
        Check("change model", 1, "block.Slice(12)");
        Edit("Model", model);
        Edit("Root", """[assembly: PackRoot(typeof(Point), "PointCodec")]""");
        Check("explicit root", 1, "PackExport(", "UserAppPacks.PointCodec");
        Edit("Root", null);
        if (original != Check("remove root", 1)) throw new Exception("Stale explicit root");
        const string body = """
            [PackBody<Point>]
            static class Body
            {
                public static int Measure(ref MeasureContext c, Point p, WireCodec<Id> id) => id.FixedSize;
                public static void Write(ref WireWriter w, Point p, WireCodec<Id> id) => id.Write(ref w, new Id((int)p.X));
                public static void Read(ref WireReader r, Point p, WireCodec<Id> id) => p.X = id.Read(ref r).Value;
            }
            """;
        Edit("Body", body);
        var custom = Check("add body", 2, "body:global::Point", "global::Body:1:fill", "FixedSize => 4");
        Edit("Format", adapter);
        Check("change body child", 2, "global::Adapter:1:", "FixedSize => 2");
        Edit("Body", body.Replace("void Read", "void Restore"));
        Check("missing body reader", null);
        Edit("Format", null);
        Edit("Body", body);
        if (custom != Check("restore body", 2)) throw new Exception("Stale nested body schema");
        Edit("Body", null);
        if (original != Check("remove body", 1)) throw new Exception("Stale PackBody");
        Edit("Api", api.Replace("Packager.Pack(value)", "Packager.Pack(new U[] { value })"));
        Check("change type argument", 1, "WireCodec<global::Point[]>");
        Edit("Api", api);
        Edit("Calls", "class Calls { public void Run<T>(T v) => Api.Send(v); public void Test() => Api.Send(1); }");
        Check("mixed unresolved", null);
        Edit("Calls", both);
        Edit("Format", adapter);
        if (mapped != Check("restore both", 2)) throw new Exception("Stale mixed request");
        Edit("Api", null);
        Edit("Calls", "class Reader { public Point Read(byte[] data) => Packager.Unpack<Point>(data); }");
        Check("read only", 1, "WireCodec<global::Point>");
        Edit("Calls", "class Reader { public string Description => nameof(Packager.Create); }");
        Check("remove last request", 0);
        Edit("Calls", "class App { public byte[] Post() => Packager.Pack((A: 1, B: new Id(2))); }");
        var tuple = Check("tuple", 1);
        Edit("Calls", "class App { public byte[] Post() => Packager.Pack((B: 1, A: new Id(2))); }");
        if (tuple != Check("rename tuple", 1)) throw new Exception("Tuple labels leaked into the codec");
        Console.WriteLine($"PASS {edits} incremental snapshots, matching clean builds and stable manifests");
    }
}
