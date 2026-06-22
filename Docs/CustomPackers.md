# SmartPackager — Writing Custom Packers

A custom packer gives you full control over how a specific type is serialized. You might need one when:

- The automatic packer picks up fields you do not want, or misses fields it cannot reach
- You need a compact layout that differs from the default (e.g. storing only selected properties)
- The type is from an external library and cannot be annotated
- Performance matters enough that you want to avoid the reflection-based fallback entirely

---

## How discovery works

On the first call to any `Packager.Create` or `Packager.GetMethod`, SmartPackager scans all assemblies loaded in `AppDomain.CurrentDomain` for types that implement `IPackagerMethodGeneric`. Non-generic implementations are instantiated and registered by their `TargetType`. Open-generic implementations are registered by their namespace-qualified name and instantiated on demand for the specific type parameters.

No registration call is required. Place your class anywhere in any assembly that will be loaded before the first pack/unpack operation.

---

## Minimal example: fixed-size type

A packed `Color` represented as a single 32-bit ARGB integer.

```csharp
using System;
using System.Drawing;
using SmartPackager;
using SmartPackager.ByteStack;

public class PackColor : IPackagerMethod<Color>
{
    public Type TargetType  => typeof(Color);
    public bool IsFixedSize => true;   // always sizeof(int) = 4 bytes

    public void GetSize(ref StackMeter meter, Color source)
        => meter.Add<int>(1);   // 4 bytes

    public void PackUP(ref StackWriter writer, Color source)
        => writer.Write(source.ToArgb());

    public void UnPack(ref StackReader reader, out Color destination)
        => destination = Color.FromArgb(reader.Read<int>());
}
```

### Rules

- `GetSize` must account for exactly as many bytes as `PackUP` writes. A mismatch will corrupt the buffer.
- `IsFixedSize = true` is valid only when `GetSize` always produces the same result regardless of the value.
- `PackUP` and `UnPack` must be symmetric: whatever order you write fields, read them back in the same order.

---

## Variable-size type

A packed `(string label, int value)` pair. The string length varies, so `IsFixedSize = false`.

```csharp
using System;
using SmartPackager;
using SmartPackager.ByteStack;

public class PackNamedInt : IPackagerMethod<(string Label, int Value)>
{
    // Delegate string packing to the registered string packer
    private IPackagerMethod<string> _strPack = Packager.GetMethod<string>();

    public Type TargetType  => typeof((string, int));
    public bool IsFixedSize => false;

    public void GetSize(ref StackMeter meter, (string Label, int Value) source)
    {
        _strPack.GetSize(ref meter, source.Label);
        meter.Add<int>(1);   // 4 bytes for Value
    }

    public void PackUP(ref StackWriter writer, (string Label, int Value) source)
    {
        _strPack.PackUP(ref writer, source.Label);
        writer.Write(source.Value);
    }

    public void UnPack(ref StackReader reader, out (string Label, int Value) destination)
    {
        _strPack.UnPack(ref reader, out string label);
        int value = reader.Read<int>();
        destination = (label, value);
    }
}
```

### Delegating to other packers

Use `Packager.GetMethod<T>()` to obtain the packer for any nested type. You can call it in the constructor, in a lazy-init property, or directly in the method body. The call is thread-safe and only triggers discovery once.

If your custom packer is itself discovered during the initial scan, avoid calling `Packager.GetMethod` from the constructor — discovery may not be complete yet. Use a lazy property instead:

```csharp
private IPackagerMethod<string>? _str;
private IPackagerMethod<string> Str => _str ??= Packager.GetMethod<string>();
```

This pattern is used throughout the built-in packers.

---

## Open generic packer

For types with type parameters, declare an open generic class. SmartPackager instantiates it for each concrete type combination on demand.

