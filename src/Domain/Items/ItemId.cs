namespace Domain.Items;

public sealed record ItemId(Guid Value)
{
    public static ItemId New() => new(Guid.NewGuid());
    public static ItemId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}
