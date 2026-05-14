using OrderServices.Infrastructure;
using SharedKernel.Abstractions;
using SharedKernel.Orders;

namespace OrderServices.Queries;

public sealed class GetOrdersQueryHandler(IOrderStore orderStore) : IQueryHandler<GetOrdersQuery, IReadOnlyCollection<OrderDto>>
{
    public Task<IReadOnlyCollection<OrderDto>> HandleAsync(
        GetOrdersQuery query,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<OrderDto> orders = orderStore.GetAll()
            .Select(order => order.ToDto())
            .ToArray();

        return Task.FromResult(orders);
    }
}

