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
                    o.Id, 
                    o.CustomerId, 
                    c.FirstName || ' ' || c.LastName as CustomerName,
                    SUM(COALESCE(oi.Quantity * oi.UnitPrice, 0)) as TotalAmount,
                    o.CreatedAt,
                    o.Status
                FROM Orders o
                JOIN Customers c ON o.CustomerId = c.Id
                LEFT JOIN OrderItems oi ON o.Id = oi.OrderId
                GROUP BY o.Id";

            var rawResults = await connection.QueryAsync<dynamic>(sql);
            
            return rawResults.Select(row => new OrderSummaryDto
            {
                Id = Convert.ToInt32(row.Id),
                CustomerId = Convert.ToInt32(row.CustomerId),
                CustomerName = Convert.ToString(row.CustomerName),
                TotalAmount = Convert.ToDecimal(row.TotalAmount),
                CreatedAt = DateTime.Parse(Convert.ToString(row.CreatedAt)),
                Status = Convert.ToString(row.Status)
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
                    o.Id, 
                    o.CustomerId, 
                    c.FirstName || ' ' || c.LastName as CustomerName,
                    c.Email as CustomerEmail,
                    o.CreatedAt,
                    o.Status
                FROM Orders o
                JOIN Customers c ON o.CustomerId = c.Id
                WHERE o.Id = @Id";

            const string sqlItems = "SELECT ProductName, Quantity, UnitPrice FROM OrderItems WHERE OrderId = @Id";

            var order = await connection.QuerySingleOrDefaultAsync<dynamic>(sqlOrder, new { Id = id });

            if (order == null) return null;

            var items = await connection.QueryAsync<OrderItemDto>(sqlItems, new { Id = id });

            decimal totalAmount = items.Sum(i => (decimal)i.Quantity * i.UnitPrice);

            return new OrderDetailDto
            {
                Id = Convert.ToInt32(order.Id),
                CustomerId = Convert.ToInt32(order.CustomerId),
                CustomerName = Convert.ToString(order.CustomerName),
                CustomerEmail = Convert.ToString(order.CustomerEmail),
                TotalAmount = totalAmount,
                CreatedAt = DateTime.Parse(Convert.ToString(order.CreatedAt)),
                Status = Convert.ToString(order.Status),
                Items = items.ToList()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing GetOrderDetailsAsync for ID {Id}", id);
            throw;
        }
    }
}
