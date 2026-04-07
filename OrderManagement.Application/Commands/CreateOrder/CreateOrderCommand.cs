using MediatR;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Commands.CreateOrder;

public record CreateOrderCommand(
    int CustomerId,
    List<OrderItemCommand> Items
) : IRequest<Order>;

public record OrderItemCommand(
    string ProductName,
    int Quantity,
    decimal UnitPrice
);
