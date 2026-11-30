using Domain.Categories;

namespace Domain.Items;

/// <summary>Explicit many-to-many link. The two foreign keys form its primary key.</summary>
public sealed class ItemCategory
{
    public ItemId ItemId { get; private set; } = ItemId.Empty();
    public CategoryId CategoryId { get; private set; } = CategoryId.Empty();
    public Item? Item { get; private set; }
    public Category? Category { get; private set; }

    private ItemCategory() { }

    private ItemCategory(ItemId itemId, CategoryId categoryId)
    {
        ItemId = itemId;
        CategoryId = categoryId;
    }

    public static ItemCategory New(ItemId itemId, CategoryId categoryId)
        => new(itemId, categoryId);
}
