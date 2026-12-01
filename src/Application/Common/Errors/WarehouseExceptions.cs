using Domain.Warehouses;

namespace Application.Common.Errors;

public abstract class WarehouseException(
    WarehouseId warehouseId,
    string message,
    Exception? innerException = null) : Exception(message, innerException)
{
    public WarehouseId WarehouseId { get; } = warehouseId;
}

public sealed class WarehouseAlreadyExistsException(WarehouseId id)
    : WarehouseException(id, $"Warehouse already exists: {id}");

public sealed class WarehouseNotFoundException(WarehouseId id)
    : WarehouseException(id, $"Warehouse was not found: {id}");

public sealed class WarehouseUnhandledException(WarehouseId id, Exception exception)
    : WarehouseException(id, $"Unexpected warehouse error: {id}", exception);
