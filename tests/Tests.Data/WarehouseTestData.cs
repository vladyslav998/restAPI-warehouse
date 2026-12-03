using Domain.Warehouses;

namespace Tests.Data;

public static class WarehouseTestData
{
    public static Warehouse MainWarehouse(string? name = null)
        => Warehouse.New(WarehouseId.New(), name ?? "Main warehouse", "Kyiv, Industrialna Street 1");
}
