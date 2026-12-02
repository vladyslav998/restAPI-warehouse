using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Persistence.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Infrastructure.Persistence;

public static class ConfigurePersistenceServices
{
    public static IServiceCollection AddPersistenceServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
        }

        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(dataSource, builder =>
                builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
            .UseSnakeCaseNamingConvention());

        services.Configure<ApplicationSettings>(configuration.GetSection("ApplicationSettings"));
        services.AddScoped<ApplicationDbContextInitialiser>();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<IFileStorage, LocalFileStorage>();
        services.AddScoped<INotificationService, LoggingNotificationService>();

        services.AddScoped<WarehouseRepository>();
        services.AddScoped<IWarehouseRepository>(provider => provider.GetRequiredService<WarehouseRepository>());
        services.AddScoped<IWarehouseQueries>(provider => provider.GetRequiredService<WarehouseRepository>());

        services.AddScoped<CategoryRepository>();
        services.AddScoped<ICategoryRepository>(provider => provider.GetRequiredService<CategoryRepository>());
        services.AddScoped<ICategoryQueries>(provider => provider.GetRequiredService<CategoryRepository>());

        services.AddScoped<ItemRepository>();
        services.AddScoped<IItemRepository>(provider => provider.GetRequiredService<ItemRepository>());
        services.AddScoped<IItemQueries>(provider => provider.GetRequiredService<ItemRepository>());

        return services;
    }
}
