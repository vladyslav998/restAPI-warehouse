namespace Domain.Items;

public sealed class ItemAttachment
{
    public AttachmentId Id { get; private set; } = AttachmentId.Empty();
    public string OriginalName { get; private set; } = string.Empty;
    public string StoragePath { get; private set; } = string.Empty;
    public ItemId ItemId { get; private set; } = ItemId.Empty();
    public DateTime CreatedAt { get; private set; }
    public Item? Item { get; private set; }

    private ItemAttachment() { }

    private ItemAttachment(
        AttachmentId id,
        string originalName,
        string storagePath,
        ItemId itemId,
        DateTime createdAt)
    {
        Id = id;
        OriginalName = originalName;
        StoragePath = storagePath;
        ItemId = itemId;
        CreatedAt = DateTime.SpecifyKind(createdAt, DateTimeKind.Utc);
    }

    public static ItemAttachment New(
        AttachmentId id,
        string originalName,
        string storagePath,
        ItemId itemId)
        => new(id, originalName, storagePath, itemId, DateTime.UtcNow);
}
