using MediatR;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.Application.Queries.GetOrderById;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDetailDto?>
{
    private readonly IOrderQueryService _queryService;

    public GetOrderByIdQueryHandler(IOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    public async Task<OrderDetailDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        return await _queryService.GetOrderDetailsAsync(request.Id);
    }
}
