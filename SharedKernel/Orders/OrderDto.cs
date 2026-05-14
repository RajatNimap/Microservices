namespace SharedKernel.Orders;

public sealed record OrderDto(
    Guid Id,
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Total,
    string CustomerEmail,
    OrderStatus Status,
    string? FailureReason,
    DateTime CreatedAtUtc);

