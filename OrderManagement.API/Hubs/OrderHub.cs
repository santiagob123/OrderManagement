using Microsoft.AspNetCore.SignalR;

namespace OrderManagement.API.Hubs;

public class OrderHub : Hub
{
    public async Task SendOrderNotification(string message)
    {
        await Clients.All.SendAsync("ReceiveOrderNotification", message);
    }

    public async Task NotifyTableOccupied(int tableNumber)
    {
        await Clients.All.SendAsync("TableStatusChanged", tableNumber, "Occupied");
    }
}
