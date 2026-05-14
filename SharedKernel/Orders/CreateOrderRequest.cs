namespace SharedKernel.Orders;

public sealed record CreateOrderRequest(
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    string CustomerEmail);

