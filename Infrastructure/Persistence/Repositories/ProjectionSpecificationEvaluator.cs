using Application.Specifications;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public static class ProjectionSpecificationEvaluator<T, TResult> where T : class
{
    public static IQueryable<TResult> GetQuery(
        IQueryable<T> input,
        IProjectionSpecification<T, TResult> spec)
    {
        var query = input;

        if (spec.Criteria != null)
        {
            query = query.Where(spec.Criteria);
        }

        query = spec.Includes.Aggregate(query, (current, include) => current.Include(include));

        return query.Select(spec.Projection);
    }
}
