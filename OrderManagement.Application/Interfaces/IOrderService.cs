using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Interfaces;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(int customerId, IEnumerable<(string ProductName, int Quantity, decimal UnitPrice)> items);
}
