using System.Text.Json;
using Microsoft.Extensions.Logging;
using IndexedDb.Blazor.Abstractions;
using IndexedDb.Blazor.Internal;

namespace IndexedDb.Blazor.Services;

/// <summary>
/// Provides type-safe CRUD operations for a single IndexedDB object store.
/// Handles JSON serialization/deserialization between C# and the JavaScript layer.
/// </summary>
/// <typeparam name="T">The CLR type of the records in this store.</typeparam>
internal sealed class IndexedDbStore<T> : IIndexedDbStore<T> where T : class
{
    private readonly string _databaseName;
    private readonly JsInteropService _interop;
    private readonly ILogger _logger;

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    /// <inheritdoc />
    public string StoreName { get; }

    public IndexedDbStore(string databaseName, string storeName, JsInteropService interop, ILogger logger)
    {
        _databaseName = databaseName ?? throw new ArgumentNullException(nameof(databaseName));
        StoreName = storeName ?? throw new ArgumentNullException(nameof(storeName));
        _interop = interop ?? throw new ArgumentNullException(nameof(interop));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task AddAsync(T item, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);

        var json = JsonSerializer.Serialize(item, SerializerOptions);
        await _interop.AddRecordAsync(_databaseName, StoreName, json, cancellationToken);
    }

    /// <inheritdoc />
    public async Task PutAsync(T item, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);

        var json = JsonSerializer.Serialize(item, SerializerOptions);
        await _interop.PutRecordAsync(_databaseName, StoreName, json, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<T?> GetByKeyAsync<TKey>(TKey key, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(key);

        var json = await _interop.GetRecordAsync(_databaseName, StoreName, key, cancellationToken);

        if (string.IsNullOrEmpty(json))
        {
            _logger.LogDebug("No record found for key '{Key}' in '{StoreName}'", key, StoreName);
            return null;
        }

        return JsonSerializer.Deserialize<T>(json, SerializerOptions);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var json = await _interop.GetAllRecordsAsync(_databaseName, StoreName, cancellationToken);

        if (string.IsNullOrEmpty(json))
        {
            return Array.Empty<T>();
        }

        var items = JsonSerializer.Deserialize<List<T>>(json, SerializerOptions);
        return items?.AsReadOnly() ?? (IReadOnlyList<T>)Array.Empty<T>();
    }

    /// <inheritdoc />
    public async Task DeleteAsync<TKey>(TKey key, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(key);

        await _interop.DeleteRecordAsync(_databaseName, StoreName, key, cancellationToken);
    }

    /// <inheritdoc />
    public async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        await _interop.ClearStoreAsync(_databaseName, StoreName, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _interop.CountRecordsAsync(_databaseName, StoreName, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<T>> GetAllByIndexAsync(
        string indexName, object value, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(indexName);
        ArgumentNullException.ThrowIfNull(value);

        var json = await _interop.GetAllByIndexAsync(_databaseName, StoreName, indexName, value, cancellationToken);

        if (string.IsNullOrEmpty(json))
        {
            return Array.Empty<T>();
        }

        var items = JsonSerializer.Deserialize<List<T>>(json, SerializerOptions);
        return items?.AsReadOnly() ?? (IReadOnlyList<T>)Array.Empty<T>();
    }

    /// <inheritdoc />
    public async Task AddBatchAsync(IEnumerable<T> items, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(items);

        var itemList = items as IList<T> ?? items.ToList();

        if (itemList.Count == 0)
        {
            _logger.LogDebug("Batch add called with empty collection for '{StoreName}'", StoreName);
            return;
        }

        var json = JsonSerializer.Serialize(itemList, SerializerOptions);
        await _interop.AddBatchRecordsAsync(_databaseName, StoreName, json, cancellationToken);
    }
}
