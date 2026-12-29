internal static class Bodies
{
    internal static void Verify(Discovery.Build build, Func<string> manifest)
    {
        const string root = """[assembly: PackRoot(typeof(Bag), "Inventory")]""";
        const string model = """
            public sealed class Bag { public Item First; }
            public struct Item { [PackRange(0, 255)] public int Id; }
            """;
        const string format = """
            [PackBody<Bag>(version: 3, lifetime: PayloadLifetime.Independent)]
            internal static class Format
            {
                public static int Measure(ref MeasureContext c, Bag v, WireCodec<Item> child) => child.FixedSize;
                public static void Write(ref WireWriter w, Bag v, WireCodec<Item> child) => child.Write(ref w, v.First);
                public static void Read(ref WireReader r, Bag v, WireCodec<Item> child) => v.First = child.Read(ref r);
            }
            """;
        const string valid = root + model + format;
        var (code, image) = build("Body", valid);
        var baseline = manifest();
        int register = code.IndexOf("r.Register(v);", StringComparison.Ordinal);
        if (!code.Contains("Format.Measure(ref c, v, NestedCodec") || !code.Contains("Format.Write(ref w, v, NestedCodec") ||
            register < 0 || register > code.IndexOf("Format.Read(ref r, v, NestedCodec", StringComparison.Ordinal) ||
            code.Contains("GetUninitializedObject") || code.Contains("GetType()") || code.Contains("BeginConstructed") ||
            code.Contains("Packager.Create") || code.Contains("SizeTree") ||
            !baseline.Contains("body:global::Bag:global::Format:3:fill") || !baseline.Contains("PackRange:v1:int:0:255:1"))
            throw new Exception("PackBody lost static binding, reference order or nested schema");

        string consumer = build("Consumer", """
            public static class Use { public static byte[] Send(Bag v) => Packager.Pack(v); }
            """, other: image).Code;
        if (!consumer.Contains("BodyPacks.Inventory") || consumer.Contains("global::Format.Read") ||
            !consumer.Contains("PackRange:v1:int:0:255:1"))
            throw new Exception("Consumers must use the exported codec, including its private implementation and children");

        build("BodyVersion", valid.Replace("version: 3", "version: 4"), "global::Format:4:fill", baseline: baseline);
        build("BodyField", valid.Replace("0, 255", "0, 256"), "0:256:2", baseline: baseline);
        var fixedBody = valid.Replace("version: 3", "fixedSize: 1").Replace("int Measure", "int Ignored");
        var fixedSource = build("BodyFixed", fixedBody).Code;
        if (!fixedSource.Contains(":fixed(1)") || fixedSource.Contains("Format.Measure(") ||
            !fixedSource.Contains("w.AssertSize(end)") || !fixedSource.Contains("r.AssertSize(end)"))
            throw new Exception("Constant bodies must skip measurement and enforce their width");
        build("BodyVariableChild", fixedBody.Replace("struct Item", "class Item"), "requires fixed-size children");
        build("BodySizeNegative", fixedBody.Replace("fixedSize: 1", "fixedSize: -2"), "fixedSize from");
        build("BodySizeOverflow", fixedBody.Replace("fixedSize: 1", "fixedSize: int.MaxValue"), "fixedSize from");
        build("BodyInvalidVersion", valid.Replace("version: 3", "version: 0"), "positive version");
        build("BodyBorrow", valid.Replace(".Independent", ".Borrowed"), "non-borrowed");
        build("BodyLifetime", valid.Replace("PayloadLifetime.Independent", "(PayloadLifetime)9"), "non-borrowed");
        build("BodyInstance", valid.Replace("static class Format", "class Format"), "static codec");
        build("BodyAbstract", valid.Replace("sealed class Bag", "abstract class Bag"), "concrete class");
        build("BodyFileLocal", valid.Replace("internal static class Format", "file static class Format"), "static codec");
        build("BodyMethods", valid.Replace("void Write(", "void Save("), "static int Measure");
        build("BodyContext", valid.Replace("ref WireWriter", "WireWriter"), "static int Measure");
        build("BodyChildMismatch", valid.Replace("Bag v, WireCodec<Item> child) => v.First", "Bag v, WireCodec<byte> child) => v.First"),
            "same WireCodec");
        build("BodyAccess", valid.Replace("public static void Read", "private static void Read"), "static int Measure");
        build("BodyNoCtor", valid.Replace("class Bag {", "class Bag { private Bag() {}"), "parameterless constructor");
        build("BodyRequired", valid.Replace("public Item First", "public required Item First"), "required members");
        build("BodyMarkedCtor", valid.Replace("class Bag {", "class Bag { public Bag() {} [PackConstructor] public Bag(Item first) {}"),
            "parameterless constructor");
        build("BodyConflict", "[assembly: PackCodec(typeof(Bag), typeof(Format), version: 1)]" + valid, "Conflicting PackBody");
        build("BodyDuplicate", valid + format.Replace("class Format", "class Again"), "Conflicting PackBody");
        build("BodyAmbiguous", valid.Replace("public static void Read", """
            public static Bag Read(ref WireReader r, WireCodec<Item> child) => new();
            public static void Read
            """), "Ambiguous PackBody");
        build("BodyOverload", valid.Replace("public static int Measure", """
            public static int Measure(int prefix, Bag v, WireCodec<Item> child) => 0;
            public static int Measure
            """));
        build("BodyWriteOverload", valid.Replace("public static void Write", """
            public static void Write(int prefix, Bag v, WireCodec<Item> child) {}
            public static void Write
            """));
        const string create = """
            [PackBody<Bag>]
            static class Create
            {
                public static int Measure(ref MeasureContext c, Bag v) => 0;
                public static void Write(ref WireWriter w, Bag v) {}
                public static Bag Read(ref WireReader r) => new Bag(1);
            }
            """;
        const string data = "public sealed class Bag { public Bag(int id) { } }";
        var factory = build("BodyFactory", root + data + create).Code;
        if (!factory.Contains("r.ReserveInstance()") || !factory.Contains("r.CompleteInstance(slot, v)") ||
            !factory.Contains("BeginConstructed") || factory.Contains("GetUninitializedObject"))
            throw new Exception("A body factory must use a delayed reference slot");
        build("BodyBypassFactory", root + "[PackWithoutConstructor]" + data + create, "filling form");
        build("BodyBypassResource", valid.Replace("public sealed class Bag {",
            "[PackWithoutConstructor] public sealed class Bag { public System.IntPtr Handle;"), "mutable public data");
        const string save = """[assembly: PackRoot(typeof(Bag), "Document", Compatible = true)]""";
        build("BodyUnknownLifetime", save + data + create, "independent values");
        build("BodyNestedLifetime", """
            [assembly: PackCodec(typeof(Item), typeof(Unknown), 1, 1)]
            """ + save + model + format + """
            static class Unknown
            {
                public static Item Read(ref WireReader r) => default;
                public static void Write(ref WireWriter w, Item item) { }
            }
            """, "independent values");
    }
}
