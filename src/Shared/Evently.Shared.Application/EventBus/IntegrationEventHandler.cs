namespace Evently.Shared.Application.EventBus;

public abstract class IntegrationEventHandler<TIntegrationEvent> : IIntegrationEventHandler<TIntegrationEvent> where TIntegrationEvent : IIntegrationEvent
{
    public abstract Task Handle(TIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);

    // this gets overridden by the idempotent logic?
    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) => Handle((TIntegrationEvent)integrationEvent, cancellationToken);
}
