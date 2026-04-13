using MediatR;
using Microsoft.Extensions.Logging;
using OrderManagement.Domain.Events;
using OrderManagement.Application.Messaging.Messages;
using MassTransit;

namespace OrderManagement.Application.Events.Handlers;

public class OrderPaidEventHandler : INotificationHandler<OrderPaidEvent>
{
    private readonly ILogger<OrderPaidEventHandler> _logger;
    private readonly IPublishEndpoint _publishEndpoint;

    public OrderPaidEventHandler(
        ILogger<OrderPaidEventHandler> logger, 
        IPublishEndpoint publishEndpoint)
    {
        _logger = logger;
        _publishEndpoint = publishEndpoint;
    }

    public async Task Handle(OrderPaidEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Domain Event -> Integration Event: Publicando OrderPaidIntegrationEvent para la Orden {OrderId}", notification.OrderId);

        await _publishEndpoint.Publish(new OrderPaidIntegrationEvent
        {
            OrderId = notification.OrderId,
            TableId = notification.TableId,
            PaymentMethod = notification.PaymentMethod
        }, cancellationToken);
    }
}
