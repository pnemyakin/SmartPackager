extern alias V31;
using SP.Migrate31;
using SP.Tests.DataClasses;
using static SmartPackager.Generated.SP_Migrate31Packs;
using Old = V31::SmartPackager;

static byte[] Migrate(string profile, byte[] bytes) => profile switch
{
    "player-v1" => Migration.Convert<PlayerV1, SavedPlayer>(bytes,
        static old => new(old.Name, old.Level, old.HP), Player.Compatible,
        static (old, value) =>
        {
            if (value.Name != old.Name || value.Experience != old.Level ||
                BitConverter.SingleToUInt32Bits(value.Health) != BitConverter.SingleToUInt32Bits(old.HP))
                throw new InvalidDataException("Player fields changed in migration.");
        }),
    "int" => Migration.Convert<int, int>(bytes, static x => x, Number.Compatible, Equal),
    "string" => Migration.Convert<string, string>(bytes, static x => x, Text.Compatible, Equal),
    _ => throw new ArgumentException("Choose a registered profile: player-v1, string, int.")
};

static void Equal<T>(T before, T after)
{
    if (!EqualityComparer<T>.Default.Equals(before, after)) throw new InvalidDataException("Value mismatch.");
}

static void SelfTest()
{
    var old = new PlayerV1 { Name = "Alex 🌍", Level = 42, HP = 75.5f };
    var input = Old.Packager.Create<PlayerV1>().PackUP_Compatible(old);
    var snapshot = input.ToArray();
    var value = Player.Compatible.Unpack(Migrate("player-v1", input));
    Equal(new SavedPlayer(old.Name, 42L, 75.5f), value);
    if (!input.SequenceEqual(snapshot)) throw new Exception("Input mutated");
    foreach (string? text in new[] { null, "", "save" })
        Equal(text, Text.Compatible.Unpack(Migrate("string", Old.Packager.Create<string>().PackUP_Compatible(text!))));
    Equal(-7, Number.Compatible.Unpack(Migrate("int", Old.Packager.Create<int>().PackUP_Compatible(-7))));
    foreach (byte[] bad in new byte[][] { [], [..input,1], Player.Compatible.Pack(value) })
    {
        try { Migrate("player-v1", bad); }
        catch (InvalidDataException) { continue; }
        throw new Exception("Invalid input accepted.");
    }
    try { Migrate("string", input); throw new Exception("Wrong profile accepted."); }
    catch (InvalidDataException) { }
    var folder = Directory.CreateTempSubdirectory("migration31-");
    string output = Path.Combine(folder.FullName, "save.spc4");
    try
    {
        Migration.WriteNew(output, Migrate("player-v1", input));
        try { Migration.WriteNew(output, [1]); throw new Exception("Output overwritten."); }
        catch (IOException) { }
        Equal(value, Player.Compatible.Unpack(File.ReadAllBytes(output)));
    }
    finally { File.Delete(output); folder.Delete(); }
    Console.WriteLine("PASS 3.1 SPMC to SPC4, value checks, wrong model, invalid data and write-once output");
}

try
{
    if (args is ["--self-test"]) { SelfTest(); return 0; }
    if (args is not [string profile, string source, string destination])
    {
        Console.Error.WriteLine("Offline trusted saves only. Usage: SP.Migrate31 <player-v1|string|int> <input.spmc> <new-output.spc4>");
        return 2;
    }
    using var input = File.OpenRead(source);
    if (input.Length > 256 << 20) throw new InvalidDataException("Input exceeds the CLI's 256 MiB document limit.");
    var bytes = new byte[checked((int)input.Length)];
    input.ReadExactly(bytes);
    var result = Migrate(profile, bytes);
    Migration.WriteNew(destination, result);
    Console.WriteLine($"Verified {profile} and wrote {result.Length} bytes to {destination}");
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}
