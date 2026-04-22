using MediatR;

namespace OrderManagement.Domain.Events;

public class OrderShippedEvent : INotification
{
    public OrderShippedEvent(int orderId, int? tableId)
    {
        OrderId = orderId;
        TableId = tableId;
    }

    public int OrderId { get; }
    public int? TableId { get; }
}
