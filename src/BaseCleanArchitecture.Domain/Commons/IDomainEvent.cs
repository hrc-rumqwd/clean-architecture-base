namespace BaseCleanArchitecture.Domain.Commons
{
    public interface IDomainEvent
    {
        Guid Id { get; }
        DateTime OccurredOnUtc { get; }
    }
}
