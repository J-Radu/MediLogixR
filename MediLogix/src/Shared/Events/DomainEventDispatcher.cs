using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace MediLogix.src.Shared.Events;


public class DomainEventDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public DomainEventDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    
    public async Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var handlerType = typeof(INotificationHandler<>).MakeGenericType(domainEvent.GetType());
        var handlers = _serviceProvider.GetServices(handlerType);

        foreach (var handler in handlers)
        {
            var handleMethod = handlerType.GetMethod(nameof(INotificationHandler<INotification>.Handle));
            if (handleMethod != null)
            {
                await (Task)handleMethod.Invoke(handler, new object[] { domainEvent, cancellationToken })!;
            }
        }
    }
}
