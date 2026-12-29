using Microsoft.CodeAnalysis;

internal static class Discovery
{
    internal delegate (string Code, MetadataReference? Image) Build(string name, string input, string? error = null,
        MetadataReference? other = null, string? baseline = null);

    internal static void Verify(Build build)
    {
        const string point = "public struct Point { public float x, y, z; public float this[int i] { get => throw null; set => throw null; } }";
        const string writer = """
            public static class Writer
            {
                static byte[] Send<T>(T value) => Encode(value);
                static byte[] Encode<U>(U value) => Packager.Pack(value);
                public static byte[] Write(Point p) => Send(p);
                public static int Send(int n) => n;
            }
            """;
        const string reader = """
            public static class Reader
            {
                static T Read<T>(byte[] value) => Packager.Unpack<T>(value);
                public static Point Load(byte[] b) => Read<Point>(b);
            }
            """;
        var send = build("App", point + writer).Code;
        var receive = build("App", point + reader).Code;
        if (send != receive || !send.Contains("WireCodec<global::Point>") || send.Contains("PackExport(") ||
            !send.Contains("=> 12;") || !send.Contains("WriteSingleLittleEndian(block.Slice(8), v.@z)") ||
            !send.Contains("message.Length != 12"))
            throw new Exception("Separate write/read requests must infer the same local, fixed 12-byte codec");

        const string helpers = """
            public static class Helpers
            {
                static WireCodec<(T, U)> Pair<T, U>(T a, U b) => Packager.Create<(T, U)>();
                public static void Run()
                {
                    Pair(12, (byte)5);
                    Pair(30L, false);
                    Pair(10, (byte)4);
                    Other.Pack(new object());
                }
            }
            public static class Other { public static void Pack<V>(V value) { } }
            """;
        var pairs = build("Pairs", helpers).Code;
        if (pairs.Split(" : WireCodec<").Length != 3 || !pairs.Contains("(int, byte)") || !pairs.Contains("(long, bool)"))
            throw new Exception("Inferred roots must preserve substitutions and deduplicate requests");

        var tuples = build("TupleNames", """
            class C
            {
                void Run()
                {
                    Packager.Pack((X: 1, Y: 2));
                    Packager.Create<(int Left, int Right)>();
                    Packager.Create<System.Collections.Generic.List<(int X, int Y)[]>>();
                    Packager.Create<System.Collections.Generic.List<(int First, int Last)[]>>();
                }
            }
            """).Code;
        if (tuples.Split(" : WireCodec<").Length != 3 || tuples.Contains("int Left") || tuples.Contains("int X"))
            throw new Exception("Inferred roots must ignore tuple element labels even in nested type arguments");

        const string helper = "static byte[] Send<T>(T value) => Packager.Pack(value);";
        build("PartialAndCtor", """
            partial class Store<T>
            {
                public Store(T data) => Packager.Pack(data);
                public static partial void Write<U>(U value);
            }
            partial class Store<T> { public static partial void Write<U>(U value) => Packager.Pack(value); }
            class Use
            {
                Store<byte> Make() => new(5);
                void Save() => Store<int>.Write(7L);
            }
            """);
        var initialized = build("Initializers", """
            class Slot<T>
            {
                public WireCodec<T> First = Packager.Create<T>();
                public WireCodec<T> Second { get; } = Packager.Create<T>();
            }
            class Base<T> { public Base() => Packager.Create<T>(); }
            class Derived<U> : Base<U[]> { }
            class Primary<V>() : Base<V>() { }
            class Optional<T> { public Optional(int state = 0) => Packager.Create<T>(); }
            class FromOptional : Optional<char> { }
            class Data<T>
            {
                static Data() => Packager.Create<T>();
                public static void Run() { }
            }
            class Use
            {
                public void Run()
                {
                    _ = new Slot<byte>().First;
                    _ = new Slot<long>();
                    _ = new Derived<bool>();
                    Data<float>.Run();
                    _ = new Primary<sbyte>();
                    _ = new FromOptional();
                }
            }
            """).Code;
        if (initialized.Split(" : WireCodec<").Length != 7 ||
            new[] { "byte", "long", "bool[]", "float", "sbyte", "char" }.Any(t => !initialized.Contains($" : WireCodec<{t}>")))
            throw new Exception("Constructor and field requests must follow all instantiations");
        var names = build("NameOnly", """
            static class Cache<T>
            {
                public static WireCodec<T> Codec = Packager.Create<T>();
                public static string Describe() => nameof(Codec);
            }
            class Use
            {
                public string Describe() => nameof(Cache<object>.Codec);
                public void Run() => Cache<int>.Codec.Pack(12);
            }
            """).Code;
        if (names.Split(" : WireCodec<").Length != 2 || !names.Contains(" : WireCodec<int>"))
            throw new Exception("nameof must not create requests or open call chains");
        build("FileLocal", "file class Local { public void Run() => Packager.Create<Local[]>(); }", "closed accessible");
        build("InferredNameCollision", "[assembly: PackRoot(typeof(int), \"Codec___Local0\")] class C { public void Run()=>Packager.Create<string>(); }");
        build("NoCaller", $"class C {{ {helper} }}", "No closed call");
        build("MixedPaths", "class C {" + helper + """
                public byte[] Ok() => Send(1);
                public byte[] Open<V>(V v) => Send(v);
            }
            """, "No closed call to Open");
        build("IndirectOpen", "class C {" + helper + """
                public byte[] Ok() => Send(1);
                public byte[] Open<V>(V v, bool done) => done ? Send(v) : Open(v, true);
            }
            """, "No closed call to Open");
        build("GrowingRequest", """
            static class C
            {
                static void Run() => Grow(1);
                static void Grow<T>(T value) { Packager.Pack(value); Grow(new List<T> { value }); }
            }
            """, "Expanding generic call");
        build("OnlyIndexer", """
            class Empty { public int this[int i] { get=>i; set { } }
                public byte[] Write() => Packager.Pack(this); }
            """, "No selected members");
        build("HiddenObject", "class C { byte[] Go(object v) => Packager.Pack(v); }", "Unsupported object");
        build("ImplicitInterface", """
            interface ISender { void Send<T>(T value); }
            class Sender : ISender
            {
                public void Send<T>(T value) => Packager.Pack(value);
                public void Run(ISender s) { s.Send((byte)1); Send(1); }
            }
            """, "statically resolve");
        build("VirtualGeneric", "class C { public virtual byte[] Go<T>(T v) => Packager.Pack(v); }", "statically resolve");
        build("Dynamic", "class C { byte[] Go(dynamic v) => Packager.Pack(v); }", "dynamic");
        build("IndirectDynamic", "class C {" + helper + " byte[] Ok() => Send(3); byte[] Go(dynamic v) => Send(v); }", "dynamic");

        const string root = "[assembly: PackRoot(typeof(Token), \"Value\")]";
        const string adapter = """
            public readonly record struct Token(int Id);
            [PackAs<Token, int>]
            static class Format
            {
                public static int ToWire(Token t) => t.Id;
                public static Token FromWire(int n) => new(n);
            }
            """;
        var adapted = build("Format", root + adapter).Code;
        if (!adapted.Contains("Format.ToWire(") || !adapted.Contains("Format.FromWire(") ||
            !adapted.Contains("FixedSize => 4") || !adapted.Contains("as:global::Token:global::Format:1"))
            throw new Exception("Missing specialized adapter");
        build("BadVersion", adapter.Replace("int>]", "int>(0)]"), "positive version");
        build("NoConversion", adapter.Replace("FromWire", "FromBytes"), "FromWire");
        build("ReferenceAdapter", adapter.Replace("readonly record struct", "record"), "value type");
        build("WrongScalar", adapter.Replace("Token, int", "Token, int[]"), "fixed scalar or string");
        build("DuplicateAdapter", adapter + adapter[adapter.IndexOf("[PackAs", StringComparison.Ordinal)..]
            .Replace("class Format", "class Another"), "Multiple PackAs");
        build("CodecAndAdapter", root + "[assembly: PackCodec(typeof(Token), typeof(Format), 1)]" + adapter, "Conflicting PackCodec");
        build("SelfAdapter", adapter.Replace("Token, int", "Token, Token"), "distinct wire type");

        const string skip = "[PackWithoutConstructor] public sealed class Token { public int Id; public Token(string session) {} ";
        foreach (var (test, extra) in new[]
        {
            ("Finalizer", "~Token() {}"),
            ("PrivateState", "private int flag;"),
            ("ReadonlyState", "public readonly int field;"),
            ("RequiredState", "public required int field;"),
            ("OmittedResource", "[NotPack] public System.IO.Stream Data;"),
            ("OmittedCollection", "[NotPack] public List<System.IO.Stream> Streams;"),
            ("OptionalHandle", "[NotPack] public System.IntPtr?[] Handles;"),
            ("NativeHandle", "public System.IntPtr resource;"),
            ("Setter", "public int P {get;set;}"),
            ("Listener", "public event System.Action E;"),
            ("ExplicitConflict", "[PackConstructor] public Token(int id) {Id=id;}")
        })
            build(test, root + skip + extra + "}", "PackWithoutConstructor");
        build("NotSealed", root + skip.Replace("sealed ", "") + "}", "local sealed data class");
        build("HasBase", root + "public class Base { }" + skip.Replace("Token {", "Token : Base {") + "}", "local sealed data class");
        build("Disposable", root + skip.Replace("Token {", "Token : System.IDisposable {") + "public void Dispose() {} }", "local sealed data class");
        build("NoImplicitBypass", root + skip.Replace("[PackWithoutConstructor]", "") + "}", "accessible parameterless");
        var privateModel = build("Model", skip + "}").Image;
        build("Unexported", root, "defining assembly", other: privateModel);
        var published = build("Model", root + skip + "}").Image;
        var consumer = build("UseModel", "class Use { Token Read(byte[] data) => Packager.Unpack<Token>(data); }", other: published);
        if (!consumer.Code.Contains("ModelPacks.Value") || consumer.Code.Contains("GetUninitializedObject"))
            throw new Exception("Only the defining DLL may generate the allocator");
        Console.WriteLine("PASS independent generic callers, adapters, exports and constructor policy");
    }
}
