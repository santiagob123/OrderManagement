using System.Reflection;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces;
using OrderManagement.Infrastructure.Persistence;

namespace OrderManagement.Infrastructure.Repositories;

public class OrderRepository : EfRepository<Order>, IOrderRepository
{
    public OrderRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Order?> GetByIdRawAsync(int id)
    {
        var connectionString = _context.Database.GetDbConnection().ConnectionString;
        using var connection = new Microsoft.Data.Sqlite.SqliteConnection(connectionString);
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, CustomerId, CreatedAt, Status FROM Orders WHERE Id = @id";
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            var order = (Order)Activator.CreateInstance(typeof(Order), true)!;
            
            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            typeof(Order).GetProperty("CustomerId", flags)?.SetValue(order, reader.GetInt32(1));
            typeof(Order).GetProperty("Id", flags)?.SetValue(order, reader.GetInt32(0));
            typeof(Order).GetProperty("CreatedAt", flags)?.SetValue(order, reader.GetDateTime(2));
            // Status ahora es enum, parseamos desde el string almacenado en la BD
            var statusStr = reader.GetString(3);
            if (Enum.TryParse<OrderStatus>(statusStr, out var status))
                typeof(Order).GetProperty("Status", flags)?.SetValue(order, status);
            
            return order;
        }

        return null;
    }

    public async Task<IEnumerable<Order>> GetOrdersByCustomerAsync(int customerId)
    {
        // AsNoTracking: estas órdenes son solo para lectura, no las modificamos
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.CustomerId == customerId)
            .ToListAsync();
    }

    public override async Task<Order?> GetByIdAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);
    }
}
