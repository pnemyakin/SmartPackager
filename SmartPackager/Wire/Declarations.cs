namespace SmartPackager;

/// <summary>Allocate this sealed data class without running a constructor or field initializers.
/// Only public mutable instance fields are allowed. Omitted fields on a new instance retain
/// their zero values. Use only for data that requires no initialization or resource ownership.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class PackWithoutConstructorAttribute : Attribute { }

/// <summary>Bind parameters to stored members by name (ordinal, ignoring case) and exact type.</summary>
[AttributeUsage(AttributeTargets.Constructor)]
public sealed class PackConstructorAttribute : Attribute { }

/// <summary>Allow one concrete instance type in a closed union. Zero is reserved for null.</summary>
[AttributeUsage(AttributeTargets.Interface | AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class PackUnionAttribute(ushort tag, Type type) : Attribute
{
    public ushort Tag { get; } = tag;
    public Type Type { get; } = type;
}

/// <summary>Generate one multi-argument message, sharing one identity context across its values.</summary>
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class PackGroupAttribute(string name, params Type[] elements) : Attribute
{
    public string Name { get; } = name;
    public Type[] Elements { get; } = elements;
    public bool Compatible { get; set; }
}
