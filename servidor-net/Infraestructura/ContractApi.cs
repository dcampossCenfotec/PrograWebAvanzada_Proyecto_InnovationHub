using System.Text.Json;
using System.Text.Json.Serialization;
using InnovationHub.ServidorNet.Controllers;
using InnovationHub.ServidorNet.Servicios;

namespace InnovationHub.ServidorNet.Infraestructura;

public static class ContractApi
{
    public const string CorsPolicy = "InnovationHubClient";

    public static IServiceCollection AddContractApi(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var origin = ClientOrigin.FromConfiguration(configuration);

        services.AddSingleton(origin);
        services.AddScoped<IHealthService, HealthService>();
        services.AddSingleton<IPasswordHasher, ScryptPasswordHasher>();
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<PasswordComparison>();
        services.AddSingleton<SessionTokenProtector>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<CurrentActor>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<IInitiativeQueriesService, InitiativeQueriesService>();
        services.AddScoped<IInitiativeWritesService, InitiativeWritesService>();
        services.AddScoped<IInitiativeRemovalService, InitiativeRemovalService>();

        services.AddScoped<RequestsService>();

        services.AddControllers(options =>
            options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
            .AddApplicationPart(typeof(HealthController).Assembly)
            .AddJsonOptions(options =>
                ConfigureJson(options.JsonSerializerOptions))
            .ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressMapClientErrors = true;
                options.InvalidModelStateResponseFactory =
                    ModelBindingErrors.Create;
            });

        services.ConfigureHttpJsonOptions(options =>
            ConfigureJson(options.SerializerOptions));

        services.AddCors(options =>
            options.AddPolicy(CorsPolicy, policy =>
                policy.WithOrigins(origin.Value)
                    .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                    .WithHeaders("Authorization", "Content-Type")
                    .WithExposedHeaders("X-Request-Id")));

        return services;
    }

    public static WebApplication UseContractApi(
        this WebApplication app)
    {
        app.Use(async (context, next) =>
        {
            context.TraceIdentifier = Guid.NewGuid().ToString("D");

            context.Response.Headers["X-Request-Id"] =
                context.TraceIdentifier;

            await next(context);
        });

        app.UseMiddleware<ContractErrorMiddleware>();
        app.UseRouting();
        app.UseMiddleware<OriginGuardMiddleware>();
        app.UseCors(CorsPolicy);
        app.UseMiddleware<JsonBodyMiddleware>();

        app.UseStatusCodePages(async status =>
        {
            var (code, body) =
                ApiErrors.ForStatus(
                    status.HttpContext.Response.StatusCode);

            await ApiErrors.WriteAsync(
                status.HttpContext,
                code,
                body);
        });

        return app;
    }

    private static void ConfigureJson(
        JsonSerializerOptions options)
    {
        options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.PropertyNameCaseInsensitive = false;
        options.DictionaryKeyPolicy = null;
        options.NumberHandling = JsonNumberHandling.Strict;
        options.UnmappedMemberHandling =
            JsonUnmappedMemberHandling.Disallow;
        options.DefaultIgnoreCondition = JsonIgnoreCondition.Never;

        options.Converters.Add(
            new ContractDateTimeOffsetConverter());

        options.Converters.Add(
            new ContractDateTimeConverter());
    }
}
