using SharedKernel.Abstractions;
using SharedKernel.Orders;

namespace OrderServices.Queries;

public sealed record GetOrderByIdQuery(Guid OrderId) : IQuery<OrderDto?>;

