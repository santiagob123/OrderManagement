using MassTransit;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Messaging.Messages;
using OrderManagement.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;
using OrderManagement.API.Hubs;

namespace OrderManagement.API.Messaging.Consumers;

public class OrderCreatedConsumer : IConsumer<OrderCreatedIntegrationEvent>
{
    private readonly ILogger<OrderCreatedConsumer> _logger;
    private readonly INotificationFactory _notificationFactory;
    private readonly IHubContext<OrderHub> _hubContext;

    public OrderCreatedConsumer(
        ILogger<OrderCreatedConsumer> logger, 
        INotificationFactory notificationFactory,
        IHubContext<OrderHub> hubContext)
    {
        _logger = logger;
        _notificationFactory = notificationFactory;
        _hubContext = hubContext;
    }

    public async Task Consume(ConsumeContext<OrderCreatedIntegrationEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation("MassTransit: Procesando OrderCreatedIntegrationEvent para la Orden {OrderId}", message.OrderId);

        // Aquí simulamos que el envío de email ocurre en un proceso separado (Worker)
        var emailService = _notificationFactory.Create("email");
        var smsService = _notificationFactory.Create("sms");

        await emailService.SendNotificationAsync(message.CustomerEmail, $"[ASINCRONO] Su orden {message.OrderId} ha sido creada por {message.TotalAmount:C}");
        await smsService.SendNotificationAsync(message.CustomerName, $"[ASINCRONO] Orden {message.OrderId} confirmada.");

        // Notificar via SignalR (Real-Time)
        if (message.TableId.HasValue)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveOrderNotification", $"Nueva orden recibida para la mesa {message.TableId}");
        }
    }
}
