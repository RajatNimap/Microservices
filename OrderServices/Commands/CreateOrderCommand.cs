using SharedKernel.Abstractions;
using SharedKernel.Orders;

namespace OrderServices.Commands;

public sealed record CreateOrderCommand(
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    string CustomerEmail) : ICommand<OrderDto>;

