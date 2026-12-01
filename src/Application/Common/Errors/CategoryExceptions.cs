using Domain.Categories;

namespace Application.Common.Errors;

public abstract class CategoryException(
    CategoryId categoryId,
    string message,
    Exception? innerException = null) : Exception(message, innerException)
{
    public CategoryId CategoryId { get; } = categoryId;
}

public sealed class CategoryAlreadyExistsException(CategoryId id)
    : CategoryException(id, $"Category already exists: {id}");

public sealed class CategoryNotFoundException(CategoryId id)
    : CategoryException(id, $"Category was not found: {id}");

public sealed class CategoryUnhandledException(CategoryId id, Exception exception)
    : CategoryException(id, $"Unexpected category error: {id}", exception);
