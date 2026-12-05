using Api.Dtos;
using Api.Modules.Errors;
using Application.Categories.Commands;
using Application.Common.Interfaces.Queries;
using Domain.Categories;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("categories")]
public class CategoriesController(
    ISender sender,
    ICategoryQueries categoryQueries) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(
        [FromBody] CreateCategoryDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateCategoryCommand { Name = request.Name };
        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<CategoryDto>>(
            c => CreatedAtAction(nameof(GetById), new { id = c.Id.Value }, CategoryDto.FromDomainModel(c)),
            e => e.ToObjectResult());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CategoryDto>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(nameof(id), "Id must not be empty.");
            return ValidationProblem(ModelState);
        }

        var entity = await categoryQueries.GetByIdAsync(new CategoryId(id), cancellationToken);

        return entity.Match<ActionResult<CategoryDto>>(
            c => Ok(CategoryDto.FromDomainModel(c)),
            () => NotFound());
    }
}