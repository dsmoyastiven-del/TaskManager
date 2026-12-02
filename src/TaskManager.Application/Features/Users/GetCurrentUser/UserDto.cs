namespace TaskManager.Application.Features.Users.GetCurrentUser;

public sealed record UserDto(Guid Id, string Username, string Role);
