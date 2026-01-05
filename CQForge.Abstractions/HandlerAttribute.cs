namespace CQForge.Abstractions;

[AttributeUsage(AttributeTargets.Method)]
public class HandlerAttribute(Type handlerType) : Attribute
{
    public Type HandlerType { get; } = handlerType;
}
