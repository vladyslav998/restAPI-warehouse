using Application.Common.Errors;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Domain.Categories;
using Domain.Items;
using Domain.Warehouses;
using LanguageExt;
using MediatR;

namespace Application.Items.Commands;

public sealed record CreateItemCommand(
    string Title,
    string Description,
    Guid WarehouseId,
    IReadOnlyCollection<Guid> CategoryIds,
    decimal Quantity,
    ItemAttributes? Attributes)
    : IRequest<Either<ItemException, Item>>;

public sealed class CreateItemCommandHandler(
    IItemRepository itemRepository,
    IWarehouseRepository warehouseRepository,
    ICategoryRepository categoryRepository,
    INotificationService notificationService)
    : IRequestHandler<CreateItemCommand, Either<ItemException, Item>>
{
    public async Task<Either<ItemException, Item>> Handle(
        CreateItemCommand request,
        CancellationToken cancellationToken)
    {
        var itemId = ItemId.New();
        try
        {
            var existing = await itemRepository.GetByTitleAsync(request.Title.Trim(), cancellationToken);
            return await existing.MatchAsync(
                item => new ItemAlreadyExistsException(item.Id),
                () => CreateAfterTitleCheckAsync(itemId, request, cancellationToken));
        }
        catch (Exception exception)
        {
            return new ItemUnhandledException(itemId, exception);
        }
    }

    private async Task<Either<ItemException, Item>> CreateAfterTitleCheckAsync(
        ItemId itemId,
        CreateItemCommand request,
        CancellationToken cancellationToken)
    {
        var warehouseId = new WarehouseId(request.WarehouseId);

        var warehouse = await warehouseRepository.GetByIdAsync(warehouseId, cancellationToken);
        return await warehouse.MatchAsync(
            _ => CreateAfterWarehouseCheckAsync(itemId, warehouseId, request, cancellationToken),
            () => new ItemWarehouseNotFoundException(itemId, request.WarehouseId));
    }

    private async Task<Either<ItemException, Item>> CreateAfterWarehouseCheckAsync(
        ItemId itemId,
        WarehouseId warehouseId,
        CreateItemCommand request,
        CancellationToken cancellationToken)
    {
        var categoryIds = request.CategoryIds.Distinct().Select(id => new CategoryId(id)).ToArray();
        var existingIds = await categoryRepository.GetExistingIdsAsync(categoryIds, cancellationToken);
        var missingIds = categoryIds.Except(existingIds).Select(id => id.Value).ToArray();

        if (missingIds.Length > 0)
        {
            return new ItemGroupsNotFoundException(itemId, missingIds);
        }

        var item = Item.New(
            itemId,
            request.Title,
            request.Description,
            warehouseId,
            categoryIds,
            request.Quantity,
            request.Attributes);

        var createdItem = await itemRepository.AddAsync(item, cancellationToken);
        await notificationService.NotifyItemCreatedAsync(createdItem, cancellationToken);
        return createdItem;
    }
}
