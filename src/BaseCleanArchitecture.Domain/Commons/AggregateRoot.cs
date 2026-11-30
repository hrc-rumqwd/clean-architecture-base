namespace BaseCleanArchitecture.Domain.Commons
{
    public class AggregateRoot : Entity
    {
        protected AggregateRoot(Guid id) : base(id)
        {
        }
    }
}
