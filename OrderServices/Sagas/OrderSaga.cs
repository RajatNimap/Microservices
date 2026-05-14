using EventBus.Events;
using OrderServices.Infrastructure;
using SharedKernel.Events;
using SharedKernel.Orders.Events;

namespace OrderServices.Sagas;

public sealed class OrderSaga(IOrderStore orderStore, IEventBus eventBus) :
    IIntegrationEventHandler<OrderStartedIntegrationEvent>,
    IIntegrationEventHandler<InventoryReservedIntegrationEvent>,
    IIntegrationEventHandler<InventoryReservationFailedIntegrationEvent>,
    IIntegrationEventHandler<PaymentCompletedIntegrationEvent>,
    IIntegrationEventHandler<PaymentFailedIntegrationEvent>
{
    public async Task HandleAsync(OrderStartedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        if (integrationEvent.Quantity > 5)
        {
            await eventBus.PublishAsync(
                new InventoryReservationFailedIntegrationEvent(
                    integrationEvent.OrderId,
                    "Inventory reservation failed because the demo stock limit is 5 items."),
                cancellationToken);

            return;
        }

        await eventBus.PublishAsync(
            new InventoryReservedIntegrationEvent(
                integrationEvent.OrderId,
                integrationEvent.ProductId,
                integrationEvent.Quantity),
            cancellationToken);
    }

    public async Task HandleAsync(InventoryReservedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        var order = orderStore.GetById(integrationEvent.OrderId);

        if (order is null)
        {
            return;
        }

        order.MarkInventoryReserved();
        orderStore.Update(order);

        if (order.Total > 5000)
        {
            await eventBus.PublishAsync(
                new PaymentFailedIntegrationEvent(
                    order.Id,
                    "Payment failed because the demo payment limit is 5000."),
                cancellationToken);

            return;
        }

        await eventBus.PublishAsync(new PaymentCompletedIntegrationEvent(order.Id), cancellationToken);
    }

    public Task HandleAsync(
        InventoryReservationFailedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        var order = orderStore.GetById(integrationEvent.OrderId);

        if (order is null)
        {
            return Task.CompletedTask;
        }

        order.Cancel(integrationEvent.Reason);
        orderStore.Update(order);

        return Task.CompletedTask;
    }

    public Task HandleAsync(PaymentCompletedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        var order = orderStore.GetById(integrationEvent.OrderId);

        if (order is null)
        {
            return Task.CompletedTask;
        }

        order.Complete();
        orderStore.Update(order);

        return Task.CompletedTask;
    }

    public Task HandleAsync(PaymentFailedIntegrationEvent integrationEvent, CancellationToken cancellationToken = default)
    {
        var order = orderStore.GetById(integrationEvent.OrderId);

        if (order is null)
        {
            return Task.CompletedTask;
        }

        order.Cancel($"{integrationEvent.Reason} Reserved inventory was released by the saga.");
        orderStore.Update(order);

        return Task.CompletedTask;
    }
}

