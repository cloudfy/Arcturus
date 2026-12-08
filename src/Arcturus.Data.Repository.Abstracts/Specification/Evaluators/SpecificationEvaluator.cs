namespace Arcturus.Repository.Specification;

/// <summary>
/// Provides a base class for executing specifications on a queryable source.
/// </summary>
/// <remarks>This class is designed to encapsulate the logic for applying a specification to a queryable source.
/// Derived classes must implement the <see cref="Apply"/> method to define the specific query transformation based on
/// the provided <see cref="Specification{TEntity}"/>.</remarks>
/// <typeparam name="TEntity">The type of the entity being queried. Must be a reference type.</typeparam>
/// <param name="specification"></param>
public abstract class SpecificationEvaluator<TEntity>(ISpecification<TEntity> specification)
    where TEntity : class
{
    /// <summary>
    /// Gets the specification to be applied to the queryable source. This property is initialized through the constructor
    /// </summary>
    protected internal ISpecification<TEntity> Specification = specification;

    /// <summary>
    /// Applies a query transformation to the specified <see cref="IQueryable{TEntity}"/> source.
    /// </summary>
    /// <remarks>This method is intended to modify or filter the provided query source based on specific
    /// criteria or logic. The exact transformation depends on the implementation in derived classes.</remarks>
    /// <param name="source">The <see cref="IQueryable{TEntity}"/> to which the transformation will be applied. Cannot be null.</param>
    /// <returns>A transformed <see cref="IQueryable{TEntity}"/> representing the result of the applied query.</returns>
    public abstract IQueryable<TEntity> Apply(IQueryable<TEntity> source);
    /// <summary>
    /// Applies a query transformation to the specified <see cref="IQueryable{TEntity}"/> source.
    /// </summary>
    /// <remarks>This method is intended to modify or filter the provided query source based on specific
    /// criteria or logic. The exact transformation depends on the implementation in derived classes.</remarks>
    /// <param name="source">The <see cref="IQueryable{TEntity}"/> to which the transformation will be applied. Cannot be null.</param>
    /// <returns>A transformed <see cref="IQueryable{TResult}"/> representing the result of the applied query.</returns>
    /// <exception cref="InvalidOperationException">The specification has no projection for the requested result type.</exception>
    public virtual IQueryable<TResult> Apply<TResult>(IQueryable<TEntity> source)
    {
        if (Specification is not ISpecification<TEntity, TResult> projected || projected.Projection is not { } selector)
        {
            throw new InvalidOperationException(
                $"A projection from {typeof(TEntity)} to {typeof(TResult)} is required.");
        }

        return Apply(source).Select(selector);
    }
    /// <summary>
    /// Applies the specification's limit to the query when one is specified.   
    /// </summary>
    /// <param name="source">The query to limit.</param>
    /// <returns>The query, limited to the specified number of results when a limit is specified.</returns>
    protected internal IQueryable<TEntity> ApplyLimit(IQueryable<TEntity> source)
    {
        if (Specification.Limit is not null)
        {
            source = source.Take(Specification.Limit.Value);
        }
        return source;
    }
    /// <summary>
    /// Applies the specification's skip count when one is configured.  
    /// </summary>
    /// <param name="source">The query to apply the skip count to.</param>
    /// <returns>The query after applying the configured skip count, or the original query if none is configured.</returns>
    protected internal IQueryable<TEntity> ApplySkip(IQueryable<TEntity> source)
    {
        if (Specification.Skip is not null)
        {
            source = source.Skip(Specification.Skip.Value);
        }
        return source;
    }
    /// <summary>
    /// Applies the specification's filter expressions to the query.    
    /// </summary>
    /// <param name="source">The query to filter.</param>
    /// <returns>The query with the specification's filter expressions applied.</returns>
    protected internal IQueryable<TEntity> ApplyWhere(IQueryable<TEntity> source)
    {
        foreach (var where in Specification.WhereExpressions)
        {
            source = source.Where(where.Filter);
        }
        return source;
    }
    /// <summary>
    /// Applies the specification's ordering expressions to the query.  
    /// </summary>
    /// <param name="source">The query to order.</param>
    /// <returns>The ordered query, or the source query if no ordering expressions are configured.</returns>
    protected internal IQueryable<TEntity> ApplyOrderBy(IQueryable<TEntity> source)
    {
        IOrderedQueryable<TEntity>? orderedQuery = null;
        bool ordered = false;
        foreach (var orderExpression in Specification.OrderExpressions)
        {
            if (ordered & orderExpression.Descending)
            {
                orderedQuery = orderedQuery!.ThenByDescending(orderExpression.OrderBy);
            }
            else if (ordered & !orderExpression.Descending)
            {
                orderedQuery = orderedQuery!.ThenBy(orderExpression.OrderBy);
            }
            else if (!ordered & orderExpression.Descending)
            {
                orderedQuery = orderedQuery!.OrderByDescending(orderExpression.OrderBy);
            }
            else
            {
                orderedQuery = source.OrderBy(orderExpression.OrderBy);
            }

            ordered = true;
        }
        if (orderedQuery is not null)
        {
            return orderedQuery;
        }

        return source;
    }
}