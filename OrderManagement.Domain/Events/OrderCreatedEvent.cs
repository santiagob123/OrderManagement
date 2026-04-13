using MediatR;

namespace OrderManagement.Domain.Events;

public class OrderCreatedEvent : INotification
{
    public int OrderId { get; }
    public int CustomerId { get; }
    public decimal TotalAmount { get; }
    public int? TableId { get; }

    public OrderCreatedEvent(int orderId, int customerId, decimal totalAmount, int? tableId)
    {
        OrderId = orderId;
        CustomerId = customerId;
        TotalAmount = totalAmount;
        TableId = tableId;
    }
}
