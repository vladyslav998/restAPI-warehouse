using Application.Common.Errors;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Domain.Items;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Items.Commands;

public sealed record DeleteItemCommand(Guid Id) : IRequest<Either<ItemException, Unit>>;

public sealed class DeleteItemCommandHandler(
    IItemRepository itemRepository,
    IFileStorage fileStorage)
    : IRequestHandler<DeleteItemCommand, Either<ItemException, Unit>>
{
    public async Task<Either<ItemException, Unit>> Handle(
        DeleteItemCommand request,
        CancellationToken cancellationToken)
    {
        var itemId = new ItemId(request.Id);

        try
        {
            var item = await itemRepository.GetByIdAsync(itemId, cancellationToken);
            return await item.MatchAsync(
                async entity =>
                {
                    await itemRepository.DeleteAsync(entity, cancellationToken);
                    foreach (var attachment in entity.Attachments)
                    {
                        await fileStorage.DeleteAsync(attachment.StoragePath, cancellationToken);
                    }
                    return (Either<ItemException, Unit>)Unit.Default;
                },
                () => new ItemNotFoundException(itemId));
        }
        catch (Exception exception)
        {
            return new ItemUnhandledException(itemId, exception);
        }
    }
}
