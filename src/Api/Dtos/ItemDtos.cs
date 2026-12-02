using Domain.Items;

namespace Api.Dtos;

public sealed record ItemAttributesDto(
    string? Sku,
    string? Unit,
    decimal? Weight,
    string? Manufacturer)
{
    public ItemAttributes ToDomainModel()
        => ItemAttributes.Create(Sku, Unit, Weight, Manufacturer);

    public static ItemAttributesDto FromDomainModel(ItemAttributes attributes)
        => new(attributes.Sku, attributes.Unit, attributes.Weight, attributes.Manufacturer);
}

public sealed record CreateItemRequest(
    string Title,
    string Description,
    Guid WarehouseId,
    IReadOnlyCollection<Guid> CategoryIds,
    decimal Quantity,
    ItemAttributesDto? Attributes);

public sealed record UpdateItemRequest(
    Guid Id,
    string Title,
    string Description,
    IReadOnlyCollection<Guid> CategoryIds,
    decimal Quantity,
    ItemAttributesDto? Attributes);

public sealed record UpdateItemByIdRequest(
    string Title,
    string Description,
    IReadOnlyCollection<Guid> CategoryIds,
    decimal Quantity,
    ItemAttributesDto? Attributes);

public sealed record ItemCategoryDto(Guid Id, string? Name);

public sealed record ItemAttachmentDto(
    Guid Id,
    string OriginalName,
    DateTime CreatedAt);

public sealed record ItemDto(
    Guid Id,
    string Title,
    string Description,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    Guid WarehouseId,
    string? WarehouseName,
    decimal Quantity,
    IReadOnlyCollection<ItemCategoryDto> Categories,
    ItemAttributesDto Attributes,
    IReadOnlyCollection<ItemAttachmentDto> Attachments)
{
    public static ItemDto FromDomainModel(Item item)
        => new(
            item.Id.Value,
            item.Title,
            item.Description,
            item.CreatedAt,
            item.UpdatedAt,
            item.WarehouseId.Value,
            item.Warehouse?.Name,
            item.Quantity,
            item.ItemCategories
                .Select(link => new ItemCategoryDto(link.CategoryId.Value, link.Category?.Name))
                .ToArray(),
            ItemAttributesDto.FromDomainModel(item.Attributes),
            item.Attachments
                .Select(attachment => new ItemAttachmentDto(
                    attachment.Id.Value,
                    attachment.OriginalName,
                    attachment.CreatedAt))
                .ToArray());
}
