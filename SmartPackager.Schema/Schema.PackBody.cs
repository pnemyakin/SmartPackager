using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using static System.Globalization.CultureInfo;

namespace SmartPackager.Schema;

internal sealed partial class Node
{
    // Even a constant body has a variable envelope (null, new instance or back reference).
    internal int BodySize = -1;
    internal bool BodyFactory;
    internal bool DelayedRegistration => Constructor != null || BodyFactory;
}

internal sealed partial class SchemaModel
{
    private sealed class Body(INamedTypeSymbol codec, int version, int fixedSize, Lifetime lifetime, ITypeSymbol[] arguments,
        bool factory, bool bypass)
    {
        internal readonly INamedTypeSymbol Codec = codec;
        internal readonly int Version = version;
        internal readonly int FixedSize = fixedSize;
        internal readonly Lifetime Lifetime = lifetime;
        internal readonly ITypeSymbol[] Arguments = arguments;
        internal readonly bool Factory = factory;
        internal readonly bool Bypass = bypass;
    }

    private readonly Dictionary<ITypeSymbol, Body> bodies = new(SymbolEqualityComparer.Default);

    private void RegisterBody(INamedTypeSymbol codec, AttributeData marker)
    {
        var location = marker.ApplicationSyntaxReference?.GetSyntax().GetLocation();
        void Fail(string reason) => Error(location, Cs(codec), reason);
        if (!codec.IsStatic || codec.IsGenericType || FileLocal(codec) ||
            !compilation.IsSymbolAccessibleWithin(codec, compilation.Assembly) ||
            marker.AttributeClass?.TypeArguments[0] is not INamedTypeSymbol
                { TypeKind: TypeKind.Class, IsAbstract: false, IsUnboundGenericType: false, SpecialType: SpecialType.None } type ||
            FileLocal(type) || !compilation.IsSymbolAccessibleWithin(type, compilation.Assembly))
        {
            Fail("PackBody requires an accessible static codec and a closed concrete class");
            return;
        }
        var a = marker.ConstructorArguments;
        if (a.Length != 3 || a[0].Value is not int version || version < 1 ||
            a[1].Value is not int fixedSize || fixedSize < -1 || fixedSize == int.MaxValue ||
            a[2].Value is not int ownership ||
            (Lifetime)ownership is not (Lifetime.Unknown or Lifetime.Independent or Lifetime.Transferred))
        {
            Fail("PackBody requires a positive version, fixedSize from -1 to Int32.MaxValue - 1 and a valid non-borrowed class lifetime");
            return;
        }
        if (bodies.ContainsKey(type) || codecs.Any(c => c.ConstructorArguments.Length == 5 &&
            Same(c.ConstructorArguments[0].Value as ITypeSymbol, type)))
        {
            Fail($"Conflicting PackBody or PackCodec declarations for {Cs(type)}");
            return;
        }

        // Write is required for both constant and measured bodies. Select one
        // complete set so unrelated overloads cannot change the dependency list.
        var adapter = compilation.GetTypeByMetadataName("SmartPackager.WireCodec`1");
        var number = compilation.GetSpecialType(SpecialType.System_Int32);
        var nothing = compilation.GetSpecialType(SpecialType.System_Void);
        ITypeSymbol[]? arguments = null;
        bool factory = false;
        foreach (var m in codec.GetMembers("Write").OfType<IMethodSymbol>())
        {
            if (m.Parameters.Length < 2 || m.Parameters.Skip(2).Any(p =>
                p.Type is not INamedTypeSymbol t || !Same(t.OriginalDefinition, adapter))) continue;
            var args = m.Parameters.Skip(2).Select(p => ((INamedTypeSymbol)p.Type).TypeArguments[0]).ToArray();
            if (!Operation(codec, "Write", "WireWriter", type, nothing, args, m) ||
                fixedSize < 0 && !Operation(codec, "Measure", "MeasureContext", type, number, args)) continue;
            bool fill = Operation(codec, "Read", "WireReader", type, nothing, args);
            bool create = Operation(codec, "Read", "WireReader", null, type, args);
            if (!fill && !create) continue;
            if (fill && create || arguments != null)
            {
                Fail("Ambiguous PackBody operations. Provide exactly one matching set and one form of Read");
                return;
            }
            arguments = args;
            factory = create;
        }
        if (arguments == null)
        {
            string measure = fixedSize < 0 ? $"static int Measure(ref MeasureContext, {Cs(type)}), " : "";
            Fail($"PackBody requires accessible {measure}static void Write(ref WireWriter, {Cs(type)}) " +
                $"and either void Read(ref WireReader, {Cs(type)}) or " +
                $"{Cs(type)} Read(ref WireReader). Append the same WireCodec<TChild> parameters to each operation");
            return;
        }

        bool bypass = Has(type, "SmartPackager.PackWithoutConstructorAttribute");
        if (bypass && factory)
        {
            Fail("PackWithoutConstructor requires the filling form of PackBody.Read");
            return;
        }
        if (bypass && !CanBypassConstructor(type, location, Cs(type))) return;
        if (!factory && !bypass)
        {
            var ctor = type.InstanceConstructors.FirstOrDefault(c => c.Parameters.Length == 0 &&
                compilation.IsSymbolAccessibleWithin(c, compilation.Assembly));
            if (ctor == null || type.InstanceConstructors.Any(c => c.Parameters.Length > 0 &&
                    Has(c, "SmartPackager.PackConstructorAttribute")) ||
                !Has(ctor, "System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute") && HasRequiredMembers(type))
            {
                Fail($"Filling {Cs(type)} requires an accessible parameterless constructor satisfying all required members. " +
                    $"Use static {Cs(type)} Read(ref WireReader, ...) to construct it yourself");
                return;
            }
        }
        bodies.Add(type, new Body(codec, version, fixedSize, (Lifetime)ownership, arguments, factory, bypass));
    }

    private static bool HasRequiredMembers(INamedTypeSymbol type)
    {
        for (var t = type; t != null; t = t.BaseType)
            if (t.GetMembers().Any(m => m is IFieldSymbol { IsRequired: true } or IPropertySymbol { IsRequired: true }))
                return true;
        return false;
    }

    // Install the node before following injected codecs so a body can refer to
    // itself directly, through a collection or through another generated type.
    private void BindBody(Node n, Body body, Location? location, string path, int depth)
    {
        n.Shape = Shape.Body;
        n.Codec = Cs(body.Codec);
        n.BodyFactory = body.Factory;
        n.BodySize = body.FixedSize;
        n.BypassConstructor = body.Bypass;
        n.Lifetime = body.Lifetime;
        n.Format = FormattableString.Invariant($"body:{n.Type}:{n.Codec}:{body.Version}:{(body.Factory ? "create" : "fill")}");
        if (n.BodySize >= 0) n.Format += ":fixed(" + n.BodySize.ToString(InvariantCulture) + ")";
        if (body.Arguments.Length == 0) return;
        n.CodecArguments = body.Arguments.Select((arg, i) =>
            Add(arg, location, path + ".body" + i.ToString(InvariantCulture), depth + 1)).ToArray();
        if (n.BodySize >= 0 && n.CodecArguments.Any(child => child.Size < 0))
            Error(location, path, "PackBody with fixedSize requires fixed-size children. Omit fixedSize and supply Measure for variable children");
        n.Format += ":items(" + string.Join(",", n.CodecArguments.Select(x => x.Type)) + ")";
    }
}
