using MediatR;

namespace OrderManagement.Domain.Events;

public class StockReducedEvent : INotification
{
    public StockReducedEvent(int productId, int remainingStock)
    {
        ProductId = productId;
        RemainingStock = remainingStock;
    }

    public int ProductId { get; }
    public int RemainingStock { get; }
}
