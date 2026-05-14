namespace OrderServices.Infrastructure;

public interface IOrderStore
{
    void Add(Order order);

    Order? GetById(Guid id);

    IReadOnlyCollection<Order> GetAll();

    void Update(Order order);
}

