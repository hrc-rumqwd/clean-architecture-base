using BaseCleanArchitecture.Domain.Commons;

namespace BaseCleanArchitecture.Domain.Customers
{
    public sealed record CustomerCreatedDomainEvent(Guid CustomerId) : IDomainEvent
    {
        public Guid Id { get; } = Guid.NewGuid();
        public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
    }
}
