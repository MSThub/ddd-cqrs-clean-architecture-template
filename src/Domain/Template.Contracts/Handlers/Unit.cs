namespace Template.Contracts.Handlers;

public sealed class Unit
{
    public static readonly Unit Value = new();
    private Unit() { }
}
