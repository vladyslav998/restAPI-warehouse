using Domain.Warehouses;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IWarehouseRepository
{
    Task<Option<Warehouse>> GetByIdAsync(WarehouseId id, CancellationToken cancellationToken);
    Task<Option<Warehouse>> GetByNameAsync(string name, CancellationToken cancellationToken);
    Task<Warehouse> AddAsync(Warehouse warehouse, CancellationToken cancellationToken);
}
