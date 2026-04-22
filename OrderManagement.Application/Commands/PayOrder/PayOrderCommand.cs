using MediatR;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Commands.PayOrder;

public record PayOrderCommand(int OrderId, string PaymentMethod, int PointsToRedeem = 0) : IRequest<Order>;
