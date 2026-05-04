namespace IndexedDb.Blazor.Exceptions;

/// <summary>
/// Thrown when attempting to open a database that has not been registered
/// via <c>AddIndexedDb</c> in the service configuration.
/// </summary>
public sealed class DatabaseNotConfiguredException : IndexedDbException
{
    /// <summary>
    /// Initializes a new instance of <see cref="DatabaseNotConfiguredException"/>.
    /// </summary>
    /// <param name="databaseName">The name of the unconfigured database.</param>
    public DatabaseNotConfiguredException(string databaseName)
        : base(
            $"Database '{databaseName}' is not configured. " +
            $"Register it using AddIndexedDb() in your service configuration.",
            databaseName,
            storeName: null)
    {
    }
}
