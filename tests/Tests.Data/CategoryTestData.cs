using Domain.Categories;

namespace Tests.Data;

public static class CategoryTestData
{
    public static Category Electronics(string? name = null)
        => Category.New(CategoryId.New(), name ?? "Electronics");

    public static Category Furniture()
        => Category.New(CategoryId.New(), "Furniture");
}
