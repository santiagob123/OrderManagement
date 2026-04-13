using MediatR;

namespace OrderManagement.Domain.Events;

public class OrderPaidEvent : INotification
{
    public int OrderId { get; }
    public int? TableId { get; }
    public string PaymentMethod { get; }

    public OrderPaidEvent(int orderId, int? tableId, string paymentMethod)
    {
        OrderId = orderId;
        TableId = tableId;
        PaymentMethod = paymentMethod;
    }
}
