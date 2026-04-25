namespace dod_autochess_poc.Core.Systems;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class ReadsAttribute(Type componentType) : Attribute
{
    public Type ComponentType { get; } = componentType;
}