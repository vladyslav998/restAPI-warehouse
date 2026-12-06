using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Api.Dtos;
using Domain.Categories;
using Domain.Items;
using Domain.Warehouses;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tests.Common;
using Tests.Data;
using Xunit;

namespace Api.Tests.Integration;

public sealed class WarehouseApiTests(IntegrationTestWebFactory factory) : BaseIntegrationTest(factory), IClassFixture<IntegrationTestWebFactory>
{
    [Fact]
    public async Task CreateWarehouse_ShouldPersistIt()
    {
        var response = await Client.PostAsJsonAsync("warehouses", new
        {
            Name = "North warehouse",
            Address = "Lviv, Promyslova Street 5"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<WarehouseDto>();
        dto.Should().NotBeNull();

        Context.ChangeTracker.Clear();
        var saved = await Context.Warehouses.SingleAsync(x => x.Id == new WarehouseId(dto!.Id));
        saved.Name.Should().Be("North warehouse");
        saved.Address.Should().Be("Lviv, Promyslova Street 5");
    }

    [Fact]
    public async Task CreateWarehouse_WithDuplicateName_ShouldReturnConflict()
    {
        await SeedWarehouseAsync("Main warehouse");
        var response = await Client.PostAsJsonAsync("warehouses", new
        {
            Name = "Main warehouse",
            Address = "Another address"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreateWarehouse_WithInvalidInput_ShouldReturnValidationProblem()
    {
        var response = await Client.PostAsJsonAsync("warehouses", new { Name = "", Address = "" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Keys.Should().Contain(new[] { "Name", "Address" });
    }

    [Fact]
    public async Task GetWarehouse_ShouldReturnData_AndUnknownWarehouseShouldReturn404()
    {
        var id = await SeedWarehouseAsync("Warehouse A");

        var found = await Client.GetAsync($"warehouses/{id}");
        found.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await found.Content.ReadFromJsonAsync<WarehouseDto>();
        dto!.Name.Should().Be("Warehouse A");

        var missing = await Client.GetAsync($"warehouses/{Guid.NewGuid()}");
        missing.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetWarehouse_WithEmptyId_ShouldReturnValidationProblem()
    {
        var response = await Client.GetAsync($"warehouses/{Guid.Empty}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("id");
    }

    [Fact]
    public async Task ListWarehouses_ShouldReturnPersistedWarehouses()
    {
        await SeedWarehouseAsync("Warehouse list A");
        await SeedWarehouseAsync("Warehouse list B");

        var response = await Client.GetAsync("warehouses");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var warehouses = await response.Content.ReadFromJsonAsync<List<WarehouseDto>>();
        warehouses.Should().HaveCount(2);
        warehouses!.Select(x => x.Name).Should().BeInAscendingOrder();
    }

    [Fact]
    public async Task CreateCategory_ShouldPersistIt()
    {
        var response = await Client.PostAsJsonAsync("categories", new { Name = "Office supplies" });
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var dto = await response.Content.ReadFromJsonAsync<CategoryDto>();
        dto.Should().NotBeNull();
        Context.ChangeTracker.Clear();
        var saved = await Context.Categories.SingleAsync(x => x.Id == new CategoryId(dto!.Id));
        saved.Name.Should().Be("Office supplies");
    }

    [Fact]
    public async Task CreateCategory_WithDuplicateName_ShouldReturnConflict()
    {
        await SeedCategoryAsync("Electronics");
        var response = await Client.PostAsJsonAsync("categories", new { Name = "Electronics" });
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreateCategory_WithInvalidInput_ShouldReturnValidationProblem()
    {
        var response = await Client.PostAsJsonAsync("categories", new { Name = "" });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("Name");
    }

    [Fact]
    public async Task GetCategory_WithEmptyId_ShouldReturnValidationProblem()
    {
        var response = await Client.GetAsync($"categories/{Guid.Empty}");
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("id");
    }

    [Fact]
    public async Task GetCategory_ShouldReturnData_AndUnknownCategoryShouldReturn404()
    {
        var id = await SeedCategoryAsync("Components");
        var found = await Client.GetAsync($"categories/{id}");
        found.StatusCode.Should().Be(HttpStatusCode.OK);
        var dto = await found.Content.ReadFromJsonAsync<CategoryDto>();
        dto!.Name.Should().Be("Components");

        var missing = await Client.GetAsync($"categories/{Guid.NewGuid()}");
        missing.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ListCategories_ShouldReturnPersistedCategories()
    {
        await SeedCategoryAsync("Category list A");
        await SeedCategoryAsync("Category list B");

        var response = await Client.GetAsync("categories");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var categories = await response.Content.ReadFromJsonAsync<List<CategoryDto>>();
        categories.Should().HaveCount(2);
        categories!.Select(x => x.Name).Should().BeInAscendingOrder();
    }

    [Fact]
    public async Task CreateItem_ShouldPersistItemLinksAndJsonAttributes_AndSendNotification()
    {
        var warehouseId = await SeedWarehouseAsync();
        var categoryId = await SeedCategoryAsync();
        var request = NewCreateItemRequest(warehouseId, [categoryId]);

        var response = await Client.PostAsJsonAsync("items", request);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var dto = await response.Content.ReadFromJsonAsync<ItemDto>();
        dto.Should().NotBeNull();

        Context.ChangeTracker.Clear();
        var saved = await Context.Items
            .Include(x => x.ItemCategories)
            .SingleAsync(x => x.Id == new ItemId(dto!.Id));
        saved.Title.Should().Be(request.Title);
        saved.ItemCategories.Should().ContainSingle(x => x.CategoryId == new CategoryId(categoryId));
        saved.Quantity.Should().Be(12.5m);
        saved.Attributes.Sku.Should().Be("SKU-100");
        saved.Attributes.Unit.Should().Be("pcs");
        saved.Attributes.Weight.Should().Be(2.5m);

        Factory.Services.GetRequiredService<RecordingNotificationService>()
            .CreatedItemIds.Should().Contain(dto.Id);
    }

    [Fact]
    public async Task CreateItem_WithUnknownCategory_ShouldReturn404AndMissingIds()
    {
        var warehouseId = await SeedWarehouseAsync();
        var missingCategoryId = Guid.NewGuid();
        var response = await Client.PostAsJsonAsync("items", NewCreateItemRequest(warehouseId, [missingCategoryId]));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        document.RootElement.GetProperty("missingCategoryIds")[0].GetGuid().Should().Be(missingCategoryId);
    }

    [Fact]
    public async Task CreateItem_WithUnknownWarehouse_ShouldReturn404()
    {
        var categoryId = await SeedCategoryAsync();
        var response = await Client.PostAsJsonAsync(
            "items", NewCreateItemRequest(Guid.NewGuid(), [categoryId]));
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateItem_WithDuplicateTitle_ShouldReturnConflict()
    {
        var warehouseId = await SeedWarehouseAsync();
        var categoryId = await SeedCategoryAsync();
        var created = await Client.PostAsJsonAsync("items", NewCreateItemRequest(warehouseId, [categoryId]));
        created.StatusCode.Should().Be(HttpStatusCode.Created);

        var response = await Client.PostAsJsonAsync("items", NewCreateItemRequest(warehouseId, [categoryId]));
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task CreateItem_WithInvalidInput_ShouldReturnValidationProblem()
    {
        var response = await Client.PostAsJsonAsync("items", new
        {
            Title = "x",
            Description = "",
            WarehouseId = Guid.Empty,
            CategoryIds = Array.Empty<Guid>(),
            Quantity = -1,
            Attributes = (object?)null
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Keys.Should().Contain(new[] { "Title", "Description", "WarehouseId", "CategoryIds" });
    }

    [Fact]
    public async Task ListItems_ShouldIncludeAssignedCategoriesAndWarehouse()
    {
        var warehouseId = await SeedWarehouseAsync("Central warehouse");
        var categoryId = await SeedCategoryAsync("Monitors");
        await Client.PostAsJsonAsync("items", NewCreateItemRequest(warehouseId, [categoryId]));

        var response = await Client.GetAsync("items");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<List<ItemDto>>();

        items.Should().ContainSingle();
        items![0].WarehouseName.Should().Be("Central warehouse");
        items[0].Categories.Should().ContainSingle(category =>
            category.Id == categoryId && category.Name == "Monitors");
    }


    [Fact]
    public async Task ListItems_ByWarehouse_ShouldReturnOnlyItemsStoredThere()
    {
        var firstWarehouseId = await SeedWarehouseAsync("Warehouse one");
        var secondWarehouseId = await SeedWarehouseAsync("Warehouse two");
        var categoryId = await SeedCategoryAsync();
        await Client.PostAsJsonAsync("items", NewCreateItemRequest(firstWarehouseId, [categoryId]));

        var response = await Client.GetAsync($"items?warehouseId={firstWarehouseId}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var items = await response.Content.ReadFromJsonAsync<List<ItemDto>>();
        items.Should().ContainSingle();
        items![0].WarehouseId.Should().Be(firstWarehouseId);

        var empty = await Client.GetAsync($"items?warehouseId={secondWarehouseId}");
        (await empty.Content.ReadFromJsonAsync<List<ItemDto>>()).Should().BeEmpty();
    }

    [Fact]
    public async Task ListItems_WithEmptyWarehouseId_ShouldReturnValidationProblem()
    {
        var response = await Client.GetAsync($"items?warehouseId={Guid.Empty}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("warehouseId");
    }

    [Fact]
    public async Task UpdateItem_ShouldUpdateFieldsAndResyncCategoryLinks()
    {
        var warehouseId = await SeedWarehouseAsync();
        var firstCategoryId = await SeedCategoryAsync("Old category");
        var retainedCategoryId = await SeedCategoryAsync("Retained category");
        var secondCategoryId = await SeedCategoryAsync("New category");
        var seeded = await SeedItemAsync(warehouseId, [firstCategoryId, retainedCategoryId]);

        var updateRequest = new UpdateItemRequest(
            seeded.Id.Value,
            "Updated monitor",
            "Updated description for monitor",
            [retainedCategoryId, secondCategoryId],
            15,
            new ItemAttributesDto("SKU-UPDATED", "box", 4.2m, "Acme"));
        var response = await Client.PutAsJsonAsync("items", updateRequest);
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        Context.ChangeTracker.Clear();
        var saved = await Context.Items
            .Include(x => x.ItemCategories)
            .SingleAsync(x => x.Id == seeded.Id);
        saved.Title.Should().Be("Updated monitor");
        saved.Description.Should().Be("Updated description for monitor");
        saved.UpdatedAt.Should().NotBeNull();
        saved.Quantity.Should().Be(15);
        saved.Attributes.Sku.Should().Be("SKU-UPDATED");
        saved.ItemCategories.Should().HaveCount(2);
        saved.ItemCategories.Should().Contain(x => x.CategoryId == new CategoryId(retainedCategoryId));
        saved.ItemCategories.Should().Contain(x => x.CategoryId == new CategoryId(secondCategoryId));
        saved.ItemCategories.Should().NotContain(x => x.CategoryId == new CategoryId(firstCategoryId));
    }

    [Fact]
    public async Task UpdateItemById_ShouldUpdateItem()
    {
        var warehouseId = await SeedWarehouseAsync();
        var categoryId = await SeedCategoryAsync();
        var seeded = await SeedItemAsync(warehouseId, [categoryId]);

        var response = await Client.PutAsJsonAsync($"items/{seeded.Id.Value}", new UpdateItemByIdRequest(
            "Updated by route", "Updated through the route endpoint", [categoryId], 7, null));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        Context.ChangeTracker.Clear();
        var saved = await Context.Items.SingleAsync(x => x.Id == seeded.Id);
        saved.Title.Should().Be("Updated by route");
        saved.Quantity.Should().Be(7);
        saved.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateItem_WithUnknownCategory_ShouldReturn404AndRollback()
    {
        var warehouseId = await SeedWarehouseAsync();
        var categoryId = await SeedCategoryAsync();
        var seeded = await SeedItemAsync(warehouseId, [categoryId]);

        var response = await Client.PutAsJsonAsync($"items/{seeded.Id.Value}", new UpdateItemByIdRequest(
            "Should not save", "Description that should not be saved", [Guid.NewGuid()], 1, null));
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        Context.ChangeTracker.Clear();
        var saved = await Context.Items.SingleAsync(x => x.Id == seeded.Id);
        saved.Title.Should().Be("Laptop Lenovo ThinkPad");
    }

    [Fact]
    public async Task UpdateItem_WithTitleUsedByAnotherItem_ShouldReturnConflict()
    {
        var warehouseId = await SeedWarehouseAsync();
        var categoryId = await SeedCategoryAsync();
        var first = await Client.PostAsJsonAsync("items", NewCreateItemRequest(warehouseId, [categoryId]));
        first.StatusCode.Should().Be(HttpStatusCode.Created);
        var secondRequest = new CreateItemRequest(
            "Second inventory item", "Another item description", warehouseId,
            [categoryId], 1, new ItemAttributesDto(null, "pcs", null, null));
        var second = await Client.PostAsJsonAsync("items", secondRequest);
        second.StatusCode.Should().Be(HttpStatusCode.Created);
        var secondItem = await second.Content.ReadFromJsonAsync<ItemDto>();

        var response = await Client.PutAsJsonAsync($"items/{secondItem!.Id}", new UpdateItemByIdRequest(
            "Laptop Lenovo ThinkPad", "Updated description", [categoryId], 1, null));
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task UpdateItem_WithUnknownItem_ShouldReturn404()
    {
        var categoryId = await SeedCategoryAsync();
        var response = await Client.PutAsJsonAsync($"items/{Guid.NewGuid()}", new UpdateItemByIdRequest(
            "Updated item", "Description is long enough", [categoryId], 1, null));
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateItem_WithEmptyId_ShouldReturnValidationProblem()
    {
        var categoryId = await SeedCategoryAsync();
        var response = await Client.PutAsJsonAsync("items", new UpdateItemRequest(
            Guid.Empty, "Updated item", "Description is long enough", [categoryId], 1, null));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("Id");
    }

    [Fact]
    public async Task DeleteItem_ShouldCascadeDeleteLinksAndAttachments()
    {
        var warehouseId = await SeedWarehouseAsync();
        var categoryId = await SeedCategoryAsync();
        var item = await SeedItemAsync(warehouseId, [categoryId]);
        var uploaded = await UploadImageAsync(item.Id.Value);
        uploaded.StatusCode.Should().Be(HttpStatusCode.Created);

        Context.ChangeTracker.Clear();
        var attachment = await Context.ItemAttachments.SingleAsync();
        var fullFilePath = Path.Combine(Factory.StoragePath, attachment.StoragePath);
        File.Exists(fullFilePath).Should().BeTrue();

        var delete = await Client.DeleteAsync($"items/{item.Id.Value}");
        delete.StatusCode.Should().Be(HttpStatusCode.NoContent);

        Context.ChangeTracker.Clear();
        (await Context.Items.CountAsync()).Should().Be(0);
        (await Context.ItemCategories.CountAsync()).Should().Be(0);
        (await Context.ItemAttachments.CountAsync()).Should().Be(0);
        File.Exists(fullFilePath).Should().BeFalse();
    }

    [Fact]
    public async Task DeleteUnknownItem_ShouldReturn404()
    {
        var response = await Client.DeleteAsync($"items/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ItemWriteRoutes_WithEmptyRouteIds_ShouldReturnValidationProblems()
    {
        var delete = await Client.DeleteAsync($"items/{Guid.Empty}");
        delete.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        using var form = new MultipartFormDataContent();
        using var file = new ByteArrayContent([137, 80, 78, 71, 13, 10, 26, 10]);
        form.Add(file, "file", "image.png");
        var upload = await Client.PostAsync($"items/{Guid.Empty}/images", form);
        upload.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UploadImage_ShouldCreateAttachment_AndUnknownItemShouldReturn404()
    {
        var warehouseId = await SeedWarehouseAsync();
        var categoryId = await SeedCategoryAsync();
        var item = await SeedItemAsync(warehouseId, [categoryId]);

        var response = await UploadImageAsync(item.Id.Value);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        Context.ChangeTracker.Clear();
        var attachment = await Context.ItemAttachments.SingleAsync();
        attachment.ItemId.Should().Be(item.Id);
        attachment.OriginalName.Should().Be("item-photo.png");
        File.Exists(Path.Combine(Factory.StoragePath, attachment.StoragePath)).Should().BeTrue();

        var unknown = await UploadImageAsync(Guid.NewGuid());
        unknown.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UploadImage_WithUnsupportedExtension_ShouldReturnValidationProblem()
    {
        var warehouseId = await SeedWarehouseAsync();
        var categoryId = await SeedCategoryAsync();
        var item = await SeedItemAsync(warehouseId, [categoryId]);

        using var form = new MultipartFormDataContent();
        using var file = new ByteArrayContent([1, 2, 3]);
        form.Add(file, "file", "document.txt");
        var response = await Client.PostAsync($"items/{item.Id.Value}/images", form);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        problem.Should().NotBeNull();
        problem!.Errors.Should().ContainKey("Extension");
    }

    private async Task<Guid> SeedWarehouseAsync(string name = "Main warehouse")
    {
        var warehouse = WarehouseTestData.MainWarehouse(name);
        await Context.Warehouses.AddAsync(warehouse);
        await Context.SaveChangesAsync();
        return warehouse.Id.Value;
    }

    private async Task<Guid> SeedCategoryAsync(string name = "Electronics")
    {
        var category = CategoryTestData.Electronics(name);
        await Context.Categories.AddAsync(category);
        await Context.SaveChangesAsync();
        return category.Id.Value;
    }

    private async Task<Item> SeedItemAsync(Guid warehouseId, IReadOnlyCollection<Guid> categoryIds)
    {
        var item = ItemTestData.Laptop(
            new WarehouseId(warehouseId),
            categoryIds.Select(id => new CategoryId(id)).ToArray());
        await Context.Items.AddAsync(item);
        await Context.SaveChangesAsync();
        return item;
    }

    private static CreateItemRequest NewCreateItemRequest(Guid warehouseId, IReadOnlyCollection<Guid> categoryIds)
        => new(
            "Laptop Lenovo ThinkPad",
            "Business laptop for office work",
            warehouseId,
            categoryIds,
            12.5m,
            new ItemAttributesDto("SKU-100", "pcs", 2.5m, "Lenovo"));

    private async Task<HttpResponseMessage> UploadImageAsync(Guid itemId)
    {
        using var form = new MultipartFormDataContent();
        using var file = new ByteArrayContent([137, 80, 78, 71, 13, 10, 26, 10]);
        file.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(file, "file", "item-photo.png");
        return await Client.PostAsync($"items/{itemId}/images", form);
    }
}
