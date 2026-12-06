using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Warehouses.Commands;
using Domain.Warehouses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("warehouses")]
public sealed class WarehousesController(
    ISender sender,
    IWarehouseQueries queries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WarehouseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var warehouses = await queries.GetAllAsync(cancellationToken);
        return Ok(warehouses.Select(WarehouseDto.FromDomainModel).ToArray());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WarehouseDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(
                "id",
                "The id must not be an empty GUID.");

            return ValidationProblem(ModelState);
        }

        var result = await queries.GetByIdAsync(new WarehouseId(id), cancellationToken);
        return result.Match<ActionResult<WarehouseDto>>(
            warehouse => Ok(WarehouseDto.FromDomainModel(warehouse)),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<WarehouseDto>> Create(
        CreateWarehouseRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreateWarehouseCommand(request.Name, request.Address), cancellationToken);
        return result.Match<ActionResult<WarehouseDto>>(
            warehouse => CreatedAtAction(nameof(GetById), new { id = warehouse.Id.Value },
                WarehouseDto.FromDomainModel(warehouse)),
            error => error.ToObjectResult());
    }
}
