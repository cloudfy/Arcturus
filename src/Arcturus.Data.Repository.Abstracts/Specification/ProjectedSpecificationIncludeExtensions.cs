namespace Arcturus.Repository.Specification;

/// <summary>Provides include chains that retain a specification's projected result type.</summary>
public static class ProjectedSpecificationIncludeExtensions
{
    /// <summary>Includes a reference navigation in a projected specification.</summary>
    public static IProjectedIncludeBuilder<TEntity, TResult, TProperty, TProperty> Include<TEntity, TResult, TProperty>(
        this Specification<TEntity, TResult> specification,
        Expression<Func<TEntity, TProperty?>> navigation) where TProperty : class
        => new ProjectedIncludeBuilder<TEntity, TResult, TProperty, TProperty>(
            specification, SpecificationIncludeExtensions.Include((Specification<TEntity>)specification, navigation));

    /// <summary>Includes a collection navigation in a projected specification.</summary>
    public static IProjectedIncludeBuilder<TEntity, TResult, TElement, TElement> Include<TEntity, TResult, TElement>(
        this Specification<TEntity, TResult> specification,
        Expression<Func<TEntity, ICollection<TElement>>> navigation) where TElement : class
        => new ProjectedIncludeBuilder<TEntity, TResult, TElement, TElement>(
            specification, SpecificationIncludeExtensions.Include((Specification<TEntity>)specification, navigation));

    /// <summary>Starts a new reference include at the entity root.</summary>
    public static IProjectedIncludeBuilder<TEntity, TResult, TNext, TNext> Include<TEntity, TResult, TBranchRoot, TCurrent, TNext>(
        this IProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TCurrent> builder,
        Expression<Func<TEntity, TNext?>> navigation) where TNext : class
        => builder.Specification.Include(navigation);

    /// <summary>Starts a new collection include at the entity root.</summary>
    public static IProjectedIncludeBuilder<TEntity, TResult, TElement, TElement> Include<TEntity, TResult, TBranchRoot, TCurrent, TElement>(
        this IProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TCurrent> builder,
        Expression<Func<TEntity, ICollection<TElement>>> navigation) where TElement : class
        => builder.Specification.Include(navigation);

    /// <summary>Includes a reference navigation from the current navigation.</summary>
    public static IProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TNext> ThenInclude<TEntity, TResult, TBranchRoot, TCurrent, TNext>(
        this IProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TCurrent> builder,
        Expression<Func<TCurrent, TNext?>> navigation) where TNext : class
        => new ProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TNext>(
            builder.Specification, SpecificationIncludeExtensions.ThenInclude((IIncludeBuilder<TEntity, TBranchRoot, TCurrent>)builder, navigation));

    /// <summary>Includes a collection navigation from the current navigation.</summary>
    public static IProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TElement> ThenInclude<TEntity, TResult, TBranchRoot, TCurrent, TElement>(
        this IProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TCurrent> builder,
        Expression<Func<TCurrent, ICollection<TElement>>> navigation) where TElement : class
        => new ProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TElement>(
            builder.Specification, SpecificationIncludeExtensions.ThenInclude((IIncludeBuilder<TEntity, TBranchRoot, TCurrent>)builder, navigation));

    /// <summary>Includes a reference navigation from the root of the current branch.</summary>
    public static IProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TNext> AndInclude<TEntity, TResult, TBranchRoot, TCurrent, TNext>(
        this IProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TCurrent> builder,
        Expression<Func<TBranchRoot, TNext?>> navigation) where TNext : class
        => new ProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TNext>(
            builder.Specification, SpecificationIncludeExtensions.AndInclude((IIncludeBuilder<TEntity, TBranchRoot, TCurrent>)builder, navigation));

    /// <summary>Includes a collection navigation from the root of the current branch.</summary>
    public static IProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TElement> AndInclude<TEntity, TResult, TBranchRoot, TCurrent, TElement>(
        this IProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TCurrent> builder,
        Expression<Func<TBranchRoot, ICollection<TElement>>> navigation) where TElement : class
        => new ProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TElement>(
            builder.Specification, SpecificationIncludeExtensions.AndInclude((IIncludeBuilder<TEntity, TBranchRoot, TCurrent>)builder, navigation));
}
