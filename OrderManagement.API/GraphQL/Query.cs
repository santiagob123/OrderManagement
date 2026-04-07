using OrderManagement.Application.Interfaces;
using OrderManagement.Application.DTOs;
using OrderManagement.Domain.Interfaces;
using OrderManagement.Domain.Entities;

namespace OrderManagement.API.GraphQL;

public class Query
{
    [UseFiltering]
    [UseSorting]
    public async Task<IEnumerable<OrderSummaryDto>> GetOrders([Service] IOrderQueryService queryService)
    {
        return await queryService.GetAllOrdersAsync();
    }

    public async Task<OrderDetailDto?> GetOrder(int id, [Service] IOrderQueryService queryService)
    {
        return await queryService.GetOrderDetailsAsync(id);
    }

    public async Task<IEnumerable<Customer>> GetCustomers([Service] IUnitOfWork unitOfWork)
    {
        return await unitOfWork.Customers.GetAllAsync();
    }
}
