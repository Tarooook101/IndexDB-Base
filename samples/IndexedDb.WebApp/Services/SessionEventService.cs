using Microsoft.Extensions.DependencyInjection;
using IndexedDb.Blazor.Abstractions;
using IndexedDb.WebApp.Models;

namespace IndexedDb.WebApp.Services;

public sealed class SessionEventService
{
    private readonly IIndexedDbStore<SessionEvent> _store;

    public SessionEventService([FromKeyedServices("SessionEventsDb")] IIndexedDbStore<SessionEvent> store)
    {
        _store = store;
    }

    public async Task<IReadOnlyList<SessionEvent>> GetAllAsync()
    {
        return await _store.GetAllAsync();
    }

    public async Task AddAsync(string action, string details)
    {
        await _store.AddAsync(new SessionEvent { Action = action, Details = details });
    }

    public async Task ClearAllAsync()
    {
        await _store.ClearAsync();
    }
}
