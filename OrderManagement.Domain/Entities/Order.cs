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

    public int CustomerId { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public Customer Customer { get; set; } = null!;
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    
    public decimal TotalAmount => _items.Sum(i => i.Quantity * i.UnitPrice);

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
        AddDomainEvent(new OrderCreatedEvent(Id, CustomerId, TotalAmount));
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Shipped)
            throw new InvalidOperationException("No se puede cancelar una orden que ya ha sido enviada.");

        Status = OrderStatus.Cancelled;
    }
}