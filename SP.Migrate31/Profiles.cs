using SmartPackager;
using SmartPackager.Compatible;
using SP.Migrate31;

[assembly: PackRoot(typeof(SavedPlayer), "Player", Compatible = true)]
[assembly: PackRoot(typeof(int), "Number", Compatible = true)]
[assembly: PackRoot(typeof(string), "Text", Compatible = true)]

// Frozen source identity from the 3.1 Compatible suite. Keep the namespace and
// field types unchanged. Add separate frozen DTOs for real application saves.
namespace SP.Tests.DataClasses
{
    public sealed class PlayerV1
    {
        public string Name = "";
        public int Level;
        public float HP;
    }
}

namespace SP.Migrate31
{
    [PackContract("example.player", 1)]
    public sealed record SavedPlayer(
        [property: PackField(1)] string Name,
        [property: PackField(2)] long Experience,
        [property: PackField(3)] float Health);
}
