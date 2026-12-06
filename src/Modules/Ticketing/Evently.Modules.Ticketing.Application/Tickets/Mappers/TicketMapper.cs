using Evently.Modules.Ticketing.Application.Tickets.Queries.ViewModels;
using Evently.Modules.Ticketing.Domain.Tickets;
using Riok.Mapperly.Abstractions;

namespace Evently.Modules.Ticketing.Application.Tickets.Mappers;

[Mapper]
public static partial class TicketMapper
{
    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    public static partial TicketViewModel ToViewModel(this Ticket ticket);
    public static partial IQueryable<TicketViewModel> ProjectToViewModel(this IQueryable<Ticket> tickets);
    
    [MapperRequiredMapping(RequiredMappingStrategy.Target)]
    [MapNestedProperties(nameof(CustomerTicketSource.Ticket))]
    private static partial CustomerTicketViewModel MapCustomerTicket(CustomerTicketSource source);
    public static partial IQueryable<CustomerTicketViewModel> ProjectToCustomerTicketViewModel(this IQueryable<CustomerTicketSource> source);
}
