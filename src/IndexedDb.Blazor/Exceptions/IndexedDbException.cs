namespace IndexedDb.Blazor.Exceptions;

/// <summary>
/// Base exception for all IndexedDB-related errors.
/// </summary>
public class IndexedDbException : Exception
{

    public string? DatabaseName { get; }

 
    public string? StoreName { get; }

    
    public IndexedDbException(string message)
        : base(message)
    {
    }


    public IndexedDbException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    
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
