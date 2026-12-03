using Domain.Categories;
using Domain.Items;
using Domain.Warehouses;

namespace Tests.Data;

public static class ItemTestData
{
    public static Item Laptop(WarehouseId warehouseId, params CategoryId[] categories)
        => Item.New(
            ItemId.New(),
            "Laptop Lenovo ThinkPad",
            "Business laptop for office work",
            warehouseId,
            categories,
            12,
            ItemAttributes.Create("SKU-LAP-001", "pcs", 1.45m, "Lenovo"));
}
