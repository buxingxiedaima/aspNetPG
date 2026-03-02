namespace WebApi.Modules.Users.Application;

public sealed record RegisterUserRequest(string Email, string Password, string DisplayName);

public sealed record LoginRequest(string Email, string Password);

public sealed record AuthResponse(string AccessToken, DateTime ExpiresAt);

public sealed record CurrentUserResponse(Guid Id, string Email, string DisplayName, DateTime CreatedAt);
