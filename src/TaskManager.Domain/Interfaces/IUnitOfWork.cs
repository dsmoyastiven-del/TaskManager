namespace TaskManager.Domain.Interfaces;

/// <summary>

/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
