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
}
