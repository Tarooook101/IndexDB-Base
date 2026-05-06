namespace IndexedDb.Blazor.Abstractions;

public interface IEventSourcingHandler
{
    Task SyncFromBackendAsync(CancellationToken cancellationToken = default);
    Task PushLocalEventsAsync(CancellationToken cancellationToken = default);
    Task HandleIncomingEventAsync(object incomingEvent, CancellationToken cancellationToken = default);
}
