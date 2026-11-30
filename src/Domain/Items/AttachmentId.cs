namespace Domain.Items;

public sealed record AttachmentId(Guid Value)
{
    public static AttachmentId New() => new(Guid.NewGuid());
    public static AttachmentId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}
