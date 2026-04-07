namespace OrderManagement.Domain.Interfaces;

public interface ISpecification<T>
{
    bool IsSatisfiedBy(T entity);
    // Para simplificar esta etapa, usaremos un predicado básico
    System.Linq.Expressions.Expression<Func<T, bool>> Criteria { get; }
    List<System.Linq.Expressions.Expression<Func<T, object>>> Includes { get; }
}
