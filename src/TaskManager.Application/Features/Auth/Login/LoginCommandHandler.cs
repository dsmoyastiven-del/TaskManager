using TaskManager.Domain.Common;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application.Features.Auth.Login;

public sealed class LoginCommandHandler : ICommandHandler<LoginCommand, Result<LoginResponse>>
{
    private const string InvalidCredentialsError = "Credenciales inválidas.";

    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<Result<LoginResponse>> HandleAsync(LoginCommand command, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByUsernameAsync(command.Username, cancellationToken);

        // Mensaje de error genérico: no revelamos si el usuario existe o no.
        if (user is null || !_passwordHasher.Verify(command.Password, user.PasswordHash))
        {
            return Result<LoginResponse>.Failure(InvalidCredentialsError);
        }

        var (token, expiresAt) = _jwtTokenGenerator.Generate(user);

        var response = new LoginResponse(token, expiresAt, user.Username, user.Role);
        return Result<LoginResponse>.Success(response);
    }
}
