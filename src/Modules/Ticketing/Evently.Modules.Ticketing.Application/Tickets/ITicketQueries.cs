using Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;

namespace Evently.Modules.Ticketing.Application.Tickets;

public interface ITicketQueries
{
    Task<TicketViewModel?> GetTicketAsync(Guid id, Guid customerId, CancellationToken cancellationToken = default);
    Task<TicketViewModel?> GetTicketByCodeAsync(string code, Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TicketViewModel>> GetTicketsForOrderAsync(Guid orderId, Guid customerId, CancellationToken cancellationToken = default);
    Task<TicketViewModel?> GetAnyTicketAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TicketViewModel?> GetAnyTicketByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TicketViewModel>> GetAnyTicketsForOrderAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CustomerTicketViewModel>> GetCustomerTicketsAsync(Guid customerId, CancellationToken cancellationToken = default);
}
