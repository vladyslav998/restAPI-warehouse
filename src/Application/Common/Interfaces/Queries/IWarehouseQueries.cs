using Domain.Warehouses;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IWarehouseQueries
{
    Task<IReadOnlyList<Warehouse>> GetAllAsync(CancellationToken cancellationToken);
    Task<Option<Warehouse>> GetByIdAsync(WarehouseId id, CancellationToken cancellationToken);
}
