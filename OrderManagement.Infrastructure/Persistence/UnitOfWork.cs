using OrderManagement.Domain.Interfaces;
using OrderManagement.Infrastructure.Repositories;

namespace OrderManagement.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IOrderRepository? _orders;
    private ICustomerRepository? _customers;
    private IProductRepository? _products;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IOrderRepository Orders => _orders ??= new OrderRepository(_context);
    public ICustomerRepository Customers => _customers ??= new CustomerRepository(_context);
    public IProductRepository Products => _products ??= new ProductRepository(_context);

    public async Task<int> CommitAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task RollbackAsync()
    {
        // En EF Core, el rollback se maneja no llamando a SaveChanges o 
        // usando transacciones explícitas si es necesario.
        // Para este nivel simple, simplemente no hacemos nada o descartamos cambios.
        await Task.CompletedTask;
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
