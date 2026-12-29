using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SmartPackager.Generator;

var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
    .Select(p => MetadataReference.CreateFromFile(p)).ToArray();
const string Header = "using SmartPackager;\nusing SmartPackager.Automatic;\nusing System.Collections.Generic;\n";
const string Root = "[assembly: PackRoot(typeof(Root), \"Test\")]\n";

int rejections = 0;
string lastManifest = "";
(string Code, MetadataReference? Image) Compile(string name, string input, string? error = null, MetadataReference? other = null, string? baseline = null)
{
    var tree = CSharpSyntaxTree.ParseText(Header + input, path: name + ".cs");
    var compilation = CSharpCompilation.Create(name, [tree], other == null ? references : references.Append(other),
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, optimizationLevel: OptimizationLevel.Release));
    GeneratorDriver driver = CSharpGeneratorDriver.Create(new PackGenerator());
    if (baseline != null) driver = driver.AddAdditionalTexts([new Baseline(baseline)]);
    driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var output, out var diagnostics);
    var result = driver.GetRunResult();
    if (result.Results.Any(r => r.Exception != null)) throw new InvalidOperationException(string.Join("\n", diagnostics));
    if (error != null)
    {
        string expected = baseline == null ? "SP4001" : "SP4002";
        if (!diagnostics.Any(d => d.Id == expected && (baseline != null || d.Location.IsInSource) && d.GetMessage().Contains(error, StringComparison.Ordinal)))
            throw new Exception($"{name}: expected {expected} containing '{error}', got {string.Join("\n", diagnostics)}");
        ++rejections;
        Console.WriteLine($"PASS {name} {expected}");
        return ("", null);
    }
    lastManifest = result.GeneratedTrees.SingleOrDefault(t => t.FilePath.EndsWith("SmartPackager.schema.g.cs", StringComparison.Ordinal))?.ToString() ?? "";
    using var dll = new MemoryStream();
    var emit = output.Emit(dll);
    if (!emit.Success || diagnostics.Any(d => d.Severity == DiagnosticSeverity.Error))
        throw new Exception($"{name}: {string.Join("\n", diagnostics.Concat(emit.Diagnostics))}");
    // Assembly attributes are legal only before the namespace in their own file.
    // Parse the emitted codec tree independently from the facade and selector.
    var codecs = result.GeneratedTrees.SingleOrDefault(t => t.FilePath.EndsWith("SmartPackager.g.cs", StringComparison.Ordinal));
    return (codecs?.ToString() ?? "", MetadataReference.CreateFromImage(dll.ToArray()));
}

Discovery.Verify(Compile);
Bodies.Verify(Compile, () => lastManifest);
Incremental.Verify(references);
Compile("Open", """[assembly: PackRoot(typeof(List<>), "Invalid")]""", "closed");
Compile("Private", Root + "public class Root { public int Score { get; private set; } }", "Test.Score");
Compile("Unsupported", Root + "public class Root { public Inner[] All; } public class Inner { public object Value; }", "Test.All[].Value");
Compile("Readonly", Root + "[SearchPrivateFields] public struct Root { private readonly int item; }", "Test.item");
Compile("Expanding", """[assembly: PackRoot(typeof(A<int>), "Bad")] public class A<T> { public A<List<T>> Next; }""", "Expanding");
Compile("Conflict", Root + """
    [assembly: PackCodec(typeof(Root), typeof(C), 1)]
    [assembly: PackCodec(typeof(Root), typeof(C), 2)]
    public class Root { } public static class C { }
    """, "Conflicting codecs");
Compile("MissingMethods", Root + """
    [assembly: PackCodec(typeof(Root), typeof(C), 1)]
    public class Root { } public static class C { }
    """, "static Write");
Compile("BorrowedClass", Root + """
    [assembly: PackCodec(typeof(Root), typeof(C), 1, -1, PayloadLifetime.Borrowed)]
    public class Root { } public static class C { }
    """, "stack-only");
Compile("Required", Root + "public class Root { public required int Number; }", "Required member");
Compile("Duplicate", Root + Root + "public class Root { public int V; }", "unique");
Compile("Reserved", """[assembly: PackRoot(typeof(Root), "Read0")] public class Root { public int X; }""", "conflicts");

