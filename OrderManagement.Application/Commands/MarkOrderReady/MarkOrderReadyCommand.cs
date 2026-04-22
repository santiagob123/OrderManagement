using MediatR;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Commands.MarkOrderReady;

public record MarkOrderReadyCommand(int OrderId) : IRequest<Order>;
