namespace BaseCleanArchitecture.Infrastructure.Repositories
{
    public interface IRepository<TEntity>
    {
        Task CreateAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(Guid id, TEntity entity, CancellationToken cancellationToken = default);
        Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);
        Task<TEntity> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<TEntity>> ToListAsync(CancellationToken cancellationToken = default);
    }
}
