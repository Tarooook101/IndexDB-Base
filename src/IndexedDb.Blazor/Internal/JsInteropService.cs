using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using IndexedDb.Blazor.Exceptions;

namespace IndexedDb.Blazor.Internal;

/// <summary>
/// Internal service that manages the JavaScript module lifecycle and
/// wraps all IndexedDB JS interop calls with error handling and logging.
/// </summary>
internal sealed class JsInteropService : IAsyncDisposable
{
    private readonly IJSRuntime _jsRuntime;
    private readonly ILogger<JsInteropService> _logger;
    private readonly SemaphoreSlim _moduleLock = new(1, 1);

    private IJSObjectReference? _module;
    private bool _disposed;

    private const string ModulePath = "./_content/IndexedDb.Blazor/indexedDb.js";

    public JsInteropService(IJSRuntime jsRuntime, ILogger<JsInteropService> logger)
    {
        _jsRuntime = jsRuntime ?? throw new ArgumentNullException(nameof(jsRuntime));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Lazily imports the JavaScript module, ensuring thread-safe initialization.
    /// </summary>
    private async ValueTask<IJSObjectReference> GetModuleAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_module is not null)
        {
            return _module;
        }

        await _moduleLock.WaitAsync(cancellationToken);
        try
        {
            _module ??= await _jsRuntime.InvokeAsync<IJSObjectReference>(
                "import", cancellationToken, ModulePath);

            _logger.LogDebug("IndexedDB JS module loaded successfully");
            return _module;
        }
        catch (JSException ex)
        {
            _logger.LogError(ex, "Failed to load IndexedDB JS module from '{ModulePath}'", ModulePath);
            throw new IndexedDbException(
                $"Failed to load the IndexedDB JavaScript module. Ensure the library's static assets are served correctly.",
                databaseName: null, storeName: null, innerException: ex);
        }
        finally
        {
            _moduleLock.Release();
        }
    }

    // ─── Database Operations ────────────────────────────────────────────

    internal async Task OpenDatabaseAsync(string name, int version, string storesJson, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            await module.InvokeVoidAsync("openDatabase", ct, name, version, storesJson);
            _logger.LogInformation("Opened IndexedDB database '{DatabaseName}' (v{Version})", name, version);
        }
        catch (JSException ex)
        {
            _logger.LogError(ex, "Failed to open IndexedDB database '{DatabaseName}'", name);
            throw new IndexedDbException($"Failed to open database '{name}'.", name, null, ex);
        }
    }

    internal async Task CloseDatabaseAsync(string dbName, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            await module.InvokeVoidAsync("closeDatabase", ct, dbName);
            _logger.LogInformation("Closed IndexedDB database '{DatabaseName}'", dbName);
        }
        catch (JSException ex)
        {
            _logger.LogError(ex, "Failed to close IndexedDB database '{DatabaseName}'", dbName);
            throw new IndexedDbException($"Failed to close database '{dbName}'.", dbName, null, ex);
        }
    }

    internal async Task DeleteDatabaseAsync(string dbName, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            await module.InvokeVoidAsync("deleteDatabase", ct, dbName);
            _logger.LogInformation("Deleted IndexedDB database '{DatabaseName}'", dbName);
        }
        catch (JSException ex)
        {
            _logger.LogError(ex, "Failed to delete IndexedDB database '{DatabaseName}'", dbName);
            throw new IndexedDbException($"Failed to delete database '{dbName}'.", dbName, null, ex);
        }
    }

    // ─── Store CRUD Operations ──────────────────────────────────────────

    internal async Task AddRecordAsync(string dbName, string storeName, string dataJson, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            await module.InvokeVoidAsync("addRecord", ct, dbName, storeName, dataJson);
            _logger.LogDebug("Added record to '{StoreName}' in '{DatabaseName}'", storeName, dbName);
        }
        catch (JSException ex)
        {
            _logger.LogError(ex, "Failed to add record to '{StoreName}' in '{DatabaseName}'", storeName, dbName);
            throw new IndexedDbException($"Failed to add record to store '{storeName}'.", dbName, storeName, ex);
        }
    }

    internal async Task PutRecordAsync(string dbName, string storeName, string dataJson, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            await module.InvokeVoidAsync("putRecord", ct, dbName, storeName, dataJson);
            _logger.LogDebug("Put (upserted) record in '{StoreName}' in '{DatabaseName}'", storeName, dbName);
        }
        catch (JSException ex)
        {
            _logger.LogError(ex, "Failed to put record in '{StoreName}' in '{DatabaseName}'", storeName, dbName);
            throw new IndexedDbException($"Failed to put record in store '{storeName}'.", dbName, storeName, ex);
        }
    }

    internal async Task<string?> GetRecordAsync(string dbName, string storeName, object key, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            var result = await module.InvokeAsync<string?>("getRecord", ct, dbName, storeName, key);
            _logger.LogDebug("Retrieved record from '{StoreName}' in '{DatabaseName}'", storeName, dbName);
            return result;
        }
        catch (JSException ex)
        {
            _logger.LogError(ex, "Failed to get record from '{StoreName}' in '{DatabaseName}'", storeName, dbName);
            throw new IndexedDbException($"Failed to get record from store '{storeName}'.", dbName, storeName, ex);
        }
    }

    internal async Task<string> GetAllRecordsAsync(string dbName, string storeName, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            var result = await module.InvokeAsync<string>("getAllRecords", ct, dbName, storeName);
            _logger.LogDebug("Retrieved all records from '{StoreName}' in '{DatabaseName}'", storeName, dbName);
            return result;
        }
        catch (JSException ex)
        {
            _logger.LogError(ex, "Failed to get all records from '{StoreName}' in '{DatabaseName}'", storeName, dbName);
            throw new IndexedDbException($"Failed to get all records from store '{storeName}'.", dbName, storeName, ex);
        }
    }

    internal async Task DeleteRecordAsync(string dbName, string storeName, object key, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            await module.InvokeVoidAsync("deleteRecord", ct, dbName, storeName, key);
            _logger.LogDebug("Deleted record from '{StoreName}' in '{DatabaseName}'", storeName, dbName);
        }
        catch (JSException ex)
        {
            _logger.LogError(ex, "Failed to delete record from '{StoreName}' in '{DatabaseName}'", storeName, dbName);
            throw new IndexedDbException($"Failed to delete record from store '{storeName}'.", dbName, storeName, ex);
        }
    }

    internal async Task ClearStoreAsync(string dbName, string storeName, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            await module.InvokeVoidAsync("clearStore", ct, dbName, storeName);
            _logger.LogDebug("Cleared store '{StoreName}' in '{DatabaseName}'", storeName, dbName);
        }
        catch (JSException ex)
        {
            _logger.LogError(ex, "Failed to clear store '{StoreName}' in '{DatabaseName}'", storeName, dbName);
            throw new IndexedDbException($"Failed to clear store '{storeName}'.", dbName, storeName, ex);
        }
    }

    internal async Task<int> CountRecordsAsync(string dbName, string storeName, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            var count = await module.InvokeAsync<int>("countRecords", ct, dbName, storeName);
            _logger.LogDebug("Counted {Count} records in '{StoreName}' in '{DatabaseName}'", count, storeName, dbName);
            return count;
        }
        catch (JSException ex)
        {
            _logger.LogError(ex, "Failed to count records in '{StoreName}' in '{DatabaseName}'", storeName, dbName);
            throw new IndexedDbException($"Failed to count records in store '{storeName}'.", dbName, storeName, ex);
        }
    }

    internal async Task<string> GetAllByIndexAsync(
        string dbName, string storeName, string indexName, object value, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            var result = await module.InvokeAsync<string>("getAllByIndex", ct, dbName, storeName, indexName, value);
            _logger.LogDebug(
                "Retrieved records by index '{IndexName}' from '{StoreName}' in '{DatabaseName}'",
                indexName, storeName, dbName);
            return result;
        }
        catch (JSException ex)
        {
            _logger.LogError(
                ex, "Failed to query index '{IndexName}' on '{StoreName}' in '{DatabaseName}'",
                indexName, storeName, dbName);
            throw new IndexedDbException(
                $"Failed to query index '{indexName}' on store '{storeName}'.", dbName, storeName, ex);
        }
    }

    internal async Task AddBatchRecordsAsync(string dbName, string storeName, string dataArrayJson, CancellationToken ct = default)
    {
        try
        {
            var module = await GetModuleAsync(ct);
            await module.InvokeVoidAsync("addBatchRecords", ct, dbName, storeName, dataArrayJson);
            _logger.LogDebug("Batch added records to '{StoreName}' in '{DatabaseName}'", storeName, dbName);
        }
        catch (JSException ex)
        {
            _logger.LogError(ex, "Failed to batch add records to '{StoreName}' in '{DatabaseName}'", storeName, dbName);
            throw new IndexedDbException($"Failed to batch add records to store '{storeName}'.", dbName, storeName, ex);
        }
    }

    // ─── Dispose ────────────────────────────────────────────────────────

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;

        if (_module is not null)
        {
            try
            {
                await _module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // Circuit disconnected (Blazor Server); safe to ignore.
            }
        }

        _moduleLock.Dispose();
    }
}
