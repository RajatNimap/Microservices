using SharedKernel.Events;

namespace SharedKernel.Orders.Events;

public sealed record OrderStartedIntegrationEvent(
    Guid OrderId,
    int ProductId,
    string ProductName,
    int Quantity,
    decimal Total,
    string CustomerEmail,
    Guid EventId,
    DateTime OccurredOnUtc) : IIntegrationEvent
{
    public OrderStartedIntegrationEvent(
        Guid orderId,
        int productId,
        string productName,
        int quantity,
        decimal total,
        string customerEmail)
        : this(orderId, productId, productName, quantity, total, customerEmail, Guid.NewGuid(), DateTime.UtcNow)
    {
    }
}

