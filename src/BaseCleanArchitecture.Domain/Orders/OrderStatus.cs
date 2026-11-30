using BaseCleanArchitecture.Domain.Commons;

namespace BaseCleanArchitecture.Domain.Orders
{
    public abstract class OrderStatus : Enumeration<OrderStatus>
    {
        public static readonly OrderStatus Draft = new DraftStatus();
        public static readonly OrderStatus Confirmed = new ConfirmedStatus();
        public static readonly OrderStatus Shipped = new ShippedStatus();
        public static readonly OrderStatus Delivered = new DeliveredStatus();
        public static readonly OrderStatus Cancelled = new CancelledStatus();

        private OrderStatus(int id, string name) : base(id, name) { }

        public abstract bool CanTransitionTo(OrderStatus next);

        private sealed class DraftStatus : OrderStatus
        {
            public DraftStatus() : base(1, "Draft") { }

            public override bool CanTransitionTo(OrderStatus next) =>
                next == Confirmed || next == Cancelled;
        }

        private sealed class ConfirmedStatus : OrderStatus
        {
            public ConfirmedStatus() : base(2, "Confirmed") { }

            public override bool CanTransitionTo(OrderStatus next) =>
                next == Shipped || next == Cancelled;
        }

        private sealed class ShippedStatus : OrderStatus
        {
            public ShippedStatus() : base(3, "Shipped") { }

            public override bool CanTransitionTo(OrderStatus next) =>
                next == Delivered || next == Cancelled;
        }

        private sealed class DeliveredStatus : OrderStatus
        {
            public DeliveredStatus() : base(4, "Delivered") { }

            public override bool CanTransitionTo(OrderStatus next) =>
                next == Delivered || next == Cancelled;
        }

        private sealed class CancelledStatus : OrderStatus
        {
            public CancelledStatus() : base(5, "Cancenlled") { }

            public override bool CanTransitionTo(OrderStatus next) =>
                next == Delivered || next == Cancelled;
        }

        
    }
}
