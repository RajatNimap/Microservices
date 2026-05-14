using System.Collections.Concurrent;

namespace OrderServices.Infrastructure;

public sealed class InMemoryOrderStore : IOrderStore
{
    private readonly ConcurrentDictionary<Guid, Order> _orders = new();

    public void Add(Order order)
    {
        _orders[order.Id] = order;
    }

    public Order? GetById(Guid id)
    {
        return _orders.TryGetValue(id, out var order)
            ? order
            : null;
    }

    public IReadOnlyCollection<Order> GetAll()
    {
        return _orders.Values
            .OrderByDescending(order => order.CreatedAtUtc)
            .ToArray();
    }

    public void Update(Order order)
    {
        _orders[order.Id] = order;
    }
}

