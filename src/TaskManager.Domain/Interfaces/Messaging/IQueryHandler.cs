namespace TaskManager.Domain.Interfaces.Messaging;

/// <summary>
/// Maneja un <see cref="IQuery{TResponse}"/> y produce su respuesta.
/// </summary>
public interface IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    Task<TResponse> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
}
