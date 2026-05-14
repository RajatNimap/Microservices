using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SharedKernel.Events;

namespace EventBus.Events;

public sealed class InMemoryEventBus(
    IServiceProvider serviceProvider,
    ILogger<InMemoryEventBus> logger) : IEventBus
{
    private readonly Dictionary<Type, List<Type>> _handlers = new();

    public void Subscribe<TEvent, THandler>()
        where TEvent : IIntegrationEvent
        where THandler : IIntegrationEventHandler<TEvent>
    {
        var eventType = typeof(TEvent);
        var handlerType = typeof(THandler);

        if (!_handlers.TryGetValue(eventType, out var handlers))
        {
            handlers = [];
            _handlers[eventType] = handlers;
        }

        if (!handlers.Contains(handlerType))
        {
            handlers.Add(handlerType);
        }
    }

    public async Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent
    {
        var eventType = integrationEvent.GetType();

        if (!_handlers.TryGetValue(eventType, out var handlers))
        {
            logger.LogInformation("No handlers registered for {EventType}", eventType.Name);
            return;
        }

        using var scope = serviceProvider.CreateScope();

        foreach (var handlerType in handlers)
        {
            var handler = scope.ServiceProvider.GetRequiredService(handlerType);
            var interfaceType = typeof(IIntegrationEventHandler<>).MakeGenericType(eventType);
            var method = interfaceType.GetMethod(nameof(IIntegrationEventHandler<IIntegrationEvent>.HandleAsync))!;

            await (Task)method.Invoke(handler, [integrationEvent, cancellationToken])!;
        }
    }
}

