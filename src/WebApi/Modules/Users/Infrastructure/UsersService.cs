using Microsoft.EntityFrameworkCore;
using WebApi.Modules.Users.Application;
using WebApi.Modules.Users.Domain;
using WebApi.Shared.Infrastructure.Auth;
using WebApi.Shared.Infrastructure.Persistence;

namespace WebApi.Modules.Users.Infrastructure;

public interface IUsersService
{
    Task<AuthResponse> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<CurrentUserResponse?> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken);
}

public sealed class UsersService(AppDbContext dbContext, ITokenService tokenService, IConfiguration configuration) : IUsersService
{
    private readonly int _tokenExpirationMinutes = configuration.GetValue<int>("Jwt:ExpirationMinutes", 60);

    public async Task<AuthResponse> RegisterAsync(RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var exists = await dbContext.Users.AnyAsync(x => x.Email == email, cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException("Email has already been registered.");
        }

        var user = new User
        {
            Email = email,
            DisplayName = request.DisplayName.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        var token = tokenService.Generate(user);
        return new AuthResponse(token, DateTime.UtcNow.AddMinutes(_tokenExpirationMinutes));
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await dbContext.Users.SingleOrDefaultAsync(x => x.Email == email, cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        var valid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        if (!valid)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var token = tokenService.Generate(user);
        return new AuthResponse(token, DateTime.UtcNow.AddMinutes(_tokenExpirationMinutes));
    }

    public async Task<CurrentUserResponse?> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await dbContext.Users
            .Where(x => x.Id == userId)
            .Select(x => new CurrentUserResponse(x.Id, x.Email, x.DisplayName, x.CreatedAt))
            .SingleOrDefaultAsync(cancellationToken);
    }
}
