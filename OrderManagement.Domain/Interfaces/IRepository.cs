using System.Linq.Expressions;

namespace OrderManagement.Domain.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(ISpecification<T> specification);
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}
