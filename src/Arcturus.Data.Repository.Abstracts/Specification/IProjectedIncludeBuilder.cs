namespace Arcturus.Repository.Specification;

/// <summary>
/// Represents an include chain that retains the result type of a projected specification.
/// </summary>
/// <typeparam name="TEntity">The entity being queried.</typeparam>
/// <typeparam name="TResult">The projected result type.</typeparam>
/// <typeparam name="TBranchRoot">The root navigation type of the current branch.</typeparam>
/// <typeparam name="TCurrent">The current navigation type.</typeparam>
public interface IProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TCurrent>
    : IIncludeBuilder<TEntity, TBranchRoot, TCurrent>
{
    /// <summary>Gets the projected specification associated with the include chain.</summary>
    new Specification<TEntity, TResult> Specification { get; }
}
