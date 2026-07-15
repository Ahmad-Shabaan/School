using System.Linq.Expressions;

namespace Application.Specifications;

public interface IProjectionSpecification<T, TResult> where T : class
{
    Expression<Func<T, bool>>? Criteria { get; }

    List<Expression<Func<T, object>>> Includes { get; }

    Expression<Func<T, TResult>> Projection { get; }
}
