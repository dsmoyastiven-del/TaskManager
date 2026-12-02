using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application.Features.Users.GetCurrentUser;

/// <summary>
/// Query de ejemplo del lado de lectura: obtiene los datos del usuario autenticado
/// a partir del username (tomado del token JWT), sin producir ningún efecto.
/// </summary>
public sealed record GetCurrentUserQuery(string Username) : IQuery<UserDto>;
