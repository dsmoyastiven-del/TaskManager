namespace TaskManager.Domain.Interfaces;

/// <summary>
/// Hash y verificación de contraseñas. La implementación concreta (BCrypt) vive en Infrastructure.
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string passwordHash);
}
