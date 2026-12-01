using Application.Common.Errors;
using Application.Common.Interfaces.Repositories;
using Domain.Categories;
using LanguageExt;
using MediatR;

namespace Application.Categories.Commands;

public sealed record CreateCategoryCommand(string Name)
    : IRequest<Either<CategoryException, Category>>;

public sealed class CreateCategoryCommandHandler(ICategoryRepository repository)
    : IRequestHandler<CreateCategoryCommand, Either<CategoryException, Category>>
{
    public async Task<Either<CategoryException, Category>> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var categoryId = CategoryId.New();

        try
        {
            var existing = await repository.GetByNameAsync(request.Name.Trim(), cancellationToken);
            return await existing.MatchAsync(
                category => new CategoryAlreadyExistsException(category.Id),
                async () => (Either<CategoryException, Category>)await repository.AddAsync(
                    Category.New(categoryId, request.Name), cancellationToken));
        }
        catch (Exception exception)
        {
            return new CategoryUnhandledException(categoryId, exception);
        }
    }
}
