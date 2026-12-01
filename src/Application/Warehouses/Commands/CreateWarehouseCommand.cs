using Application.Common.Errors;
using Application.Common.Interfaces.Repositories;
using Domain.Warehouses;
using LanguageExt;
using MediatR;

namespace Application.Warehouses.Commands;

public sealed record CreateWarehouseCommand(string Name, string Address)
    : IRequest<Either<WarehouseException, Warehouse>>;

public sealed class CreateWarehouseCommandHandler(IWarehouseRepository repository)
    : IRequestHandler<CreateWarehouseCommand, Either<WarehouseException, Warehouse>>
{
    public async Task<Either<WarehouseException, Warehouse>> Handle(
        CreateWarehouseCommand request,
        CancellationToken cancellationToken)
    {
        var warehouseId = WarehouseId.New();

        try
        {
            var existing = await repository.GetByNameAsync(request.Name.Trim(), cancellationToken);
            return await existing.MatchAsync(
                warehouse => new WarehouseAlreadyExistsException(warehouse.Id),
                async () => (Either<WarehouseException, Warehouse>)await repository.AddAsync(
                    Warehouse.New(warehouseId, request.Name, request.Address), cancellationToken));
        }
        catch (Exception exception)
        {
            return new WarehouseUnhandledException(warehouseId, exception);
        }
    }
}
