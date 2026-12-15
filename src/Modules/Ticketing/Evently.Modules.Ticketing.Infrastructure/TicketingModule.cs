using Evently.Modules.Ticketing.Application.Abstractions.Authentication;
using Evently.Modules.Ticketing.Application.Abstractions.Data;
using Evently.Modules.Ticketing.Application.Abstractions.Payments;
using Evently.Modules.Ticketing.Application.Carts;
using Evently.Modules.Ticketing.Application.Customers;
using Evently.Modules.Ticketing.Application.Events;
using Evently.Modules.Ticketing.Application.Orders;
using Evently.Modules.Ticketing.Application.Payments;
using Evently.Modules.Ticketing.Application.Tickets;
using Evently.Modules.Ticketing.Application.TicketTypes;
using Evently.Modules.Ticketing.Infrastructure.Authentication;
using Evently.Modules.Ticketing.Infrastructure.Authorization;
using Evently.Modules.Ticketing.Infrastructure.Database;
using Evently.Modules.Ticketing.Infrastructure.Events;
using Evently.Modules.Ticketing.Infrastructure.Inbox;
using Evently.Modules.Ticketing.Infrastructure.Outbox;
using Evently.Modules.Ticketing.Infrastructure.Payments;
using Evently.Modules.Ticketing.Infrastructure.Queries;
using Evently.Modules.Ticketing.Infrastructure.Repositories;
using Evently.Modules.Ticketing.Infrastructure.Tickets;
using Evently.Shared.Application.Authorization;
using Evently.Shared.Application.EventBus;
using Evently.Shared.Application.Messaging;
using Evently.Shared.Infrastructure.Outbox;
using Evently.Shared.Presentation.Endpoints;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Quartz;
using Wolverine;

namespace Evently.Modules.Ticketing.Infrastructure;

public static class TicketingModule
{
    public static IServiceCollection AddTicketingModule(
    this IServiceCollection services,
    IConfiguration configuration)
    {
        services.AddDomainEventHandlers();

        services.AddIntegrationEventHandlers();

        services.AddInfrastructure(configuration);

        services.AddEndpoints(Presentation.AssemblyReference.Assembly);

        return services;
    }

    public static void ConfigureWolverine(WolverineOptions options)
    {
        options.Discovery.IncludeType<UserRegisteredIntegrationEventConsumer>();
        options.Discovery.IncludeType<UserProfileUpdatedIntegrationEventConsumer>();
        options.Discovery.IncludeType<EventPublishedIntegrationEventConsumer>();
        options.Discovery.IncludeType<TicketTypePriceChangedIntegrationEventConsumer>();
        options.Discovery.IncludeType<EventCancellationStartedIntegrationEventConsumer>();
    }

#pragma warning disable S1172
#pragma warning disable IDE0060
    private static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
#pragma warning restore S1172
#pragma warning restore IDE0060
    {
        // Singleton options let Wolverine's generated handler code build the DbContext itself.
        // With scoped options (a lambda) it would need service location, which Wolverine 6 forbids by default
        services.AddDbContext<TicketingDbContext>((sp, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Ticketing))
                .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>())
                .UseSnakeCaseNamingConvention(),
            optionsLifetime: ServiceLifetime.Singleton);


        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<ITicketTypeRepository, TicketTypeRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();

        services.AddScoped<ICustomerQueries, CustomerQueries>();
        services.AddScoped<ITicketQueries, TicketQueries>();
        services.AddScoped<IOrderQueries, OrderQueries>();

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<TicketingDbContext>());

        services.AddSingleton<CartService>();
        services.AddSingleton<IPaymentService, PaymentService>();

        services.AddScoped<ICustomerContext, CustomerContext>();

        services.AddScoped<IPermissionService, PermissionService>();

        services.Configure<OutboxOptions>(configuration.GetSection("Ticketing:Outbox"));
        services.AddQuartz(quartz => quartz.AddProcessOutboxJob());

        services.Configure<InboxOptions>(configuration.GetSection("Ticketing:Inbox"));
        services.AddQuartz(quartz => quartz.AddProcessInboxJob());
    }

    private static void AddDomainEventHandlers(this IServiceCollection services)
    {
        Type[] domainEventHandlers = Application.AssemblyReference.Assembly
            .GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IDomainEventHandler)))
            .ToArray();

        foreach (Type domainEventHandler in domainEventHandlers)
        {
            services.TryAddScoped(domainEventHandler);

            Type domainEvent = domainEventHandler
                .GetInterfaces()
                .Single(i => i.IsGenericType)
                .GetGenericArguments()
                .Single();

            Type closedIdempotentHandler = typeof(IdempotentDomainEventHandler<>).MakeGenericType(domainEvent);

            services.Decorate(domainEventHandler, closedIdempotentHandler);
        }
    }

    private static void AddIntegrationEventHandlers(this IServiceCollection services)
    {
        // get all integration event handlers that implement the IIntegration event handlers in the presentation assembly
        Type[] integrationEventHandlers = Presentation.AssemblyReference.Assembly
            .GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IIntegrationEventHandler)))
            .ToArray();

        foreach (Type integrationEventHandler in integrationEventHandlers)
        {
            // try register the concrete integration event handler as scoped
            services.TryAddScoped(integrationEventHandler);
            
            Type integrationEvent = integrationEventHandler
                // get all interfaces which the integrationEventHandler implements ([IIntegrationEventHandler<T>, IntegrationEventHandler])
                .GetInterfaces()
                // get the generic interface -> IIntegrationEventHandler<T>
                .Single(i => i.IsGenericType)
                // get all generic arguments
                .GetGenericArguments()
                // get the first (exactly one) one which is the concrete TIntegrationEvent
                .Single();

            // The whole target was to build the type of IdempotentIntegrationEventHandler<concreteTypeIntegrationEvent>.
            // it is done this way since we know only at runtime the concretes types in the loop occurrence
            Type closedIdempotentHandler = typeof(IdempotentIntegrationEventHandler<>).MakeGenericType(integrationEvent);

            // decorate the previously registered integrationEventHandler with the new logic that overrides it
            services.Decorate(integrationEventHandler, closedIdempotentHandler);
        }
    }
}
