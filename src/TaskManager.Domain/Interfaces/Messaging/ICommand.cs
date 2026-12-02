namespace TaskManager.Domain.Interfaces.Messaging;

/// <summary>
/// Marca una petición que produce un efecto (escritura) y devuelve <typeparamref name="TResponse"/>.
/// </summary>
public interface ICommand<TResponse>
{
}
