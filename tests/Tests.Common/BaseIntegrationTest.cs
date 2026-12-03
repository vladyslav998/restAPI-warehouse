using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Tests.Common;

public abstract class BaseIntegrationTest : IAsyncLifetime
{
    private readonly IServiceScope _scope;
    protected IntegrationTestWebFactory Factory { get; }
    protected ApplicationDbContext Context { get; }
    protected HttpClient Client { get; }

    protected BaseIntegrationTest(IntegrationTestWebFactory factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
        _scope = factory.Services.CreateScope();
        Context = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    }

    public async Task InitializeAsync()
    {
        await Context.Database.ExecuteSqlRawAsync(
            "TRUNCATE TABLE item_attachments, item_categories, items, categories, warehouses RESTART IDENTITY CASCADE;");
        Factory.Services.GetRequiredService<RecordingNotificationService>().Clear();
    }

    public async Task DisposeAsync()
    {
        await Context.Database.ExecuteSqlRawAsync(
            "TRUNCATE TABLE item_attachments, item_categories, items, categories, warehouses RESTART IDENTITY CASCADE;");
        Client.Dispose();
        _scope.Dispose();
    }
}
