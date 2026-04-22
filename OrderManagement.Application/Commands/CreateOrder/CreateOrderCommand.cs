using MediatR;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Commands.CreateOrder;

public record CreateOrderCommand(
    int CustomerId,
    int? TableId,
    List<OrderItemCommand> Items
) : IRequest<Order>;

public record OrderItemCommand(
    int ProductId,
    int Quantity
);
