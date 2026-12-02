using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Warehouses;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class WarehouseRepository(ApplicationDbContext context)
    : IWarehouseRepository, IWarehouseQueries
{
    public async Task<Option<Warehouse>> GetByIdAsync(WarehouseId id, CancellationToken cancellationToken)
    {
        var warehouse = await context.Warehouses
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return warehouse ?? Option<Warehouse>.None;
    }

    public async Task<Option<Warehouse>> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        var warehouse = await context.Warehouses
            .FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
        return warehouse ?? Option<Warehouse>.None;
    }

    public async Task<Warehouse> AddAsync(Warehouse warehouse, CancellationToken cancellationToken)
    {
        await context.Warehouses.AddAsync(warehouse, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return warehouse;
    }

    public async Task<IReadOnlyList<Warehouse>> GetAllAsync(CancellationToken cancellationToken)
        => await context.Warehouses.OrderBy(x => x.Name).ToListAsync(cancellationToken);
}
