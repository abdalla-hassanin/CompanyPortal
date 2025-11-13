using Serilog;

namespace CompanyPortal.API.Extensions;

public static class ApplicationConfiguration
{

    public static async Task ConfigureServices(this WebApplicationBuilder builder)
    {
        var services= await builder.SetupConfiguration();
        
        builder.ConfigureLogging();
        services.AddCors(
            options =>
            {
                options.AddPolicy("AllowAll",
                    builder =>
                    {
                        builder.AllowAnyOrigin()
                            .AllowAnyMethod()
                            .AllowAnyHeader();
                    });
            });
        services.AddApiServices()
            .AddSecurityServices()
            .AddDataServices()
            .AddApplicationServices(builder.Configuration);
    }

    private static async Task<IServiceCollection> SetupConfiguration(
        this WebApplicationBuilder builder)
    {
        builder.Logging.ClearProviders();
        
        return await builder.Services.AddAppSettingsConfiguration(
            builder.Configuration);
    }

    private static void ConfigureLogging(
        this WebApplicationBuilder builder)
    {
        LoggingSetup.ConfigureLogging(builder);
        Log.Information("Starting application in {Environment}", 
            builder.Environment.EnvironmentName);
    }
}
