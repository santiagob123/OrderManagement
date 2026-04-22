using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Interfaces;

public interface IOrderQueryService
{
    Task<IEnumerable<OrderSummaryDto>> GetAllOrdersAsync();
    Task<OrderDetailDto?> GetOrderDetailsAsync(int id);
    Task<DashboardSummaryDto> GetDashboardStatsAsync();
}
