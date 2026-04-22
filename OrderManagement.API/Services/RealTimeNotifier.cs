using Microsoft.AspNetCore.SignalR;
using OrderManagement.Application.Interfaces;
using OrderManagement.API.Hubs;
using System.Threading;
using System.Threading.Tasks;

namespace OrderManagement.API.Services;

public class RealTimeNotifier : IRealTimeNotifier
{
    private readonly IHubContext<OrderHub> _hubContext;

    public RealTimeNotifier(IHubContext<OrderHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task BroadcastInventoryUpdateAsync(int productId, int remainingStock, CancellationToken cancellationToken = default)
    {
        await _hubContext.Clients.All.SendAsync("InventoryUpdated", productId, remainingStock, cancellationToken: cancellationToken);
    }
}
