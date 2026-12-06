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
public sealed class CategoriesController(ISender sender, ICategoryQueries queries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll(CancellationToken cancellationToken)
    {
        var categories = await queries.GetAllAsync(cancellationToken);
        return Ok(categories.Select(CategoryDto.FromDomainModel).ToArray());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CategoryDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(
                "id",
                "The id must not be an empty GUID.");

            return ValidationProblem(ModelState);
        }

        var result = await queries.GetByIdAsync(new CategoryId(id), cancellationToken);
        return result.Match<ActionResult<CategoryDto>>(
            category => Ok(CategoryDto.FromDomainModel(category)),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(
        CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreateCategoryCommand(request.Name), cancellationToken);
        return result.Match<ActionResult<CategoryDto>>(
            category => CreatedAtAction(nameof(GetById), new { id = category.Id.Value },
                CategoryDto.FromDomainModel(category)),
            error => error.ToObjectResult());
    }
}
