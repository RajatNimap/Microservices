using EventBus.Commands;
using EventBus.Events;
using EventBus.Queries;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Abstractions;

namespace EventBus;

public static class DependencyInjection
{
    public static IServiceCollection AddCqrsAndInMemoryEventBus(this IServiceCollection services)
    {
        services.AddSingleton<IEventBus, InMemoryEventBus>();
        services.AddScoped<ICommandDispatcher, CommandDispatcher>();
        services.AddScoped<IQueryDispatcher, QueryDispatcher>();

        return services;
    }
}

