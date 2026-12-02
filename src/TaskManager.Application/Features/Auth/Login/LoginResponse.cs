namespace TaskManager.Application.Features.Auth.Login;

public sealed record LoginResponse(string Token, DateTime ExpiresAt, string Username, string Role);
