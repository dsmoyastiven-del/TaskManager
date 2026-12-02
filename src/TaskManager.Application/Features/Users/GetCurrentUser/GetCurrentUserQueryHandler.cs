using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application.Features.Users.GetCurrentUser;

public sealed class GetCurrentUserQueryHandler : IQueryHandler<GetCurrentUserQuery, UserDto>
{
    private readonly IUserRepository _userRepository;

    public GetCurrentUserQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDto> HandleAsync(GetCurrentUserQuery query, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByUsernameAsync(query.Username, cancellationToken);

        if (user is null)
        {
            throw new KeyNotFoundException($"No se encontró el usuario '{query.Username}'.");
        }

        return new UserDto(user.Id, user.Username, user.Role);
    }
}
