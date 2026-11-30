using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace BaseCleanArchitecture.Infrastructure.Data
{
    public class AppDbContext : DbContext, IUnitOfWork
    {
        private IDbContextTransaction _transaction;

        public AppDbContext(DbContextOptions<AppDbContext> options)
            :base(options)
        {
        }

        public async Task AbortTransactionAsync()
        {
            if(_transaction is null)
                throw new InvalidOperationException("Could not abort transaction cause transaction has not begun before.");

            await _transaction.DisposeAsync();
        }

        public async Task BeginTransactionAsync(IsolationLevel? isolationLevel = null, CancellationToken cts = default)
        {
            if (_transaction is not null)
                throw new InvalidOperationException("Transaction has been begun before");
            _transaction = await Database.BeginTransactionAsync(isolationLevel ?? IsolationLevel.ReadCommitted, cts);
        }

        public async Task CommitAsync(CancellationToken cts = default)
        {
            if(_transaction is null)
                throw new InvalidOperationException("Could not commit when transaction has not been begun.");
            await _transaction.CommitAsync(cts);
        }

        public async Task RollbackAsync(CancellationToken cts = default)
        {
            if (_transaction is null)
                throw new InvalidOperationException("Could not rollback when transaction has not been begun.");
            await _transaction.RollbackAsync(cts);
        }
    }
}
