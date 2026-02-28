namespace WebApi.Shared.Infrastructure.Modules;

public interface IAppModule
{
    IServiceCollection AddModule(IServiceCollection services, IConfiguration configuration);
    IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints);
}
