using Application.Common.Interfaces.Services;
using Domain.Items;
using System.Collections.Concurrent;

namespace Tests.Common;

public sealed class RecordingNotificationService : INotificationService
{
    private readonly ConcurrentQueue<Guid> _createdItemIds = new();

    public IReadOnlyCollection<Guid> CreatedItemIds => _createdItemIds.ToArray();

    public Task NotifyItemCreatedAsync(Item item, CancellationToken cancellationToken)
    {
        _createdItemIds.Enqueue(item.Id.Value);
        return Task.CompletedTask;
    }

    public void Clear()
    {
        while (_createdItemIds.TryDequeue(out _)) { }
    }
}
