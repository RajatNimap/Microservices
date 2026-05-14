using OrderServices.Infrastructure;
using SharedKernel.Abstractions;
using SharedKernel.Orders;

namespace OrderServices.Queries;

public sealed class GetOrderByIdQueryHandler(IOrderStore orderStore) : IQueryHandler<GetOrderByIdQuery, OrderDto?>
{
    public Task<OrderDto?> HandleAsync(GetOrderByIdQuery query, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(orderStore.GetById(query.OrderId)?.ToDto());
    }
}

