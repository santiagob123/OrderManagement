using OrderManagement.Domain.Common;

namespace OrderManagement.Domain.Entities;

public class Product : BaseEntity
{
    private Product() { } // Para EF

    public Product(string name, decimal unitPrice, int stock, string? category = null)
    {
        Name = name;
        UnitPrice = unitPrice;
        Stock = stock;
        Category = category;
    }

    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Stock { get; set; }
    public string? Category { get; set; }

    public void ReduceStock(int quantity)
    {
        if (Stock < quantity)
            throw new InvalidOperationException($"No hay suficiente stock para {Name}. Disponible: {Stock}");
        
        Stock -= quantity;
        AddDomainEvent(new OrderManagement.Domain.Events.StockReducedEvent(Id, Stock));
    }

    public void AddStock(int quantity)
    {
        Stock += quantity;
    }
}
