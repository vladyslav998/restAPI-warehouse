using Domain.Items;
using Domain.Warehouses;

namespace Application.Common.Interfaces.Queries;

public interface IItemQueries
{
    Task<IReadOnlyList<Item>> GetAllAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<Item>> GetByWarehouseIdAsync(WarehouseId warehouseId, CancellationToken cancellationToken);
}
