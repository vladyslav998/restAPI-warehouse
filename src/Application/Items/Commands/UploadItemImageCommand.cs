using Application.Common.Errors;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Domain.Items;
using LanguageExt;
using MediatR;

namespace Application.Items.Commands;

public sealed record UploadItemImageCommand(
    Guid ItemId,
    string OriginalName,
    string Extension,
    long Length,
    Stream Content)
    : IRequest<Either<ItemException, ItemAttachment>>;

public sealed class UploadItemImageCommandHandler(
    IItemRepository itemRepository,
    IFileStorage fileStorage)
    : IRequestHandler<UploadItemImageCommand, Either<ItemException, ItemAttachment>>
{
    public async Task<Either<ItemException, ItemAttachment>> Handle(
        UploadItemImageCommand request,
        CancellationToken cancellationToken)
    {
        var itemId = new ItemId(request.ItemId);
        try
        {
            var item = await itemRepository.GetByIdAsync(itemId, cancellationToken);
            return await item.MatchAsync(
                _ => SaveAttachmentAsync(itemId, request, cancellationToken),
                () => new ItemNotFoundException(itemId));
        }
        catch (Exception exception)
        {
            return new ItemUnhandledException(itemId, exception);
        }
    }

    private async Task<Either<ItemException, ItemAttachment>> SaveAttachmentAsync(
        ItemId itemId,
        UploadItemImageCommand request,
        CancellationToken cancellationToken)
    {
        var attachmentId = AttachmentId.New();
        var relativePath = $"{itemId.Value:D}/{attachmentId.Value:D}{request.Extension.ToLowerInvariant()}";
        var attachment = ItemAttachment.New(
            attachmentId,
            Path.GetFileName(request.OriginalName),
            relativePath,
            itemId);

        try
        {
            await itemRepository.AddAttachmentAsync(attachment, cancellationToken);
            await fileStorage.SaveAsync(relativePath, request.Content, cancellationToken);
            return attachment;
        }
        catch (Exception exception)
        {
            try
            {
                await itemRepository.DeleteAttachmentAsync(attachment, cancellationToken);
                await fileStorage.DeleteAsync(relativePath, cancellationToken);
            }
            catch
            {
                // The original error is the useful one for the API response.
            }

            return new ItemUnhandledException(itemId, exception);
        }
    }
}
