using BaseCleanArchitecture.Domain.Customers;
using BaseCleanArchitecture.Domain.ValueObjects;

namespace BaseCleanArchitecture.Infrastructure.Data.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        public void Add(Customer customer)
        {
            throw new NotImplementedException();
        }

        public Task<Customer?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public void Update(Customer customer)
        {
            throw new NotImplementedException();
        }
    }
}