Compile("ReservedBlock", """[assembly: PackRoot(typeof(Root), "WriteBlock0")] public struct Root { public int X; }""", "conflicts");
Compile("ReservedTree", """[assembly: PackRoot(typeof(Root), "ReadTree0")] public class Root { public int X; }""", "conflicts");

// Round-trips cannot tell whether unnecessary bookkeeping has crept back in.
// Inspect the generated entry points as well as running the compiler on them.
static string Methods(string source, params string[] names) =>
    string.Join("\n", CSharpSyntaxTree.ParseText(source).GetRoot().DescendantNodes()
        .OfType<MethodDeclarationSyntax>().Where(m => names.Contains(m.Identifier.ValueText)));

var layout = Compile("Layout", Root + """
    public struct Root { public int A; public Vec B; public int C; }
    public struct Vec { public int X, Y; }
    """).Code;
var fixedRoot = Methods(layout, "Pack", "Unpack", "Size");
if (!fixedRoot.Contains("=> 16;") || !fixedRoot.Contains("WriteBlock0") || !fixedRoot.Contains("ReadBlock0") ||
    fixedRoot.Contains("WireWriter") || fixedRoot.Contains("WireReader") || fixedRoot.Contains("MeasureContext") ||
    !Methods(layout, "WriteBlock0").Contains("block.Slice(4)") || !Methods(layout, "ReadBlock0").Contains("block.Slice(12)"))
    throw new Exception("Fixed nested fields lost their precomputed size or offsets");

var tree = Compile("Tree", Root + "public class Root { public int[] A; public string B; }").Code;
var single = Methods(tree, "SizeTree0", "WriteTree0", "ReadTree0", "SizeTree1", "WriteTree1", "ReadTree1");
if (!single.Contains("ReserveCollection<int>") || !single.Contains("c.Reserve(") || !single.Contains("GetType()") ||
    !single.Contains("w.Take(checked(5 + v.Length * 4))") || !single.Contains("MeasureContext.StringSize(") ||
    single.Contains(".Begin(") || single.Contains(".Begin<") || single.Contains(".End()") ||
    single.Contains(".Register(") || single.Contains("GetLength(0)") || !Methods(tree, "Pack").Contains("WriteTree0"))
    throw new Exception("Unexpected identity tracking, array dimensions or missing validation in an independent message");
if (!Methods(tree, "Write0").Contains(".Begin(") || !Methods(tree, "Read0").Contains(".Register("))
    throw new Exception("Composable operations lost their reference context");

var opaque = Compile("Opaque", Root + """
    [assembly: PackCodec(typeof(Pixel), typeof(UserCodec), 1, 1, PayloadLifetime.Independent)]
    public class Root { public int A; public Pixel B; }
    public struct Pixel { public byte Value; }
    public static class UserCodec
    {
        public static void Write(ref WireWriter w, Pixel p) => w.Take(1)[0] = p.Value;
        public static Pixel Read(scoped ref WireReader r) => new() { Value = r.Take(1)[0] };
    }
    """).Code;
if (opaque.Contains("WriteTree") || !opaque.Contains("UserCodec.Write(ref w") ||
    !opaque.Contains("w.AssertSize(end)") || !opaque.Contains("r.AssertSize(end)"))
    throw new Exception("A fixed-size custom operation lost its call or size checks");

var sharedArray = Compile("Aliasing", Root + """
    [assembly: PackRoot(typeof(int[]), "Items")]
    public class Root { public int[] A, B; }
    """).Code;
if (!sharedArray.Contains("WriteTree1") || sharedArray.Contains("WriteTree0") ||
    Methods(sharedArray, "Write0").Contains("WriteTree") || Methods(sharedArray, "Read0").Contains("ReadTree"))
    throw new Exception("A standalone array specialization leaked into a graph with shared children");
var width = Enumerable.Range(0, SmartPackager.MeasureContext.MaxDepth).ToArray();
var wide = Root + "public class Root { " + string.Concat(width.Select(i => $"public Leaf{i} V{i}; ")) + " }\n" +
    string.Concat(width.Select(i => $"public class Leaf{i} {{ public int Value; }}\n"));
