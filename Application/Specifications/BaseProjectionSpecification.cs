using System.Linq.Expressions;

namespace Application.Specifications;

public abstract class BaseProjectionSpecification<T, TResult> : IProjectionSpecification<T, TResult> where T : class
{
    public Expression<Func<T, bool>>? Criteria { get; protected set; }

    public List<Expression<Func<T, object>>> Includes { get; } = new();

    public Expression<Func<T, TResult>> Projection { get; protected set; }

    protected BaseProjectionSpecification(Expression<Func<T, TResult>> projection)
    {
        Projection = projection;
    }

    protected virtual void AddInclude(Expression<Func<T, object>> includeExpression)
    {
        Includes.Add(includeExpression);
    }

    protected virtual void AddCriteria(Expression<Func<T, bool>> criteria)
    {
        Criteria = criteria;
    }
}
