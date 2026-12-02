using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Categories;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public sealed class CategoryRepository(ApplicationDbContext context)
    : ICategoryRepository, ICategoryQueries
{
    public async Task<Option<Category>> GetByIdAsync(CategoryId id, CancellationToken cancellationToken)
    {
        var category = await context.Categories
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return category ?? Option<Category>.None;
    }

    public async Task<Option<Category>> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        var category = await context.Categories
            .FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
        return category ?? Option<Category>.None;
    }

    public async Task<IReadOnlyList<CategoryId>> GetExistingIdsAsync(
        IReadOnlyCollection<CategoryId> ids,
        CancellationToken cancellationToken)
    {
        var requestedIds = ids.Distinct().ToArray();
        return await context.Categories
            .AsNoTracking()
            .Where(category => requestedIds.Contains(category.Id))
            .Select(category => category.Id)
            .ToArrayAsync(cancellationToken);
    }

    public async Task<Category> AddAsync(Category category, CancellationToken cancellationToken)
    {
        await context.Categories.AddAsync(category, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return category;
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken)
        => await context.Categories.OrderBy(x => x.Name).ToListAsync(cancellationToken);
}
