using OrderManagement.Domain.Entities;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.Application.Services;

public class OrderBuilder : IOrderBuilder
{
    private Order _order = null!;

    public IOrderBuilder SetCustomer(int customerId)
    {
        _order = new Order(customerId);
        return this;
    }

    public IOrderBuilder AddItem(string productName, int quantity, decimal unitPrice)
    {
        if (_order == null) throw new InvalidOperationException("Debes llamar a SetCustomer primero.");
        _order.AddItem(productName, quantity, unitPrice);
        return this;
    }

    public Order Build()
    {
        return _order;
    }
}
