using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Items.Commands;
using Domain.Items;
using Domain.Warehouses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("items")]
public sealed class ItemsController(ISender sender, IItemQueries queries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ItemDto>>> GetAll(
        [FromQuery] Guid? warehouseId,
        CancellationToken cancellationToken)
    {
        if (warehouseId == Guid.Empty)
        {
            return ValidationProblem(new Dictionary<string, string[]>
            {
                ["warehouseId"] = ["The warehouseId must not be an empty GUID."]
            });
        }

        var items = warehouseId.HasValue
            ? await queries.GetByWarehouseIdAsync(new WarehouseId(warehouseId.Value), cancellationToken)
            : await queries.GetAllAsync(cancellationToken);
        return Ok(items.Select(ItemDto.FromDomainModel).ToArray());
    }

    [HttpPost]
    public async Task<ActionResult<ItemDto>> Create(
        CreateItemRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateItemCommand(
            request.Title,
            request.Description,
            request.WarehouseId,
            request.CategoryIds,
            request.Quantity,
            request.Attributes?.ToDomainModel());

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<ItemDto>>(
            item => CreatedAtAction(nameof(GetAll), null, ItemDto.FromDomainModel(item)),
            error => error.ToObjectResult());
    }

    // The assignment specifies PUT /items with the item Id in the request body.
    [HttpPut]
    public Task<ActionResult<ItemDto>> Update(
        UpdateItemRequest request,
        CancellationToken cancellationToken)
        => UpdateItemAsync(
            request.Id,
            request.Title,
            request.Description,
            request.CategoryIds,
            request.Quantity,
            request.Attributes,
            cancellationToken);

    // The route form is also supported because it is convenient for REST clients.
    [HttpPut("{id:guid}")]
    public Task<ActionResult<ItemDto>> UpdateById(
        Guid id,
        UpdateItemByIdRequest request,
        CancellationToken cancellationToken)
        => UpdateItemAsync(
            id,
            request.Title,
            request.Description,
            request.CategoryIds,
            request.Quantity,
            request.Attributes,
            cancellationToken);

    private async Task<ActionResult<ItemDto>> UpdateItemAsync(
        Guid id,
        string title,
        string description,
        IReadOnlyCollection<Guid> categoryIds,
        decimal quantity,
        ItemAttributesDto? attributes,
        CancellationToken cancellationToken)
    {
        var command = new UpdateItemCommand(
            id, title, description, categoryIds, quantity, attributes?.ToDomainModel());
        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<ItemDto>>(
            item => Ok(ItemDto.FromDomainModel(item)),
            error => error.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteItemCommand(id), cancellationToken);
        return result.Match<ActionResult>(
            _ => NoContent(),
            error => error.ToObjectResult());
    }

    [HttpPost("{id:guid}/images")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<ActionResult<ItemAttachmentDto>> UploadImage(
        Guid id,
        [FromForm(Name = "file")] IFormFile file,
        CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        // Normalize both slash styles before extracting the client-supplied name.
        var originalName = Path.GetFileName(file.FileName.Replace('\\', '/'));
        var extension = Path.GetExtension(originalName);
        var command = new UploadItemImageCommand(
            id,
            originalName,
            extension,
            file.Length,
            stream);

        var result = await sender.Send(command, cancellationToken);
        return result.Match<ActionResult<ItemAttachmentDto>>(
            attachment => StatusCode(StatusCodes.Status201Created,
                new ItemAttachmentDto(attachment.Id.Value, attachment.OriginalName, attachment.CreatedAt)),
            error => error.ToObjectResult());
    }
}
