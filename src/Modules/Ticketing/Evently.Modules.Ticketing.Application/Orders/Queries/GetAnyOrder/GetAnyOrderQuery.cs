using Evently.Modules.Ticketing.Application.Orders.ViewModels;
using Evently.Shared.Application.Messaging;

namespace Evently.Modules.Ticketing.Application.Orders.Queries.GetAnyOrder;

// Unscoped by owner: admin endpoints (*:read-any) and internal handlers only.
public sealed record GetAnyOrderQuery(Guid OrderId) : IQuery<GetOrderViewModel>;
