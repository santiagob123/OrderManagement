using MediatR;

namespace OrderManagement.Domain.Events;

public class OrderCreatedEvent : INotification
{
    public int OrderId { get; }
    public int CustomerId { get; }
    public decimal TotalAmount { get; }

    public OrderCreatedEvent(int orderId, int customerId, decimal totalAmount)
    {
        OrderId = orderId;
        CustomerId = customerId;
        TotalAmount = totalAmount;
    }
}
