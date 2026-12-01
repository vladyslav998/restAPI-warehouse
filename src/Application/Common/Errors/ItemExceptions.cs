using Domain.Items;

namespace Application.Common.Errors;

public abstract class ItemException(
    ItemId itemId,
    string message,
    Exception? innerException = null) : Exception(message, innerException)
{
    public ItemId ItemId { get; } = itemId;
}

public sealed class ItemAlreadyExistsException(ItemId id)
    : ItemException(id, $"Item already exists: {id}");

public sealed class ItemNotFoundException(ItemId id)
    : ItemException(id, $"Item was not found: {id}");

public sealed class ItemGroupsNotFoundException(ItemId id, IReadOnlyCollection<Guid> missingGroupIds)
    : ItemException(id, $"Some categories were not found: {string.Join(", ", missingGroupIds)}")
{
    public IReadOnlyCollection<Guid> MissingGroupIds { get; } = missingGroupIds;
}

public sealed class ItemWarehouseNotFoundException(ItemId id, Guid warehouseId)
    : ItemException(id, $"Warehouse was not found: {warehouseId}")
{
    public Guid WarehouseId { get; } = warehouseId;
}

public sealed class ItemUnhandledException(ItemId id, Exception exception)
    : ItemException(id, $"Unexpected item error: {id}", exception);
