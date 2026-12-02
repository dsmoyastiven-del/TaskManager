using TaskManager.Domain.Common;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application.Features.Auth.Login;

/// <summary>
/// Login es un Command (no una Query) porque tiene un efecto: genera y devuelve un token.
/// </summary>
public sealed record LoginCommand(string Username, string Password) : ICommand<Result<LoginResponse>>;
