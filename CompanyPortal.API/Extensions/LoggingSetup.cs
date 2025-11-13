using Serilog;

namespace CompanyPortal.API.Extensions;

public static class LoggingSetup
{
    public static void ConfigureLogging(
        WebApplicationBuilder builder)
    {
        var loggerConfiguration = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration);

        if (builder.Environment.IsDevelopment())
        {
            ConfigureDevelopmentLogging(loggerConfiguration);
        }
       
        builder.Host.UseSerilog(loggerConfiguration.CreateLogger());
    }

    private static void ConfigureDevelopmentLogging(LoggerConfiguration loggerConfiguration)
    {
        // Configure Seq or any other development logging
        Log.Information("Logging configured for Development environment using Seq");
    }
}
