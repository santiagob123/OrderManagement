using MassTransit;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Messaging.Messages;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.API.Messaging.Consumers;

public class OrderCreatedConsumer : IConsumer<OrderCreatedIntegrationEvent>
{
    private readonly ILogger<OrderCreatedConsumer> _logger;
    private readonly INotificationFactory _notificationFactory;

    public OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger, INotificationFactory notificationFactory)
    {
        _logger = logger;
        _notificationFactory = notificationFactory;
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
    }
}
