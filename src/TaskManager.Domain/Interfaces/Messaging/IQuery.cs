namespace TaskManager.Domain.Interfaces.Messaging;

/// <summary>
/// Marca una petición de solo lectura que devuelve <typeparamref name="TResponse"/>.
/// </summary>
public interface IQuery<TResponse>
{
}
