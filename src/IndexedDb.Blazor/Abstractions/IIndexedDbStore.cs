namespace IndexedDb.Blazor.Abstractions;

public interface IIndexedDbStore<T> where T : class
{
    // IDENTITY
    string StoreName { get; }

    // CRUD
    Task AddAsync(T item, TimeSpan? ttl = null, CancellationToken cancellationToken = default);
    Task PutAsync(T item, TimeSpan? ttl = null, CancellationToken cancellationToken = default);
    Task<T?> GetByKeyAsync<TKey>(TKey key, CancellationToken cancellationToken = default);
    Task DeleteAsync<TKey>(TKey key, CancellationToken cancellationToken = default);

    // QUERIES
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T>> GetAllByIndexAsync(string indexName, object value, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);

    // BULK
    Task AddBatchAsync(IEnumerable<T> items, TimeSpan? ttl = null, CancellationToken cancellationToken = default);
    Task ClearAsync(CancellationToken cancellationToken = default);
}
