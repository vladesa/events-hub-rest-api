using Application.Categories.Exceptions;
using Application.Common.Interfaces.Repositories;
using Domain.Categories;
using LanguageExt;
using MediatR;

namespace Application.Categories.Commands;

public record CreateCategoryCommand : IRequest<Either<CategoryException, Category>>
{
    public required string Name { get; init; }
}

public class CreateCategoryCommandHandler(
    ICategoryRepository categoryRepository)
    : IRequestHandler<CreateCategoryCommand, Either<CategoryException, Category>>
{
    public async Task<Either<CategoryException, Category>> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        var existingCategory = await categoryRepository.GetByNameAsync(request.Name, cancellationToken);

        return await existingCategory.Match(
            c => Task.FromResult<Either<CategoryException, Category>>(new CategoryAlreadyExistsException(c.Id)),
            () => CreateEntity(request.Name, cancellationToken));
    }

    private async Task<Either<CategoryException, Category>> CreateEntity(
        string name,
        CancellationToken cancellationToken)
    {
        try
        {
            var category = Category.New(CategoryId.New(), name);
            return await categoryRepository.AddAsync(category, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UnhandledCategoryException(CategoryId.Empty(), exception);
        }
    }
}