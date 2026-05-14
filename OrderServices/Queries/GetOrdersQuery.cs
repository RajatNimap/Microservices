using SharedKernel.Abstractions;
using SharedKernel.Orders;

namespace OrderServices.Queries;

public sealed record GetOrdersQuery : IQuery<IReadOnlyCollection<OrderDto>>;