```csharp
using System;
using SmartPackager;
using SmartPackager.ByteStack;

// Packs a 2-tuple (A, B) where A and B can be any packable types.
public class PackTuple<A, B> : IPackagerMethod<(A, B)>
{
    private IPackagerMethod<A>? _packA;
    private IPackagerMethod<B>? _packB;

    private IPackagerMethod<A> PackA => _packA ??= Packager.GetMethod<A>();
    private IPackagerMethod<B> PackB => _packB ??= Packager.GetMethod<B>();

    public Type TargetType  => typeof((A, B));
    public bool IsFixedSize => false;

    public void GetSize(ref StackMeter meter, (A, B) source)
    {
        PackA.GetSize(ref meter, source.Item1);
        PackB.GetSize(ref meter, source.Item2);
    }

    public void PackUP(ref StackWriter writer, (A, B) source)
    {
        PackA.PackUP(ref writer, source.Item1);
        PackB.PackUP(ref writer, source.Item2);
    }

    public void UnPack(ref StackReader reader, out (A, B) destination)
    {
        PackA.UnPack(ref reader, out A a);
        PackB.UnPack(ref reader, out B b);
        destination = (a, b);
    }
}
```

The class is registered once by its open generic identity (`Namespace:TypeName`). When `Packager.GetMethod<(int, string)>()` is first called, SmartPackager locates `PackTuple<A,B>` and constructs `PackTuple<int, string>` via `Activator.CreateInstance`.

---

## Custom packers and backward-compatible mode

### FormatVersion

If your custom packer changes its internal binary format between versions, override the `FormatVersion` property (default is 0):

```csharp
public class PackMyType : IPackagerMethod<MyType>
{
    public Type TargetType  => typeof(MyType);
    public bool IsFixedSize => false;
    public int  FormatVersion => 2;   // was 1, format changed — bump it

    // ...
}
```

When the compatible mode reader encounters a field packed with `PackMyType`, it stores the `FormatVersion` in the metadata. On read-back, if the current `PackMyType.FormatVersion` differs from the stored version:

- The field is marked with `PackerMismatch` warning
- If the field has `[CriticalForCompatibility]`, the package becomes `Incompatible`
- Otherwise, the field is skipped (set to `default`)

If your custom packer's format never changes, you don't need to set `FormatVersion` — the default `0` means "version not tracked".

### Packer class name in metadata

When a field is packed by a custom (non-auto-generated) packer, the packer's full class name is recorded in the TypeDefs. On read-back, the compatibility checker verifies that the exact same packer class is still available and its `FormatVersion` matches. This prevents silent corruption when a custom packer is replaced or modified.

---

## StackMeter helpers

`StackMeter` has two primary methods:

```csharp
// Add count × sizeof(T) bytes
meter.Add<T>(int count = 1);

// Add sizeof(int) bytes — shorthand for a length-prefix slot
meter.AddLength();
```

Use `AddLength()` wherever your packer writes a 4-byte length or count field. This keeps the intent clear and avoids the magic constant.

---

## Handling null reference types

For reference types, decide up front whether null is a valid value for your type and if so how you represent it. The built-in convention is a length prefix of `−1`:

```csharp
public void PackUP(ref StackWriter writer, MyClass source)
{
    if (source == null)
    {
        writer.WriteLength(-1);
        return;
    }
    writer.WriteLength(0);   // signals "not null, data follows"
    // ... write fields
}

public void UnPack(ref StackReader reader, out MyClass destination)
{
    int marker = reader.ReadLength();
    if (marker < 0)
    {
        destination = null;
        return;
    }
    // ... read fields
    destination = new MyClass(...);
}
```

You are free to use any sentinel you like as long as `PackUP`, `UnPack`, and `GetSize` are all consistent.

---

## Conflict with the automatic packer

The automatic packer is a fallback. It only runs when no registered packer covers a type. Registering a custom `IPackagerMethod<T>` for a type causes SmartPackager to always use your implementation and never fall back to the automatic one.

If two non-generic packers register the same `TargetType`, SmartPackager throws at startup with a message identifying both conflicting classes.

---

## Testing a custom packer

The simplest correctness test is a roundtrip:

```csharp
var packer = Packager.Create<Color>();

var original = Color.FromArgb(255, 128, 64, 32);
packer.UnPack(packer.PackUP(original), 0, out Color restored);

Assert.AreEqual(original.ToArgb(), restored.ToArgb());
```

Also test that `CalcNeedSize` returns the correct value:

```csharp
int size = packer.CalcNeedSize(original);
byte[] buf = new byte[size];
packer.PackUP(original, buf, 0);   // must not throw or overflow
```
