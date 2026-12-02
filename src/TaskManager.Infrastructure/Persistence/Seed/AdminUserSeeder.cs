using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Infrastructure.Persistence.Seed;

/// <summary>
/// Crea el usuario "admin" en el primer arranque si todavía no existe.
/// </summary>
public static class AdminUserSeeder
{
    private const string AdminUsername = "admin";
    private const string AdminRole = "Admin";

    public static async Task SeedAsync(
        AppDbContext dbContext,
        IPasswordHasher passwordHasher,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        var adminExists = await dbContext.Users.AnyAsync(u => u.Username == AdminUsername, cancellationToken);
        if (adminExists)
        {
            return;
        }

        var adminPassword = configuration["AdminUser:Password"];
        if (string.IsNullOrWhiteSpace(adminPassword))
        {
            throw new InvalidOperationException(
                "No se encontró la configuración 'AdminUser:Password' necesaria para crear el usuario admin inicial.");
        }

        var passwordHash = passwordHasher.Hash(adminPassword);
        var adminResult = User.Create(AdminUsername, passwordHash, AdminRole);

        if (adminResult.IsFailure)
        {
            throw new InvalidOperationException($"No se pudo crear el usuario admin: {adminResult.Error}");
        }

        await dbContext.Users.AddAsync(adminResult.Value!, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
