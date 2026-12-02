namespace TaskManager.Domain.Interfaces.Messaging;

/// <summary>
/// Punto único de entrada para enviar comandos y queries a sus handlers correspondientes.
/// Lo usan los controllers en vez de depender de los handlers directamente.
/// </summary>
public interface IDispatcher
{
    Task<TResponse> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default);

    Task<TResponse> QueryAsync<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default);
}
