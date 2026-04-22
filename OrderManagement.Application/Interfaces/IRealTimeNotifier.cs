namespace OrderManagement.Application.Interfaces;

public interface IRealTimeNotifier
{
    Task BroadcastInventoryUpdateAsync(int productId, int remainingStock, CancellationToken cancellationToken = default);
}
