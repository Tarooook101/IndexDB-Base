namespace IndexedDb.Blazor.Abstractions;

/// <summary>
/// Factory for opening and managing IndexedDB databases.
/// Inject this interface to begin working with IndexedDB.
/// </summary>
public interface IIndexedDbFactory
{
    /// <summary>
    /// Opens (or creates) the specified database using the schema
    /// registered via <c>AddIndexedDb</c>.
    /// </summary>
    /// <param name="databaseName">
    /// The database name as registered in <see cref="Configuration.IndexedDbOptions"/>.
    /// </param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>An <see cref="IIndexedDbDatabase"/> representing the open database.</returns>
    Task<IIndexedDbDatabase> OpenAsync(string databaseName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an entire IndexedDB database and all of its data.
    /// </summary>
    /// <param name="databaseName">The name of the database to delete.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    Task DeleteDatabaseAsync(string databaseName, CancellationToken cancellationToken = default);
}
