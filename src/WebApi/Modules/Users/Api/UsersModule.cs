using System.Security.Claims;
using WebApi.Modules.Users.Application;
using WebApi.Modules.Users.Infrastructure;
using WebApi.Shared.Infrastructure.Modules;

namespace WebApi.Modules.Users.Api;

public sealed class UsersModule : IAppModule
{
    public IServiceCollection AddModule(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUsersService, UsersService>();
        return services;
    }

    public IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/users").WithTags("Users");

        group.MapPost("/register", async (RegisterUserRequest request, IUsersService usersService, CancellationToken ct) =>
        {
            try
            {
                var auth = await usersService.RegisterAsync(request, ct);
                return Results.Ok(auth);
            }
            catch (InvalidOperationException ex)
            {
                return Results.Conflict(new { message = ex.Message });
            }
        });

        group.MapPost("/login", async (LoginRequest request, IUsersService usersService, CancellationToken ct) =>
        {
            try
            {
                var auth = await usersService.LoginAsync(request, ct);
                return Results.Ok(auth);
            }
            catch (UnauthorizedAccessException)
            {
                return Results.Unauthorized();
            }
        });

        group.MapGet("/me", async (ClaimsPrincipal principal, IUsersService usersService, CancellationToken ct) =>
        {
            var userIdValue = principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? principal.FindFirstValue(ClaimTypes.Name) ?? principal.FindFirstValue("sub");
            if (!Guid.TryParse(userIdValue, out var userId))
            {
                return Results.Unauthorized();
            }

            var user = await usersService.GetCurrentUserAsync(userId, ct);
            return user is null ? Results.NotFound() : Results.Ok(user);
        }).RequireAuthorization();

        return endpoints;
    }
}
