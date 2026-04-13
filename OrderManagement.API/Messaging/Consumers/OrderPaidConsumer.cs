using MassTransit;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Messaging.Messages;
using Microsoft.AspNetCore.SignalR;
using OrderManagement.API.Hubs;

namespace OrderManagement.API.Messaging.Consumers;

public class OrderPaidConsumer : IConsumer<OrderPaidIntegrationEvent>
{
    private readonly ILogger<OrderPaidConsumer> _logger;
    private readonly IHubContext<OrderHub> _hubContext;

    public OrderPaidConsumer(
        ILogger<OrderPaidConsumer> logger, 
        IHubContext<OrderHub> hubContext)
    {
        _logger = logger;
        _hubContext = hubContext;
    }

    public async Task Consume(ConsumeContext<OrderPaidIntegrationEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation("MassTransit: Procesando OrderPaidIntegrationEvent para la Orden {OrderId}", message.OrderId);

        // Notificar via SignalR (Real-Time)
        // 1. Notificación general
        await _hubContext.Clients.All.SendAsync("ReceiveOrderNotification", $"Orden {message.OrderId} pagada ({message.PaymentMethod}).");

        // 2. Liberar mesa si aplica
        if (message.TableId.HasValue)
        {
            _logger.LogInformation("Liberando Mesa {TableId} vía SignalR", message.TableId);
            await _hubContext.Clients.All.SendAsync("TableStatusChanged", message.TableId.Value, "Available");
        }
    }
}
