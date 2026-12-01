using Domain.Items;

namespace Application.Common.Interfaces.Services;

public interface INotificationService
{
    Task NotifyItemCreatedAsync(Item item, CancellationToken cancellationToken);
}
