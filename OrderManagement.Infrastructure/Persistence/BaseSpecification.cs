using System.Linq.Expressions;
using OrderManagement.Domain.Interfaces;

namespace OrderManagement.Infrastructure.Persistence;

public abstract class BaseSpecification<T> : ISpecification<T>
{
    protected BaseSpecification(Expression<Func<T, bool>> criteria)
    {
        Criteria = criteria;
    }

    public Expression<Func<T, bool>> Criteria { get; }
    public List<Expression<Func<T, object>>> Includes { get; } = new();

    protected void AddInclude(Expression<Func<T, object>> includeExpression)
    {
        Includes.Add(includeExpression);
    }

    public bool IsSatisfiedBy(T entity)
    {
        return Criteria.Compile()(entity);
    }
}
