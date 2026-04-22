using MediatR;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Events;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.Application.Events.Handlers;

public class StockReducedEventHandler : INotificationHandler<StockReducedEvent>
{
    private readonly IRealTimeNotifier _notifier;

    public StockReducedEventHandler(IRealTimeNotifier notifier)
    {
        _notifier = notifier;
    }

    public async Task Handle(StockReducedEvent notification, CancellationToken cancellationToken)
    {
        await _notifier.BroadcastInventoryUpdateAsync(notification.ProductId, notification.RemainingStock, cancellationToken);
    }
}
