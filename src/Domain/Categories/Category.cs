using Domain.Items;

namespace Domain.Categories;

public sealed class Category
{
    public CategoryId Id { get; private set; } = CategoryId.Empty();
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public ICollection<ItemCategory> ItemCategories { get; private set; } = new List<ItemCategory>();

    private Category() { }

    private Category(CategoryId id, string name, DateTime createdAt)
    {
        Id = id;
        Name = name.Trim();
        CreatedAt = DateTime.SpecifyKind(createdAt, DateTimeKind.Utc);
    }

    public static Category New(CategoryId id, string name)
        => new(id, name, DateTime.UtcNow);
}
