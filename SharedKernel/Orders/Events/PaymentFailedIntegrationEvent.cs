using SharedKernel.Events;

namespace SharedKernel.Orders.Events;

public sealed record PaymentFailedIntegrationEvent(
    Guid OrderId,
    string Reason,
    Guid EventId,
    DateTime OccurredOnUtc) : IIntegrationEvent
{
    public PaymentFailedIntegrationEvent(Guid orderId, string reason)
        : this(orderId, reason, Guid.NewGuid(), DateTime.UtcNow)
    {
    }
}

