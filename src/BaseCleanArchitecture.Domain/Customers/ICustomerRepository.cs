
using BaseCleanArchitecture.Domain.ValueObjects;

namespace BaseCleanArchitecture.Domain.Customers
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Customer?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);
        void Add(Customer customer);
        void Update(Customer customer);
    }
}