if (Compile("Wide", wide).Code.Contains("WriteTree0"))
    throw new Exception("Message exceeded the static analysis budget without falling back");

var optional = Compile("Optional", """
    [assembly: PackRoot(typeof(Extra), "Secret")]
    [SearchPrivateFields] public class Extra { private int field; }
    """).Image!;
const string shared = """
    [assembly: PackRoot(typeof(Shared), "Common")]
    public struct Shared { public int Value; }
    """;
var alone = Compile("Consumer", shared);
var unused = Compile("Consumer", shared, other: optional);
if (alone.Code != unused.Code || unused.Code.Contains("Extra", StringComparison.Ordinal))
    throw new Exception("Merely referencing another module changed the generated roots");
var included = Compile("Consumer", shared + "\npublic class Use { public int Count => SmartPackager.Generated.OptionalPacks.Secret.FixedSize; }", other: optional);
if (included.Code != alone.Code) throw new Exception("Optional codec changed the shared module");
const string combined = """
    [assembly: PackRoot(typeof(Extra), "Imported")]
    public struct Shared { public int Value; }
    """;
var imported = Compile("Consumer", combined, other: optional);
if (imported.Code.Contains("WriteTree") || !imported.Code.Contains("OptionalPacks.Secret.Read", StringComparison.Ordinal)) throw new Exception("Codec was not imported");
var inaccessible = Compile("NoRoot", "[SearchPrivateFields] public class Locked { private int field; }").Image!;
Compile("BadImport", """[assembly: PackRoot(typeof(Locked), "MyRoot")]""", "export private fields", inaccessible);
var diamond = Root + "public class Root { public L0 A, B; }\n" +
    string.Concat(Enumerable.Range(0, 30).Select(i => $"public class L{i} {{ public L{i+1} A, B; }}\n")) +
    "public struct L30 { public int Value; }";
if (Compile("Diamond", diamond).Code.Length > 200000) throw new InvalidOperationException("Schema expanded exponentially");
// Fixed offset helpers must not inline all paths into the source text.
// Each level below doubles the number of leaf values.
var repeated = Root + "public struct Root { public P0 A, B; }\n" +
    string.Concat(Enumerable.Range(0, 12).Select(i => $"public struct P{i} {{ public P{i+1} A, B; }}\n")) +
    "public struct P12 { public short Value; }";
var repeatedCode = Compile("FixedDiamond", repeated).Code;
if (repeatedCode.Length > 80000 || !Methods(repeatedCode, "Size").Contains("=> 16384;"))
    throw new InvalidOperationException("Fixed blocks must share helpers and retain an exact byte count");
// Splitting out a nested export must not alter a schema or its hash. Both branches
// share Leaf, which also links back to Outer. Neither branch should expand twice.
const string subgraph = """
    [assembly: PackRoot(typeof(Outer), "Nested")]
    public sealed class Leaf { public int Value; public Outer Parent; }
    public sealed class Outer { public Leaf Child; }
    """;
const string envelope = "public sealed class Root { public Leaf A; public Outer B; public Leaf C; }";
var local = Compile("Together", Root + subgraph + envelope);
var dependency = Compile("Separate", subgraph).Image!;
var split = Compile("Consuming", Root + envelope, other: dependency);
static string Description(string code)
{
    var attribute = CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes()
        .OfType<Microsoft.CodeAnalysis.CSharp.Syntax.AttributeSyntax>().Single(a => a.Name.ToString() == "PackExport"
            && a.ArgumentList!.Arguments[2].Expression.ToString() == "\"Test\"");
    return attribute.ArgumentList!.Arguments[3].Expression.ToString();
}
if (local.Code.Contains("WriteTree")) throw new Exception("Cycle incorrectly classified as independent");
if (Description(local.Code) != Description(split.Code)) throw new Exception("Import boundary changed schema");
var changed = Compile("Different", Root + subgraph.Replace("int Value", "long Value") + envelope);
if (Description(local.Code) == Description(changed.Code)) throw new Exception("Nested change was ignored");
const string Save = """
    using SmartPackager.Compatible;
    [assembly: PackRoot(typeof(Root), "Test", Compatible = true)]

    """;
