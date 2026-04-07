using Microsoft.Extensions.Caching.Memory;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces;

namespace OrderManagement.Infrastructure.Proxies;

public class CachedOrderRepository : IOrderRepository
{
    private readonly IOrderRepository _innerRepository;
    private readonly IMemoryCache _cache;

    public CachedOrderRepository(IOrderRepository innerRepository, IMemoryCache cache)
    {
        _innerRepository = innerRepository;
        _cache = cache;
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        string cacheKey = $"Order_{id}";

        if (!_cache.TryGetValue(cacheKey, out Order? order))
        {
            order = await _innerRepository.GetByIdAsync(id);
            if (order != null)
            {
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));
                _cache.Set(cacheKey, order, cacheOptions);
            }
        }

        return order;
    }

    public Task<IEnumerable<Order>> GetAllAsync() => _innerRepository.GetAllAsync();
    public Task AddAsync(Order entity) => _innerRepository.AddAsync(entity);
    public void Update(Order entity) => _innerRepository.Update(entity);
    public void Delete(Order entity) => _innerRepository.Delete(entity);
    public Task<IEnumerable<Order>> GetOrdersByCustomerAsync(int customerId) => _innerRepository.GetOrdersByCustomerAsync(customerId);
    public Task<Order?> GetByIdRawAsync(int id) => _innerRepository.GetByIdRawAsync(id);
    public Task<IEnumerable<Order>> FindAsync(ISpecification<Order> specification) => _innerRepository.FindAsync(specification);
}
