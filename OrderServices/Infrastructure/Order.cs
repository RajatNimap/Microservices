using SharedKernel.Orders;

namespace OrderServices.Infrastructure;

public sealed class Order
{
    private Order(
        Guid id,
        int productId,
        string productName,
        int quantity,
        decimal unitPrice,
        string customerEmail)
    {
        Id = id;
        ProductId = productId;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
        CustomerEmail = customerEmail;
        Status = OrderStatus.Pending;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; }

    public int ProductId { get; }

    public string ProductName { get; }

    public int Quantity { get; }

    public decimal UnitPrice { get; }

    public decimal Total => Quantity * UnitPrice;

    public string CustomerEmail { get; }

    public OrderStatus Status { get; private set; }

    public string? FailureReason { get; private set; }

    public DateTime CreatedAtUtc { get; }

    public static Order Create(
        int productId,
        string productName,
        int quantity,
        decimal unitPrice,
        string customerEmail)
    {
        return new Order(Guid.NewGuid(), productId, productName, quantity, unitPrice, customerEmail);
    }

    public void MarkInventoryReserved()
    {
        Status = OrderStatus.InventoryReserved;
        FailureReason = null;
    }

    public void Complete()
    {
        Status = OrderStatus.Completed;
        FailureReason = null;
    }

    public void Cancel(string reason)
    {
        Status = OrderStatus.Cancelled;
        FailureReason = reason;
    }

    public OrderDto ToDto()
    {
        return new OrderDto(
            Id,
            ProductId,
            ProductName,
            Quantity,
            UnitPrice,
            Total,
            CustomerEmail,
            Status,
            FailureReason,
            CreatedAtUtc);
    }
}

