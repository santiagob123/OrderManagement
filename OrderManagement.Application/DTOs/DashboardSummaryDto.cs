namespace OrderManagement.Application.DTOs;

public class DashboardSummaryDto
{
    public decimal TodayRevenue { get; set; }
    public decimal AverageTicket { get; set; }
    public int TotalOrders { get; set; }
    public List<ProductSalesDto> TopProducts { get; set; } = new();
}

public class ProductSalesDto
{
    public string ProductName { get; set; } = string.Empty;
    public int TotalSold { get; set; }
    public decimal TotalRevenue { get; set; }
}
