namespace IndexedDb.Blazor.Abstractions;

/// <summary>
/// Represents an open IndexedDB database and provides access to its object stores.
/// </summary>
public interface IIndexedDbDatabase : IAsyncDisposable
{
    /// <summary>
    /// Gets the name of this database.
    /// </summary>
    string DatabaseName { get; }

    /// <summary>
    /// Gets a typed store accessor for the specified object store.
    /// </summary>
    /// <typeparam name="T">The CLR type of the records in the store.</typeparam>
    /// <param name="storeName">The object store name as configured in the schema.</param>
    /// <returns>An <see cref="IIndexedDbStore{T}"/> for performing CRUD operations.</returns>
    IIndexedDbStore<T> Store<T>(string storeName) where T : class;

    /// <summary>
    /// Closes the database connection.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    Task CloseAsync(CancellationToken cancellationToken = default);
}
