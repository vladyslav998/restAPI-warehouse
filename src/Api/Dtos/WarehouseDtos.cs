using Domain.Warehouses;

namespace Api.Dtos;

public sealed record CreateWarehouseRequest(string Name, string Address);

public sealed record WarehouseDto(Guid Id, string Name, string Address, DateTime CreatedAt)
{
    public static WarehouseDto FromDomainModel(Warehouse warehouse)
        => new(warehouse.Id.Value, warehouse.Name, warehouse.Address, warehouse.CreatedAt);
}
