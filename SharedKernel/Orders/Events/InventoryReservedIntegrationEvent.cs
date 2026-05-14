using SharedKernel.Events;

namespace SharedKernel.Orders.Events;

public sealed record InventoryReservedIntegrationEvent(
    Guid OrderId,
    int ProductId,
    int Quantity,
    Guid EventId,
    DateTime OccurredOnUtc) : IIntegrationEvent
{
    public InventoryReservedIntegrationEvent(Guid orderId, int productId, int quantity)
        : this(orderId, productId, quantity, Guid.NewGuid(), DateTime.UtcNow)
    {
    }
}

