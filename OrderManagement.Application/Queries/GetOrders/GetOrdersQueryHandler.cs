using MediatR;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.Application.Queries.GetOrders;

public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, IEnumerable<OrderSummaryDto>>
{
    private readonly IOrderQueryService _queryService;

    public GetOrdersQueryHandler(IOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    public async Task<IEnumerable<OrderSummaryDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        return await _queryService.GetAllOrdersAsync();
    }
}
