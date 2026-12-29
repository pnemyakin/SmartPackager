using SmartPackager;
using SmartPackager.Compatible;
using SmartPackager.Documents;
using static SmartPackager.Generated.DocumentsPacks;

[assembly: PackRoot(typeof(Player), "SaveGame", Compatible = true)]

string path = Path.GetTempFileName();
try
{
    var hero = new Player { Name = "Alex", Health = 75 };
    hero.Party.Add(hero);
    SaveGame.Compatible.Save(path, hero);

    EditSave(path);

    var loaded = SaveGame.Compatible.Load(path);
    if (loaded.Health != 150 || loaded.Name != "Павел" || !ReferenceEquals(loaded.Party.Single(), loaded))
        throw new InvalidDataException("Round trip failed.");
    Console.WriteLine($"{loaded.Name} HP {loaded.Health}");
}
finally { File.Delete(path); }

PrefabExample.Run();

// This function also works in a standalone tool without the Player declaration.
static void EditSave(string path)
{
    using var document = PackDocument.Open(path);
    using var edit = document.BeginEdit();
    edit.Root["Health"].Set(150f);
    edit.Root["Name"].Set("Павел");
    edit.Commit(path);

    using var updated = PackDocument.Open(path);
    foreach (var difference in document.Compare(updated))
        Console.WriteLine(difference.Path);
}

[PackContract("player")]
public sealed class Player
{
    public string? Name;
    public float Health;
    public List<Player> Party = [];
}
