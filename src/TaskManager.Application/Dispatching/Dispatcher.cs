using Microsoft.Extensions.DependencyInjection;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application.Dispatching;

/// <summary>
/// Implementación propia de un dispatcher CQRS (sin MediatR). Resuelve el handler
/// correspondiente desde el contenedor de inyección de dependencias usando reflexión.
/// </summary>
public sealed class Dispatcher : IDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public Dispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Task<TResponse> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default)
    {
        var handlerType = typeof(ICommandHandler<,>).MakeGenericType(command.GetType(), typeof(TResponse));
        var handler = _serviceProvider.GetRequiredService(handlerType);
        var method = handlerType.GetMethod(nameof(ICommandHandler<ICommand<TResponse>, TResponse>.HandleAsync))!;

        return (Task<TResponse>)method.Invoke(handler, [command, cancellationToken])!;
    }

    public Task<TResponse> QueryAsync<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default)
    {
        var handlerType = typeof(IQueryHandler<,>).MakeGenericType(query.GetType(), typeof(TResponse));
        var handler = _serviceProvider.GetRequiredService(handlerType);
        var method = handlerType.GetMethod(nameof(IQueryHandler<IQuery<TResponse>, TResponse>.HandleAsync))!;

        return (Task<TResponse>)method.Invoke(handler, [query, cancellationToken])!;
    }
}
