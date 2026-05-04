namespace IndexedDb.Blazor.Exceptions;

/// <summary>
/// Base exception for all IndexedDB-related errors.
/// </summary>
public class IndexedDbException : Exception
{
    /// <summary>
    /// Gets the name of the database associated with this error, if applicable.
    /// </summary>
    public string? DatabaseName { get; }

    /// <summary>
    /// Gets the name of the object store associated with this error, if applicable.
    /// </summary>
    public string? StoreName { get; }

    /// <summary>
    /// Initializes a new instance of <see cref="IndexedDbException"/>.
    /// </summary>
    /// <param name="message">The error message.</param>
    public IndexedDbException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="IndexedDbException"/> with an inner exception.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public IndexedDbException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="IndexedDbException"/> with database and store context.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="databaseName">The database name, if applicable.</param>
    /// <param name="storeName">The store name, if applicable.</param>
    /// <param name="innerException">The inner exception, if any.</param>
    public IndexedDbException(
        string message,
        string? databaseName,
        string? storeName,
        Exception? innerException = null)
        : base(message, innerException)
    {
        DatabaseName = databaseName;
        StoreName = storeName;
    }
}
