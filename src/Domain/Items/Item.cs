using Domain.Categories;
using Domain.Warehouses;

namespace Domain.Items;

public sealed class Item
{
    public ItemId Id { get; private set; } = ItemId.Empty();
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Quantity { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public WarehouseId WarehouseId { get; private set; } = WarehouseId.Empty();
    public ItemAttributes Attributes { get; private set; } = ItemAttributes.Empty();

    public Warehouse? Warehouse { get; private set; }
    public ICollection<ItemCategory> ItemCategories { get; private set; } = new List<ItemCategory>();
    public ICollection<ItemAttachment> Attachments { get; private set; } = new List<ItemAttachment>();

    private Item() { }

    private Item(
        ItemId id,
        string title,
        string description,
        WarehouseId warehouseId,
        decimal quantity,
        ItemAttributes attributes,
        DateTime createdAt)
    {
        Id = id;
        Title = title.Trim();
        Description = description.Trim();
        WarehouseId = warehouseId;
        Quantity = quantity;
        Attributes = attributes ?? ItemAttributes.Empty();
        CreatedAt = DateTime.SpecifyKind(createdAt, DateTimeKind.Utc);
    }

    public static Item New(
        ItemId id,
        string title,
        string description,
        WarehouseId warehouseId,
        IEnumerable<CategoryId> categoryIds,
        decimal quantity,
        ItemAttributes? attributes = null)
    {
        var item = new Item(id, title, description, warehouseId, quantity,
            attributes ?? ItemAttributes.Empty(), DateTime.UtcNow);
        item.SetCategories(categoryIds);
        return item;
    }

    public void UpdateDetails(
        string title,
        string description,
        IEnumerable<CategoryId> categoryIds,
        decimal quantity,
        ItemAttributes? attributes)
    {
        Title = title.Trim();
        Description = description.Trim();
        Quantity = quantity;
        Attributes = attributes ?? ItemAttributes.Empty();
        SetCategories(categoryIds);
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddAttachment(ItemAttachment attachment)
        => Attachments.Add(attachment);

    public void SetCategories(IEnumerable<CategoryId> categoryIds)
    {
        var requestedIds = categoryIds.Distinct().ToHashSet();

        // Keep existing link entities that are still required. This is important
        // for EF Core tracking: removing and recreating the same composite key
        // in one DbContext can cause an identity-tracking conflict.
        var linksToRemove = ItemCategories
            .Where(link => !requestedIds.Contains(link.CategoryId))
            .ToArray();

        foreach (var link in linksToRemove)
        {
            ItemCategories.Remove(link);
        }

        var existingIds = ItemCategories.Select(link => link.CategoryId).ToHashSet();
        foreach (var categoryId in requestedIds.Where(id => !existingIds.Contains(id)))
        {
            ItemCategories.Add(ItemCategory.New(Id, categoryId));
        }
    }
}
