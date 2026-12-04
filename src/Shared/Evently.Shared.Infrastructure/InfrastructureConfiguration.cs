using Evently.Shared.Application.Caching;
using Evently.Shared.Application.Clock;
using Evently.Shared.Application.EventBus;
using Evently.Shared.Infrastructure.Authentication;
using Evently.Shared.Infrastructure.Authorization;
using Evently.Shared.Infrastructure.Caching;
using Evently.Shared.Infrastructure.Clock;
using Evently.Shared.Infrastructure.EventBus;
using Evently.Shared.Infrastructure.Outbox;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using MongoDB.Driver.Core.Extensions.DiagnosticSources;
using Npgsql;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Quartz;
using StackExchange.Redis;

namespace Evently.Shared.Infrastructure;

public static class InfrastructureConfiguration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,
        string serviceName,
        string redisConnectionString)
    {
        services.AddAuthenticationInternal();

        services.AddAuthorizationInternal();

        services.TryAddSingleton<InsertOutboxMessagesInterceptor>();

        services.TryAddSingleton<IDateTimeProvider, DateTimeProvider>();

        // setting an Id for each instance, is useful for parallel testing when multiple quartz instances can spin up at the same time. The ids helps with recognizing each instance with
        // their jobs
        services.AddQuartz(configurator =>
        {
            var scheduler = Guid.NewGuid();
            configurator.ConfigureScheduler(options =>
            {
                options.InstanceId = $"default-id-{scheduler}";
                options.InstanceName = $"default-name-{scheduler}";
            });
        });

        services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);

        try
        {
            IConnectionMultiplexer connectionMultiplexer = ConnectionMultiplexer.Connect(redisConnectionString);
            services.TryAddSingleton(connectionMultiplexer);

            services.AddStackExchangeRedisCache(options =>
            {
                options.ConnectionMultiplexerFactory = () => Task.FromResult(connectionMultiplexer);
            });
        }
        catch
        {
            services.AddDistributedMemoryCache();
        }

        services.TryAddSingleton<ICacheService, CacheService>();

        services.TryAddScoped<IEventBus, EventBus.EventBus>();

        services
            .AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(serviceName))
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddEntityFrameworkCoreInstrumentation()
                    .AddRedisInstrumentation()
                    .AddNpgsql()
                    .AddSource("Wolverine");

                tracing.AddOtlpExporter();
            });

        return services;
    }

    // Opt-in: only hosts that run a module with a document-store read model need MongoDB
    public static IServiceCollection AddMongo(this IServiceCollection services, string mongoConnectionString)
    {
        var mongoClientSettings = MongoClientSettings.FromConnectionString(mongoConnectionString);

        mongoClientSettings.ClusterConfigurator = c => c.Subscribe(
            new DiagnosticsActivityEventSubscriber(
                new InstrumentationOptions
                {
                    CaptureCommandText = true
                }));

        // Factory registration so the container owns and disposes the client (MongoClient is IDisposable since 3.0).
        services.TryAddSingleton<IMongoClient>(_ => new MongoClient(mongoClientSettings));

        // Process-wide: store Guids as standard UUID binary subtype 4
        BsonSerializer.TryRegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

        services
            .AddOpenTelemetry()
            .WithTracing(tracing => tracing.AddSource("MongoDB.Driver.Core.Extensions.DiagnosticSources"));

        return services;
    }
}
