using SharedKernel.Events;

namespace SharedKernel.Orders.Events;

public sealed record InventoryReservationFailedIntegrationEvent(
    Guid OrderId,
    string Reason,
    Guid EventId,
    DateTime OccurredOnUtc) : IIntegrationEvent
{
    public InventoryReservationFailedIntegrationEvent(Guid orderId, string reason)
        : this(orderId, reason, Guid.NewGuid(), DateTime.UtcNow)
    {
    }
}

