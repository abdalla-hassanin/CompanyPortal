using System.Text.Json;
using Amazon;
using CompanyPortal.Domain.Options;
using Serilog;

namespace CompanyPortal.API.Extensions;

public static class AppSettingsSetup
{
    public static Task<IServiceCollection> AddAppSettingsConfiguration(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        // Register base options
        AddBaseOptions(services, configuration);


        return Task.FromResult(services);
    }

    private static void AddBaseOptions(IServiceCollection services, IConfiguration configuration)
    {

        services.AddOptions<SecretOptions>()
            .Bind(configuration.GetSection(SecretOptions.SectionName))
            .ValidateDataAnnotations();
    }

    private static async Task<SecretOptions> AddSecretOptions(
        IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
            var secrets = configuration.GetSection(SecretOptions.SectionName)
                .Get<SecretOptions>() ?? throw new InvalidOperationException("Failed to get development secrets");

            services.AddOptions<SecretOptions>()
                .Bind(configuration.GetSection(SecretOptions.SectionName))
                .ValidateDataAnnotations();

            return secrets;
        
    }

}