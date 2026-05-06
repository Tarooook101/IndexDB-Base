namespace IndexedDb.Blazor.Abstractions;

public interface IIndexedCacheCleaner
{
    Task CleanExpiredRecordsAsync(CancellationToken cancellationToken = default);
    Task ScheduleCleanupAsync(TimeSpan interval, CancellationToken cancellationToken = default);
}
