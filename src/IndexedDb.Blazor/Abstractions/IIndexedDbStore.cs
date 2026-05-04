namespace IndexedDb.Blazor.Abstractions;

/// <summary>
/// Provides type-safe CRUD operations for a single IndexedDB object store.
/// </summary>
/// <typeparam name="T">The CLR type of the records in this store.</typeparam>
public interface IIndexedDbStore<T> where T : class
{
    /// <summary>
    /// Gets the name of the object store.
    /// </summary>
    string StoreName { get; }

    /// <summary>
    /// Adds a new record to the store.
    /// </summary>
    /// <param name="item">The record to add.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    Task AddAsync(T item, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds or updates a record in the store (upsert).
    /// If a record with the same key exists, it is replaced.
    /// </summary>
    /// <param name="item">The record to add or update.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    Task PutAsync(T item, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a single record by its primary key.
    /// </summary>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <param name="key">The primary key value.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>The record, or <c>null</c> if not found.</returns>
    Task<T?> GetByKeyAsync<TKey>(TKey key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all records from the store.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A read-only list of all records.</returns>
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a record by its primary key.
    /// </summary>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <param name="key">The primary key value of the record to delete.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    Task DeleteAsync<TKey>(TKey key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes all records from the store.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    Task ClearAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the total number of records in the store.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>The record count.</returns>
    Task<int> CountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all records matching a value on a named index.
    /// </summary>
    /// <param name="indexName">The name of the index to query.</param>
    /// <param name="value">The value to match against the index.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A read-only list of matching records.</returns>
    Task<IReadOnlyList<T>> GetAllByIndexAsync(string indexName, object value, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds multiple records to the store in a single transaction.
    /// </summary>
    /// <param name="items">The records to add.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    Task AddBatchAsync(IEnumerable<T> items, CancellationToken cancellationToken = default);
}
