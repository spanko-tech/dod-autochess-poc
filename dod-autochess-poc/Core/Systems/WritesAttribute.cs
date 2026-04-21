namespace dod_autochess_poc.Core.Systems;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class WritesAttribute(Type componentType) : Attribute
{
    public Type ComponentType { get; } = componentType;
}