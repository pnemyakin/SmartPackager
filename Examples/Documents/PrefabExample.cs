using SmartPackager;
using SmartPackager.Documents;
using static SmartPackager.Generated.DocumentsPacks;

[assembly: PackRoot(typeof(Scene), "Prefab", Compatible = true)]

public sealed class Scene
{
    public List<AudioSource> Components = [];
    public AudioSource? Target;
}

public sealed class AudioSource
{
    public string? Name;
    public float Volume;
    public bool Loop;
    public AudioSource? Next;
}

internal static class PrefabExample
{
    internal static void Run()
    {
        const ulong key = 928174;
        string original = Path.GetTempFileName();
        string updated = Path.GetTempFileName();
        try
        {
            var sound = new AudioSource { Name = "Rain" };
            var scene = new Scene
            {
                Components = [new() { Name = "Wind" }, new() { Name = "Birds" }, sound, new() { Name = "Old" }]
            };
            var exports = new Dictionary<ulong, AudioSource> { [key] = sound };
            var ids = Prefab.Compatible.SaveWithReferences(original, scene, exports);
            var newIds = Edit(original, updated, ids);

            var loaded = Prefab.Compatible.LoadWithReferences(updated);
            if (!loaded.TryResolve<AudioSource>(newIds[key], out var rain) ||
                rain.Name != "Rain" || !ReferenceEquals(rain, loaded.Root.Target) ||
                !ReferenceEquals(rain, loaded.Root.Components[1]) || !ReferenceEquals(rain.Next?.Next, rain))
                throw new InvalidDataException("Lost export or cycle.");

            Console.WriteLine(string.Join(" → ", loaded.Root.Components.Select(c => c.Name)));
            Console.WriteLine($"Export {key} moved from #{ids[key]} to #{newIds[key]}");
            Console.WriteLine($"Target = {rain.Name}, cycle = {rain.Name} → {rain.Next!.Name} → {rain.Name}");
        }
        finally
        {
            File.Delete(original);
            File.Delete(updated);
        }
    }

    // This method needs only SmartPackager.Documents and the saved field names.
    private static Dictionary<ulong, int> Edit(string input, string output, Dictionary<ulong, int> exports)
    {
        using var doc = PackDocument.Open(input);
        using var edit = doc.BeginEdit();
        var components = edit.Root["Components"];
        components.Move(2, 1);
        components.RemoveAt(3);
        edit.Root["Target"].SetReference(components[1]);

        var audio = components.AddNew();
        audio["Name"].Set("Thunder");
        audio["Volume"].Set(0.8f);
        audio["Loop"].Set(true);
        audio["Next"].SetReference(components[1]);
        components[1]["Next"].SetReference(audio);

        return edit.CommitWithReferences(output, exports);
    }
}
