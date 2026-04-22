using Dapper;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Interfaces;
using Microsoft.Extensions.Logging;
using System.Data;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Infrastructure.Persistence;

namespace OrderManagement.Infrastructure.Queries;

public class OrderQueryService : IOrderQueryService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<OrderQueryService> _logger;

    public OrderQueryService(ApplicationDbContext context, ILogger<OrderQueryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    private async Task<IDbConnection> GetOpenConnectionAsync()
    {
        var connection = _context.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync();
        }
        return connection;
    }

    public async Task<IEnumerable<OrderSummaryDto>> GetAllOrdersAsync()
    {
        try 
        {
            var connection = await GetOpenConnectionAsync();
            const string sql = @"
                SELECT 
                    o.""Id"", 
                    o.""CustomerId"", 
                    c.""FirstName"" || ' ' || c.""LastName"" as ""CustomerName"",
                    SUM(COALESCE(oi.""Quantity"" * oi.""UnitPrice"", 0)) as ""TotalAmount"",
                    o.""CreatedAt"",
                    o.""Status"",
                    o.""TableId"",
                    STRING_AGG(oi.""Quantity"" || 'x ' || oi.""ProductName"", ', ') as ""ItemsSummary""
                FROM ""Orders"" o
                JOIN ""Customers"" c ON o.""CustomerId"" = c.""Id""
                LEFT JOIN ""OrderItems"" oi ON o.""Id"" = oi.""OrderId""
                GROUP BY o.""Id"", o.""CustomerId"", c.""FirstName"", c.""LastName"", o.""CreatedAt"", o.""Status"", o.""TableId""";

            var rawResults = await connection.QueryAsync<dynamic>(sql);
            
            return rawResults.Select(row => new OrderSummaryDto
            {
                Id = Convert.ToInt32(row.Id),
                CustomerId = Convert.ToInt32(row.CustomerId),
                CustomerName = Convert.ToString(row.CustomerName),
                TotalAmount = Convert.ToDecimal(row.TotalAmount),
                CreatedAt = DateTime.Parse(Convert.ToString(row.CreatedAt)),
                Status = Convert.ToString(row.Status),
                TableId = row.TableId == null ? null : Convert.ToInt32(row.TableId),
                ItemsSummary = row.ItemsSummary == null ? "" : Convert.ToString(row.ItemsSummary)
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing GetAllOrdersAsync");
            throw;
        }
    }

    public async Task<OrderDetailDto?> GetOrderDetailsAsync(int id)
    {
        try 
        {
            var connection = await GetOpenConnectionAsync();
            const string sqlOrder = @"
                SELECT 
                    o.""Id"", 
                    o.""CustomerId"", 
                    c.""FirstName"" || ' ' || c.""LastName"" as ""CustomerName"",
                    c.""Email"" as ""CustomerEmail"",
                    c.""Phone"" as ""CustomerPhone"",
                    o.""CreatedAt"",
                    o.""Status"",
                    o.""TableId"",
                    COALESCE(o.""PointsRedeemed"", 0) as ""PointsRedeemed"",
                    COALESCE(o.""DiscountAmount"", 0) as ""DiscountAmount""
                FROM ""Orders"" o
                JOIN ""Customers"" c ON o.""CustomerId"" = c.""Id""
                WHERE o.""Id"" = @Id";

            const string sqlItems = "SELECT \"ProductName\", \"Quantity\", \"UnitPrice\" FROM \"OrderItems\" WHERE \"OrderId\" = @Id";

            var order = await connection.QuerySingleOrDefaultAsync<dynamic>(sqlOrder, new { Id = id });

            if (order == null) return null;

            var items = await connection.QueryAsync<OrderItemDto>(sqlItems, new { Id = id });

            return new OrderDetailDto
            {
                Id = Convert.ToInt32(order.Id),
                CustomerId = Convert.ToInt32(order.CustomerId),
                CustomerName = Convert.ToString(order.CustomerName),
                CustomerPhone = Convert.ToString(order.CustomerPhone),
                PointsRedeemed = Convert.ToInt32(order.PointsRedeemed),
                DiscountAmount = Convert.ToDecimal(order.DiscountAmount),
                TotalAmount = items.Sum(i => (decimal)i.Quantity * i.UnitPrice) - Convert.ToDecimal(order.DiscountAmount),
                CreatedAt = DateTime.Parse(Convert.ToString(order.CreatedAt)),
                Status = Convert.ToString(order.Status),
                TableId = order.TableId == null ? null : Convert.ToInt32(order.TableId),
                Items = items.ToList()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing GetOrderDetailsAsync for ID {Id}", id);
            throw;
        }
    }

    public async Task<DashboardSummaryDto> GetDashboardStatsAsync()
    {
        try 
        {
            var connection = await GetOpenConnectionAsync();
            const string sqlOrders = @"
                SELECT 
                    COUNT(""Id"") as ""TotalOrders"",
                    SUM(COALESCE((SELECT SUM(""Quantity"" * ""UnitPrice"") FROM ""OrderItems"" WHERE ""OrderId"" = ""Orders"".""Id""), 0)) as ""TodayRevenue""
                FROM ""Orders""
                WHERE ""CreatedAt""::date = CURRENT_DATE AND ""Status""::int != 2 AND ""Status""::int != 8"; // Exclude Cancelled (2, 8)

            const string sqlTopProducts = @"
                SELECT 
                    ""ProductName"",
                    SUM(""Quantity"") as ""TotalSold"",
                    SUM(""Quantity"" * ""UnitPrice"") as ""TotalRevenue""
                FROM ""OrderItems"" oi
                JOIN ""Orders"" o ON oi.""OrderId"" = o.""Id""
                WHERE o.""Status""::int != 2 AND o.""Status""::int != 8
                GROUP BY ""ProductName""
                ORDER BY ""TotalSold"" DESC
                LIMIT 5";

            var basicStats = await connection.QuerySingleOrDefaultAsync<dynamic>(sqlOrders);
            var topProducts = await connection.QueryAsync<ProductSalesDto>(sqlTopProducts);

            int totalOrders = basicStats?.TotalOrders != null ? Convert.ToInt32(basicStats.TotalOrders) : 0;
            decimal todayRev = basicStats?.TodayRevenue != null ? Convert.ToDecimal(basicStats.TodayRevenue) : 0;
            decimal avgTicket = totalOrders > 0 ? (todayRev / totalOrders) : 0;

            return new DashboardSummaryDto
            {
                TotalOrders = totalOrders,
                TodayRevenue = todayRev,
                AverageTicket = avgTicket,
                TopProducts = topProducts.ToList()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing GetDashboardStatsAsync");
            throw;
        }
    }
}
