using BaseCleanArchitecture.Domain.Commons;
using BaseCleanArchitecture.Domain.ValueObjects;

namespace BaseCleanArchitecture.Domain.Orders;

public class OrderItem : AggregateRoot
{
    protected OrderItem(Guid id) : base(id)
    {
    }
    private readonly List<OrderItem> _orderItems = [];
    private const int MaxLineItems = 50;

    public OrderStatus Status { get; private set; } = OrderStatus.Draft;
    public Money TotalAmount { get; private set; } = Money.Zero();
    public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();
}
