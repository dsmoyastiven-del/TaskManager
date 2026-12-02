namespace TaskManager.Infrastructure.Security;

/// <summary>
/// Opciones de configuración de JWT, enlazadas desde la sección "Jwt" de appsettings.json.
/// </summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;
}
