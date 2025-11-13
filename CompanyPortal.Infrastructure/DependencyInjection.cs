using CompanyPortal.Domain.Interfaces.Services;
using CompanyPortal.Domain.Options;
using CompanyPortal.Infrastructure.Service;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CompanyPortal.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureDependencies(this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register Entity Services
        services.AddScoped<ITokenService, TokenService>();
        
        var secrets = services.BuildServiceProvider().GetRequiredService<IOptions<SecretOptions>>().Value;
        
        return services;
    }
}