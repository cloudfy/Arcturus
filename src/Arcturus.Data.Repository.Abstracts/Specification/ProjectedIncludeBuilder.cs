namespace Arcturus.Repository.Specification;

internal sealed class ProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TCurrent>(
    Specification<TEntity, TResult> specification,
    IIncludeBuilder<TEntity, TBranchRoot, TCurrent> builder)
    : IProjectedIncludeBuilder<TEntity, TResult, TBranchRoot, TCurrent>
{
    public Specification<TEntity, TResult> Specification { get; } = specification;
    Specification<TEntity> IIncludeBuilder<TEntity, TBranchRoot, TCurrent>.Specification => Specification;
    public string RootPath => builder.RootPath;
    public string CurrentPath => builder.CurrentPath;
}
