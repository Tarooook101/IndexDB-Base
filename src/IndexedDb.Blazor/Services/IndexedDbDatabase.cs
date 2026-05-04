using Microsoft.Extensions.Logging;
using IndexedDb.Blazor.Abstractions;
using IndexedDb.Blazor.Configuration;
using IndexedDb.Blazor.Exceptions;
using IndexedDb.Blazor.Internal;

namespace IndexedDb.Blazor.Services;

/// <summary>
/// Represents an open IndexedDB database connection and
/// provides typed accessors to its configured object stores.
/// </summary>
internal sealed class IndexedDbDatabase : IIndexedDbDatabase
{
    private readonly DatabaseSchema _schema;
    private readonly JsInteropService _interop;
    private readonly ILoggerFactory _loggerFactory;
    private bool _disposed;

    /// <inheritdoc />
    public string DatabaseName => _schema.Name;

    public IndexedDbDatabase(DatabaseSchema schema, JsInteropService interop, ILoggerFactory loggerFactory)
    {
        _schema = schema ?? throw new ArgumentNullException(nameof(schema));
        _interop = interop ?? throw new ArgumentNullException(nameof(interop));
        _loggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
    }

    /// <inheritdoc />
    public IIndexedDbStore<T> Store<T>(string storeName) where T : class
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentException.ThrowIfNullOrWhiteSpace(storeName);

        // Validate the store exists in the schema
        var storeSchema = _schema.Stores.FirstOrDefault(
            s => string.Equals(s.Name, storeName, StringComparison.OrdinalIgnoreCase));

        if (storeSchema is null)
        {
            throw new StoreNotFoundException(DatabaseName, storeName);
        }

        var logger = _loggerFactory.CreateLogger<IndexedDbStore<T>>();
        return new IndexedDbStore<T>(DatabaseName, storeName, _interop, logger);
    }

    /// <inheritdoc />
    public async Task CloseAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        await _interop.CloseDatabaseAsync(DatabaseName, cancellationToken);
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;

        try
        {
            await _interop.CloseDatabaseAsync(DatabaseName);
        }
        catch (Exception)
        {
            // Best-effort close during disposal; errors are non-critical.
        }
    }
}
