using Application.Common.Interfaces.Services;
using Domain.Items;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence.Services;

public sealed class LoggingNotificationService(ILogger<LoggingNotificationService> logger)
    : INotificationService
{
    public Task NotifyItemCreatedAsync(Item item, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Notification: inventory item {ItemId} ({Title}) was created.",
            item.Id.Value,
            item.Title);
        return Task.CompletedTask;
    }
}
