using SharedKernel.Events;

namespace SharedKernel.Orders.Events;

public sealed record PaymentCompletedIntegrationEvent(
    Guid OrderId,
    Guid EventId,
    DateTime OccurredOnUtc) : IIntegrationEvent
{
    public PaymentCompletedIntegrationEvent(Guid orderId)
        : this(orderId, Guid.NewGuid(), DateTime.UtcNow)
    {

    }
}

