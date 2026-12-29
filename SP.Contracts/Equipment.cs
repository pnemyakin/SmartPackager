using SmartPackager;
using SP.Contracts;

[assembly: PackRoot(typeof(EquipmentId), "Equipment")]

namespace SP.Contracts;

public readonly record struct EquipmentId(int Value);

[PackAs<EquipmentId, ushort>(version: 2)]
internal static class EquipmentFormat
{
    public static ushort ToWire(EquipmentId id) => checked((ushort)id.Value);
    public static EquipmentId FromWire(ushort value) => new(value);
}

// A reusable DLL cannot anticipate its callers' closed types. The caller
// supplies the generated codec, with no registration on either side.
public static class CodecConsumer
{
    public static T Copy<T>(T value, WireCodec<T> codec) => codec.Unpack(codec.Pack(value));
}
