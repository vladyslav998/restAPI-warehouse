using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Items;
using Domain.Warehouses;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class ItemRepository(ApplicationDbContext context) : IItemRepository, IItemQueries
{
    public async Task<Option<Item>> GetByIdAsync(ItemId id, CancellationToken cancellationToken)
    {
        var item = await context.Items
            .Include(x => x.Warehouse)
            .Include(x => x.ItemCategories)
                .ThenInclude(link => link.Category)
            .Include(x => x.Attachments)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return item ?? Option<Item>.None;
    }

    public async Task<Option<Item>> GetByTitleAsync(string title, CancellationToken cancellationToken)
    {
        var item = await context.Items
            .FirstOrDefaultAsync(x => x.Title == title, cancellationToken);
        return item ?? Option<Item>.None;
    }

    public async Task<Item> AddAsync(Item item, CancellationToken cancellationToken)
    {
        await context.Items.AddAsync(item, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<Item> UpdateAsync(Item item, CancellationToken cancellationToken)
    {
        await context.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task DeleteAsync(Item item, CancellationToken cancellationToken)
    {
        context.Items.Remove(item);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<ItemAttachment> AddAttachmentAsync(
        ItemAttachment attachment,
        CancellationToken cancellationToken)
    {
        await context.ItemAttachments.AddAsync(attachment, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return attachment;
    }

    public async Task DeleteAttachmentAsync(ItemAttachment attachment, CancellationToken cancellationToken)
    {
        context.ItemAttachments.Remove(attachment);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Item>> GetAllAsync(CancellationToken cancellationToken)
        => await BuildReadQuery()
            .OrderBy(x => x.Title)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Item>> GetByWarehouseIdAsync(
        WarehouseId warehouseId,
        CancellationToken cancellationToken)
        => await BuildReadQuery()
            .Where(x => x.WarehouseId == warehouseId)
            .OrderBy(x => x.Title)
            .ToListAsync(cancellationToken);

    private IQueryable<Item> BuildReadQuery()
        => context.Items
            .AsNoTracking()
            .Include(x => x.Warehouse)
            .Include(x => x.ItemCategories)
                .ThenInclude(link => link.Category)
            .Include(x => x.Attachments);
}
