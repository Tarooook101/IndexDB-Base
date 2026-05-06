using System.Text.Json;
using Microsoft.Extensions.Logging;
using IndexedDb.Blazor.Abstractions;
using IndexedDb.Blazor.Configuration;
using IndexedDb.Blazor.Internal;

namespace IndexedDb.Blazor.Services;

internal sealed class IndexedDbStore<T> : IIndexedDbStore<T> where T : class
{
    private readonly CacheOptions _options;
    private readonly JsInteropService _interop;
    private readonly ILogger _logger;
    private bool _initialized;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    // IDENTITY
    public string StoreName => _options.Schema?.Name ?? "DefaultStore";

    public IndexedDbStore(CacheOptions options, JsInteropService interop, ILoggerFactory loggerFactory)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _interop = interop ?? throw new ArgumentNullException(nameof(interop));
        _logger = loggerFactory.CreateLogger<IndexedDbStore<T>>();
    }

    // INTERNAL
    private async Task EnsureInitializedAsync(CancellationToken cancellationToken)
    {
        if (_initialized) return;

        await _initLock.WaitAsync(cancellationToken);
        try
        {
            if (_initialized) return;

            StoreSchema storeSchema = _options.Schema ?? new StoreSchema(StoreName, typeof(T));

            object[] storesPayload = new[]
            {
                new
                {
                    name = storeSchema.Name,
                    keyPath = storeSchema.KeyPath,
                    autoIncrement = storeSchema.AutoIncrement,
                    indexes = storeSchema.Indexes.Select(idx => new
                    {
                        name = idx.Name,
                        keyPath = idx.KeyPath,
                        unique = idx.Unique,
                        multiEntry = idx.MultiEntry
                    }).ToArray()
                }
            };

            string storesJson = JsonSerializer.Serialize(storesPayload, SerializerOptions);
            int version = GetStableVersion(_options.Version);

            await _interop.OpenDatabaseAsync(_options.CacheName, version, storesJson, cancellationToken);
            _initialized = true;
        }
        finally
        {
            _initLock.Release();
        }
    }

    private static int GetStableVersion(string versionStr)
    {
        if (string.IsNullOrWhiteSpace(versionStr)) return 1;

        if (int.TryParse(versionStr.Replace("v", "", StringComparison.OrdinalIgnoreCase), out int parsedVersion) && parsedVersion > 0)
        {
            return parsedVersion;
        }

        unchecked
        {
            int hash = 23;
            foreach (char c in versionStr)
            {
                hash = hash * 31 + c;
            }
            return Math.Abs(hash) == 0 ? 1 : Math.Abs(hash);
        }
    }

    private long? GetExpiry(TimeSpan? ttl)
    {
        if (!_options.TtlEnabled && !ttl.HasValue) return null;
        TimeSpan? activeTtl = ttl ?? _options.DefaultTtl;
        if (!activeTtl.HasValue) return null;
        return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + (long)activeTtl.Value.TotalMilliseconds;
    }

    // CRUD
    public async Task AddAsync(T item, TimeSpan? ttl = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        await EnsureInitializedAsync(cancellationToken);

        string json = JsonSerializer.Serialize(item, SerializerOptions);
        await _interop.AddRecordAsync(_options.CacheName, StoreName, json, GetExpiry(ttl), cancellationToken);
    }

    public async Task PutAsync(T item, TimeSpan? ttl = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        await EnsureInitializedAsync(cancellationToken);

        string json = JsonSerializer.Serialize(item, SerializerOptions);
        await _interop.PutRecordAsync(_options.CacheName, StoreName, json, GetExpiry(ttl), cancellationToken);
    }

    public async Task<T?> GetByKeyAsync<TKey>(TKey key, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(key);
        await EnsureInitializedAsync(cancellationToken);

        string? json = await _interop.GetRecordAsync(_options.CacheName, StoreName, key, cancellationToken);

        if (string.IsNullOrEmpty(json))
        {
            _logger.LogDebug("No record found for key '{Key}' in '{StoreName}'", key, StoreName);
            return null;
        }

        return JsonSerializer.Deserialize<T>(json, SerializerOptions);
    }

    public async Task DeleteAsync<TKey>(TKey key, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(key);
        await EnsureInitializedAsync(cancellationToken);

        await _interop.DeleteRecordAsync(_options.CacheName, StoreName, key, cancellationToken);
    }

    // QUERIES
    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken);
        string json = await _interop.GetAllRecordsAsync(_options.CacheName, StoreName, cancellationToken);

        if (string.IsNullOrEmpty(json))
        {
            return Array.Empty<T>();
        }

        List<T>? items = JsonSerializer.Deserialize<List<T>>(json, SerializerOptions);
        return items?.AsReadOnly() ?? (IReadOnlyList<T>)Array.Empty<T>();
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken);
        return await _interop.CountRecordsAsync(_options.CacheName, StoreName, cancellationToken);
    }

    public async Task<IReadOnlyList<T>> GetAllByIndexAsync(
        string indexName, object value, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(indexName);
        ArgumentNullException.ThrowIfNull(value);
        await EnsureInitializedAsync(cancellationToken);

        string json = await _interop.GetAllByIndexAsync(_options.CacheName, StoreName, indexName, value, cancellationToken);

        if (string.IsNullOrEmpty(json))
        {
            return Array.Empty<T>();
        }

        List<T>? items = JsonSerializer.Deserialize<List<T>>(json, SerializerOptions);
        return items?.AsReadOnly() ?? (IReadOnlyList<T>)Array.Empty<T>();
    }

    // BULK
    public async Task AddBatchAsync(IEnumerable<T> items, TimeSpan? ttl = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(items);
        await EnsureInitializedAsync(cancellationToken);

        IList<T> itemList = items as IList<T> ?? items.ToList();

        if (itemList.Count == 0)
        {
            _logger.LogDebug("Batch add called with empty collection for '{StoreName}'", StoreName);
            return;
        }

        string json = JsonSerializer.Serialize(itemList, SerializerOptions);
        await _interop.AddBatchRecordsAsync(_options.CacheName, StoreName, json, GetExpiry(ttl), cancellationToken);
    }

    public async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken);
        await _interop.ClearStoreAsync(_options.CacheName, StoreName, cancellationToken);
    }
}
