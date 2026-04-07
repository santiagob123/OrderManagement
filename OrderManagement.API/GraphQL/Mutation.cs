using MediatR;
using OrderManagement.Application.Commands.CreateOrder;
using OrderManagement.Domain.Entities;

namespace OrderManagement.API.GraphQL;

public class Mutation
{
    public async Task<Order> CreateOrder(CreateOrderCommand command, [Service] IMediator mediator)
    {
        return await mediator.Send(command);
    }
}
