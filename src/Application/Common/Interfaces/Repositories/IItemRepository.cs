using Domain.Items;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IItemRepository
{
    Task<Option<Item>> GetByIdAsync(ItemId id, CancellationToken cancellationToken);
    Task<Option<Item>> GetByTitleAsync(string title, CancellationToken cancellationToken);
    Task<Item> AddAsync(Item item, CancellationToken cancellationToken);
    Task<Item> UpdateAsync(Item item, CancellationToken cancellationToken);
    Task DeleteAsync(Item item, CancellationToken cancellationToken);
    Task<ItemAttachment> AddAttachmentAsync(ItemAttachment attachment, CancellationToken cancellationToken);
    Task DeleteAttachmentAsync(ItemAttachment attachment, CancellationToken cancellationToken);
}
