using Application.Common.Errors;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Domain.Categories;
using Domain.Items;
using LanguageExt;
using MediatR;

namespace Application.Items.Commands;

public sealed record UpdateItemCommand(
    Guid Id,
    string Title,
    string Description,
    IReadOnlyCollection<Guid> CategoryIds,
    decimal Quantity,
    ItemAttributes? Attributes)
    : IRequest<Either<ItemException, Item>>;

public sealed class UpdateItemCommandHandler(
    IItemRepository itemRepository,
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateItemCommand, Either<ItemException, Item>>
{
    public async Task<Either<ItemException, Item>> Handle(
        UpdateItemCommand request,
        CancellationToken cancellationToken)
    {
        var itemId = new ItemId(request.Id);

        try
        {
            await unitOfWork.BeginTransactionAsync(cancellationToken);
            var result = await UpdateInsideTransactionAsync(itemId, request, cancellationToken);

            if (result.IsRight)
            {
                await unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            else
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
            }

            return result;
        }
        catch (Exception exception)
        {
            try
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
            }
            catch
            {
                // Preserve the original infrastructure exception.
            }

            return new ItemUnhandledException(itemId, exception);
        }
    }

    private async Task<Either<ItemException, Item>> UpdateInsideTransactionAsync(
        ItemId itemId,
        UpdateItemCommand request,
        CancellationToken cancellationToken)
    {
        return await itemRepository.GetByIdAsync(itemId, cancellationToken).MatchAsync(
            item => CheckTitleAndUpdateAsync(item, request, cancellationToken),
            () => Task.FromResult<Either<ItemException, Item>>(new ItemNotFoundException(itemId)));
    }

    private async Task<Either<ItemException, Item>> CheckTitleAndUpdateAsync(
        Item item,
        UpdateItemCommand request,
        CancellationToken cancellationToken)
    {
        return await itemRepository.GetByTitleAsync(request.Title.Trim(), cancellationToken).MatchAsync(
            duplicate => duplicate.Id == item.Id
                ? CheckCategoriesAndUpdateAsync(item, request, cancellationToken)
                : Task.FromResult<Either<ItemException, Item>>(new ItemAlreadyExistsException(duplicate.Id)),
            () => CheckCategoriesAndUpdateAsync(item, request, cancellationToken));
    }

    private async Task<Either<ItemException, Item>> CheckCategoriesAndUpdateAsync(
        Item item,
        UpdateItemCommand request,
        CancellationToken cancellationToken)
    {
        var categoryIds = request.CategoryIds.Distinct().Select(id => new CategoryId(id)).ToArray();
        var existingIds = await categoryRepository.GetExistingIdsAsync(categoryIds, cancellationToken);
        var missingIds = categoryIds.Except(existingIds).Select(id => id.Value).ToArray();

        if (missingIds.Length > 0)
        {
            return new ItemGroupsNotFoundException(item.Id, missingIds);
        }

        item.UpdateDetails(request.Title, request.Description, categoryIds, request.Quantity, request.Attributes);
        return await itemRepository.UpdateAsync(item, cancellationToken);
    }
}
