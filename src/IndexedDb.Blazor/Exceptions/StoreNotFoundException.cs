namespace IndexedDb.Blazor.Exceptions;

/// <summary>
/// Thrown when attempting to access an object store that does not exist
/// in the configured database schema.
/// </summary>
public sealed class StoreNotFoundException : IndexedDbException
{
    /// <summary>
    /// Initializes a new instance of <see cref="StoreNotFoundException"/>.
    /// </summary>
    /// <param name="databaseName">The database name.</param>
    /// <param name="storeName">The name of the missing store.</param>
    public StoreNotFoundException(string databaseName, string storeName)
        : base(
            $"Store '{storeName}' was not found in database '{databaseName}'. " +
            $"Ensure it is configured in the database schema.",
            databaseName,
            storeName)
    {
    }
}
