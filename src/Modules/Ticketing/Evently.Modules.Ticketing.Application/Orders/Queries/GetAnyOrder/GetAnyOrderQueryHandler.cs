using Evently.Modules.Ticketing.Application.Orders.ViewModels;
using Evently.Modules.Ticketing.Domain.Orders.Errors;
using Evently.Shared.Application.Messaging;
using Evently.Shared.Domain;

namespace Evently.Modules.Ticketing.Application.Orders.Queries.GetAnyOrder;

internal sealed class GetAnyOrderQueryHandler(IOrderQueries orderQueries)
    : IQueryHandler<GetAnyOrderQuery, GetOrderViewModel>
{
    public async Task<Result<GetOrderViewModel>> Handle(GetAnyOrderQuery request, CancellationToken cancellationToken = default)
    {
        GetOrderViewModel? result = await orderQueries.GetAnyOrderAsync(request.OrderId, cancellationToken);

        if (result is null)
        {
            return Result.Failure<GetOrderViewModel>(OrderErrors.NotFound(request.OrderId));
        }

        return result;
    }
}
