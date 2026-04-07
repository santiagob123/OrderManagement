using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Interfaces;

public interface IOrderBuilder
{
    IOrderBuilder SetCustomer(int customerId);
    IOrderBuilder AddItem(string productName, int quantity, decimal unitPrice);
    Order Build();
}
