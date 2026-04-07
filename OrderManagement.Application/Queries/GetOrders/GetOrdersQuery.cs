using MediatR;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Queries.GetOrders;

public record GetOrdersQuery() : IRequest<IEnumerable<OrderSummaryDto>>;
