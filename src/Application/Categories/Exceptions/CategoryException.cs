using Domain.Categories;

namespace Application.Categories.Exceptions;

public abstract class CategoryException(
    CategoryId categoryId,
    string message,
    Exception? innerException = null)
    : Exception(message, innerException)
{
    public CategoryId CategoryId { get; } = categoryId;
}

public class CategoryAlreadyExistsException(CategoryId categoryId)
    : CategoryException(categoryId, $"Category with id '{categoryId}' already exists.");

public class CategoryNotFoundException(CategoryId categoryId)
    : CategoryException(categoryId, $"Category with id '{categoryId}' not found.");

public class UnhandledCategoryException(CategoryId categoryId, Exception innerException)
    : CategoryException(categoryId, "Unexpected error occurred while processing category.", innerException);