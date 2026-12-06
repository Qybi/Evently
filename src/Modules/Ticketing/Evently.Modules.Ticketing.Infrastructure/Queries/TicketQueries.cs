using Evently.Modules.Ticketing.Application.Tickets.Mappers;
using Evently.Modules.Ticketing.Application.Tickets;
using Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;
using Evently.Modules.Ticketing.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Evently.Modules.Ticketing.Infrastructure.Queries;

internal sealed class TicketQueries(TicketingDbContext context) : ITicketQueries
{
    public async Task<TicketViewModel?> GetTicketAsync(Guid id, Guid customerId, CancellationToken cancellationToken = default)
    {
        return await context.Tickets
            .AsNoTracking()
            .Where(t => t.Id == id && t.CustomerId == customerId)
            .ProjectToViewModel()
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<TicketViewModel?> GetTicketByCodeAsync(string code, Guid customerId, CancellationToken cancellationToken = default)
    {
        return await context.Tickets
            .AsNoTracking()
            .Where(t => t.Code == code && t.CustomerId == customerId)
            .ProjectToViewModel()
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<TicketViewModel>> GetTicketsForOrderAsync(Guid orderId, Guid customerId, CancellationToken cancellationToken = default)
    {
        return await context.Tickets
            .AsNoTracking()
            .Where(t => t.OrderId == orderId && t.CustomerId == customerId)
            .ProjectToViewModel()
            .ToListAsync(cancellationToken);
    }

    public async Task<TicketViewModel?> GetAnyTicketAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Tickets
            .AsNoTracking()
            .Where(t => t.Id == id)
            .ProjectToViewModel()
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<TicketViewModel?> GetAnyTicketByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await context.Tickets
            .AsNoTracking()
            .Where(t => t.Code == code)
            .ProjectToViewModel()
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<TicketViewModel>> GetAnyTicketsForOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await context.Tickets
            .AsNoTracking()
            .Where(t => t.OrderId == orderId)
            .ProjectToViewModel()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<CustomerTicketViewModel>> GetCustomerTicketsAsync(Guid customerId, CancellationToken cancellationToken = default)
    {
        return await (
            from ticket in context.Tickets.AsNoTracking()
            join @event in context.Events.AsNoTracking() on ticket.EventId equals @event.Id
            join ticketType in context.TicketTypes.AsNoTracking() on ticket.TicketTypeId equals ticketType.Id
            where ticket.CustomerId == customerId
            orderby @event.StartsAtUtc
            select new CustomerTicketSource()
            {
                Ticket = ticket,
                Event = @event,
                TicketType = ticketType
            })
            .ProjectToCustomerTicketViewModel()
            .ToListAsync(cancellationToken);

    }
}
