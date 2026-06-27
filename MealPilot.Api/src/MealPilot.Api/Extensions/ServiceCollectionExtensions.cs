using MealPilot.Api.Configuration;
using MealPilot.Api.Services.Commerce;
using MealPilot.Api.Services.Dify;
using MealPilot.Api.Services.Interfaces;
using MealPilot.Api.Services.Swiggy.Auth;
using MealPilot.Api.Services.Swiggy.Mcp;
using Microsoft.Extensions.Options;

namespace MealPilot.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public const string CorsPolicyName = "MealPilotCors";

    public static IServiceCollection AddMealPilotServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMealPilotConfiguration(configuration);
        services.AddMealPilotCors(configuration);
        services.AddMealPilotHttpClients();
        services.AddMealPilotDomainServices();
        services.AddMealPilotApiDocumentation();

        return services;
    }

    private static IServiceCollection AddMealPilotConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<CorsSettings>(configuration.GetSection(CorsSettings.SectionName));
        services.Configure<DifySettings>(configuration.GetSection(DifySettings.SectionName));
        services.Configure<CommerceSettings>(configuration.GetSection(CommerceSettings.SectionName));
        services.Configure<SwiggyMcpSettings>(configuration.GetSection(SwiggyMcpSettings.SectionName));
        services.Configure<ApplicationSettings>(configuration.GetSection(ApplicationSettings.SectionName));

        return services;
    }

    private static IServiceCollection AddMealPilotCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var corsSettings = configuration
            .GetSection(CorsSettings.SectionName)
            .Get<CorsSettings>() ?? new CorsSettings();

        services.AddCors(options =>
        {
            options.AddPolicy(CorsPolicyName, policy =>
            {
                policy.WithOrigins(corsSettings.AllowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        return services;
    }

    private static IServiceCollection AddMealPilotHttpClients(
        this IServiceCollection services)
    {
        services.AddHttpClient(DifyService.HttpClientName, (serviceProvider, client) =>
        {
            var applicationSettings = serviceProvider
                .GetRequiredService<IOptions<ApplicationSettings>>()
                .Value;

            client.Timeout = TimeSpan.FromSeconds(applicationSettings.ExternalRequestTimeoutSeconds);
        });

        services.AddHttpClient(SwiggyMcpClient.HttpClientName, (serviceProvider, client) =>
        {
            var applicationSettings = serviceProvider
                .GetRequiredService<IOptions<ApplicationSettings>>()
                .Value;
            var swiggySettings = serviceProvider
                .GetRequiredService<IOptions<SwiggyMcpSettings>>()
                .Value;

            client.Timeout = TimeSpan.FromSeconds(applicationSettings.ExternalRequestTimeoutSeconds);

            if (!string.IsNullOrWhiteSpace(swiggySettings.BaseUrl))
            {
                client.BaseAddress = new Uri(swiggySettings.BaseUrl);
            }
        });

        services.AddScoped<IDifyService, DifyService>();
        services.AddScoped<ISwiggyAuthService, SwiggyAuthService>();
        services.AddScoped<ISwiggyMcpClient, SwiggyMcpClient>();

        return services;
    }

    private static IServiceCollection AddMealPilotDomainServices(
        this IServiceCollection services)
    {
        services.AddScoped<ICommerceGateway, CommerceGateway>();
        services.AddScoped<IInstamartService, InstamartService>();
        services.AddScoped<IFoodService, FoodService>();
        services.AddScoped<IDineoutService, DineoutService>();

        return services;
    }

    private static IServiceCollection AddMealPilotApiDocumentation(
        this IServiceCollection services)
    {
        services.AddControllers();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new()
            {
                Title = "MealPilot API",
                Version = "v1",
                Description = "Proxy API for MealPilot Angular frontend."
            });
        });

        return services;
    }
}
