using OrderManagement.Domain.Common;
using OrderManagement.Domain.Events;

namespace OrderManagement.Domain.Entities;

public class Order : BaseEntity
{
    private readonly List<OrderItem> _items = new();

    private Order() { } // Para EF

    public Order(int customerId)
    {
        CustomerId = customerId;
        Status = OrderStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public void SetTable(int tableId)
    {
        TableId = tableId;
    }

    public int CustomerId { get; private set; }
    public int? TableId { get; private set; }
    public string? PaymentMethod { get; private set; }
    public int PointsRedeemed { get; private set; } = 0;
    public decimal DiscountAmount { get; private set; } = 0;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public Customer Customer { get; set; } = null!;
    public Table? Table { get; set; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    
    public decimal TotalAmount => _items.Sum(i => i.Quantity * i.UnitPrice) - DiscountAmount;

    public void ApplyLoyaltyDiscount(int points, decimal amount)
    {
        PointsRedeemed = points;
        DiscountAmount = amount;
    }

    public void MarkAsPaid(string paymentMethod)
    {
        if (Status == OrderStatus.Cancelled || Status == OrderStatus.Paid)
            throw new InvalidOperationException("Solo se pueden pagar órdenes activas.");

        PaymentMethod = paymentMethod;
        Status = OrderStatus.Paid;
        AddDomainEvent(new OrderPaidEvent(Id, TableId, PaymentMethod));
    }

    public void AddItem(string productName, int quantity, decimal unitPrice)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("No se pueden añadir items a una orden que no está pendiente.");

        var item = new OrderItem(productName, quantity, unitPrice)
        {
            Order = this
        };
        _items.Add(item);
    }

    public void MarkAsCreated()
    {
        Status = OrderStatus.Created;
        AddDomainEvent(new OrderCreatedEvent(Id, CustomerId, TotalAmount, TableId));
    }

    public void MarkAsShipped()
    {
        if (Status == OrderStatus.Cancelled || Status == OrderStatus.Paid)
            throw new InvalidOperationException("No se puede servir una orden cancelada o ya pagada.");
            
        Status = OrderStatus.Shipped;
        AddDomainEvent(new OrderShippedEvent(Id, TableId));
    }

    public void MarkAsAwaitingApproval()
    {
        Status = OrderStatus.AwaitingApproval;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Shipped)
            throw new InvalidOperationException("No se puede cancelar una orden que ya ha sido enviada.");

        Status = OrderStatus.Cancelled;
    }
}