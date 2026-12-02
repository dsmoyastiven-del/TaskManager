namespace TaskManager.Domain.Interfaces.Messaging;

/// <summary>
/// Maneja un <see cref="ICommand{TResponse}"/> y produce su respuesta.
/// </summary>
public interface ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    Task<TResponse> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}