Compile("WrongArity", """
    [assembly: PackCodec(typeof(C<>), typeof(W<,>), 1)]
    [assembly: PackRoot(typeof(C<int>), "Test")]
    public class C<T> { }
    public static class W<T,U> { }
    """, "same arity");
Compile("UnsatisfiedConstraint", """
    [assembly: PackCodec(typeof(C<>), typeof(W<>), 1)]
    [assembly: PackRoot(typeof(C<string>), "Test")]
    public class C<T> { }
    public static class W<T> where T : unmanaged { }
    """, "generic constraints");
Compile("ConstructorMismatch", Root + """
    public sealed class Root
    {
        public int Id { get; }
        [PackConstructor] public Root(string id) { }
    }
    """, "match exactly one");
Compile("DuplicateUnion", Root + """
    [PackUnion(1, typeof(A)), PackUnion(1, typeof(B))] public interface Root { }
    public class A : Root { public int I; }
    public class B : Root { public int I; }
    """, "distinct nonzero tags");
Compile("IncorrectUnion", Root + "[PackUnion(1, typeof(string))] public interface Root { }", "concrete subtypes");
Compile("EmptyGroup", """[assembly: PackGroup("Foo", typeof(int))]""", "at least two");
Compile("BadRange", Root + "public struct Root { [PackRange(5, 2)] public int I; }", "ordered interval");
Compile("BadZigZag", Root + "public struct Root { [PackZigZag] public uint I; }", "PackZigZag");
Compile("TwoEncodings", Root + "public struct Root { [PackVarInt,PackZigZag] public int I; }", "one compact");
Compile("BadFieldId", Save + "public class Root { [PackField(3)] public int X, Y; }", "positive and unique");
Compile("BadAlias", Save + """public class Root { [FormerlyNamed("Y")] public int X; public int Y; }""", "names and aliases");
Compile("BadDefault", Save + """public class Root { [DefaultWhenMissing("Y")] public int X; }""", "assignable");
Compile("BadConverter", Save + """public class Root { [PackConvert(typeof(string), typeof(Root))] public int X; }""", "static Target");
Compile("BadRevision", Save + """[PackContract("player", 0)] public class Root { public int X; }""", "positive version");
Compile("UnknownOwnership", Save + """
    [assembly: PackCodec(typeof(Root), typeof(C), 1, 4)]
    public class Root { }
    public static class C
    {
        public static Root Read(ref WireReader r) => new();
        public static void Write(ref WireWriter w, Root v) { }
    }
    """, "independent values");

const string baselineSource = Save + """
    [PackContract("game", 1)]
    public class Root { [PackField(1)] public Token Choice; public int Value; }
    public enum Token { A=10, B=20 }
    """;
var originalManifest = Compile("Original", baselineSource);
string baseline = lastManifest;
if (!baseline.Contains("A=10|B=20") || !baseline.Contains("id=1")) throw new Exception("Incomplete manifest");
Compile("Reordered", baselineSource.Replace("A=10, B=20", "B=20, A=10"), baseline: baseline);
Compile("Renumbered", baselineSource.Replace("B=20", "B=10"), "B=20", baseline: baseline);
Compile("NewField", baselineSource.Replace("int Value", "int Extra, Value"), "Extra", baseline: baseline);
Compile("NewEncoding", baselineSource.Replace("public int Value", "[PackVarInt] public int Value"), "PackVarInt", baseline: baseline);
Compile("FieldIdChanged", baselineSource.Replace("PackField(1)", "PackField(2)"), "id=2", baseline: baseline);
Compile("RemovedRoot", "public class Empty { }", "Removed root/Test", baseline: baseline);
Compile("InvalidBaseline", baselineSource, "Invalid SmartPackager baseline", baseline: "junk");
Console.WriteLine($"PASS {rejections} invalid compilations, deterministic manifests, fixed layout, independent roots, aliases, conservative limits, optional assembly selection, published codec, bounded diamond, shared recursive export");

sealed class Baseline(string content) : AdditionalText
{
    public override string Path => "profile.spbaseline";
    public override Microsoft.CodeAnalysis.Text.SourceText GetText(CancellationToken token = default) =>
        Microsoft.CodeAnalysis.Text.SourceText.From(content, System.Text.Encoding.UTF8);
}
