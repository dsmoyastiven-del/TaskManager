using TaskManager.Domain.Common;

namespace TaskManager.Domain.Entities;

/// <summary>
/// Usuario del sistema. El constructor es privado: se crea a través del
/// factory method <see cref="Create"/>, que valida las reglas de negocio.
/// </summary>
public class User
{
    public Guid Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    // Constructor sin parámetros requerido por EF Core para materializar la entidad.
    private User()
    {
    }

    private User(Guid id, string username, string passwordHash, string role, DateTime createdAt)
    {
        Id = id;
        Username = username;
        PasswordHash = passwordHash;
        Role = role;
        CreatedAt = createdAt;
    }

    public static Result<User> Create(string username, string passwordHash, string role = "User")
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return Result<User>.Failure("El nombre de usuario es obligatorio.");
        }

        if (username.Trim().Length < 3)
        {
            return Result<User>.Failure("El nombre de usuario debe tener al menos 3 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            return Result<User>.Failure("El hash de la contraseña es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(role))
        {
            role = "User";
        }

        var user = new User(Guid.NewGuid(), username.Trim(), passwordHash, role.Trim(), DateTime.UtcNow);
        return Result<User>.Success(user);
    }
}
