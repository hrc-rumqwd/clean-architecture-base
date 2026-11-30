using System.Data;

namespace BaseCleanArchitecture.Infrastructure.Data
{
    public interface IUnitOfWork
    {
        Task BeginTransactionAsync(IsolationLevel? isolationLevel = null, CancellationToken cts = default);
        Task RollbackAsync(CancellationToken cts = default);
        Task CommitAsync(CancellationToken cts = default);
        Task AbortTransactionAsync();
    }
}
