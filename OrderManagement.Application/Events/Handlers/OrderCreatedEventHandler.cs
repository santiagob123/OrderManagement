using MediatR;
using Microsoft.Extensions.Logging;
using OrderManagement.Domain.Events;
using OrderManagement.Domain.Interfaces;
using OrderManagement.Application.Messaging.Messages;
using MassTransit;

namespace OrderManagement.Application.Events.Handlers;

public class OrderCreatedEventHandler : INotificationHandler<OrderCreatedEvent>
{
    private readonly ILogger<OrderCreatedEventHandler> _logger;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublishEndpoint _publishEndpoint;

    public OrderCreatedEventHandler(
        ILogger<OrderCreatedEventHandler> logger, 
        IUnitOfWork unitOfWork,
        IPublishEndpoint publishEndpoint)
    {
        _logger = logger;
        _unitOfWork = unitOfWork;
        _publishEndpoint = publishEndpoint;
    }

    public async Task Handle(OrderCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Domain Event -> Integration Event: Publicando OrderCreatedIntegrationEvent para {OrderId}", notification.OrderId);

        var customer = await _unitOfWork.Customers.GetByIdAsync(notification.CustomerId);
        if (customer == null) return;

        // En lugar de enviar el email aquí, publicamos un mensaje al BUS
        await _publishEndpoint.Publish(new OrderCreatedIntegrationEvent
        {
            OrderId = notification.OrderId,
            CustomerEmail = customer.Email,
            CustomerName = customer.FirstName,
            TotalAmount = notification.TotalAmount,
            TableId = notification.TableId
        }, cancellationToken);
    }
}
