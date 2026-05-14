using EventBus.Events;
using OrderServices.Infrastructure;
using SharedKernel.Abstractions;
using SharedKernel.Orders;
using SharedKernel.Orders.Events;

namespace OrderServices.Commands;

public sealed class CreateOrderCommandHandler(
    IOrderStore orderStore,
    IEventBus eventBus) : ICommandHandler<CreateOrderCommand, OrderDto>
{
    public async Task<OrderDto> HandleAsync(CreateOrderCommand command, CancellationToken cancellationToken = default)
    {
        if (command.Quantity <= 0)
        {
            throw new InvalidOperationException("Quantity must be greater than zero.");
        }

        if (command.UnitPrice <= 0)
        {
            throw new InvalidOperationException("Unit price must be greater than zero.");
        }

        var order = Order.Create(
            command.ProductId,
            command.ProductName,
            command.Quantity,
            command.UnitPrice,
            command.CustomerEmail);

        orderStore.Add(order);

        await eventBus.PublishAsync(
            new OrderStartedIntegrationEvent(
                order.Id,
                order.ProductId,
                order.ProductName,
                order.Quantity,
                order.Total,
                order.CustomerEmail),
            cancellationToken);

        return orderStore.GetById(order.Id)!.ToDto();
    }
}

