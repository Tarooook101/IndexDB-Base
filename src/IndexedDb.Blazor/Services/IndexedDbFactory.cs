using System.Text.Json;
using Microsoft.Extensions.Logging;
using IndexedDb.Blazor.Abstractions;
using IndexedDb.Blazor.Configuration;
using IndexedDb.Blazor.Internal;

namespace IndexedDb.Blazor.Services;

/// <summary>
/// Factory for opening and managing IndexedDB databases.
/// Validates database names against the registered configuration and
/// serializes schema definitions for the JavaScript layer.
/// </summary>
internal sealed class IndexedDbFactory : IIndexedDbFactory
{
    private readonly IndexedDbOptions _options;
    private readonly JsInteropService _interop;
    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger<IndexedDbFactory> _logger;

    private static readonly JsonSerializerOptions SchemaJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public IndexedDbFactory(
        IndexedDbOptions options,
        JsInteropService interop,
        ILoggerFactory loggerFactory,
        ILogger<IndexedDbFactory> logger)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _interop = interop ?? throw new ArgumentNullException(nameof(interop));
        _loggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public async Task<IIndexedDbDatabase> OpenAsync(string databaseName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(databaseName);

        _logger.LogInformation("Opening IndexedDB database '{DatabaseName}'...", databaseName);

        // Validate and retrieve the schema (throws DatabaseNotConfiguredException if missing)
        var schema = _options.GetDatabaseSchema(databaseName);

        // Serialize store schemas for the JavaScript layer
        var storesPayload = schema.Stores.Select(store => new
        {
            name = store.Name,
            keyPath = store.KeyPath,
            autoIncrement = store.AutoIncrement,
            indexes = store.Indexes.Select(idx => new
            {
                name = idx.Name,
                keyPath = idx.KeyPath,
                unique = idx.Unique,
                multiEntry = idx.MultiEntry
            }).ToArray()
        }).ToArray();

        var storesJson = JsonSerializer.Serialize(storesPayload, SchemaJsonOptions);

        // Open/create the database in the browser
        await _interop.OpenDatabaseAsync(schema.Name, schema.Version, storesJson, cancellationToken);

        return new IndexedDbDatabase(schema, _interop, _loggerFactory);
    }

    /// <inheritdoc />
    public async Task DeleteDatabaseAsync(string databaseName, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(databaseName);

        _logger.LogWarning("Deleting IndexedDB database '{DatabaseName}' and all its data", databaseName);
        await _interop.DeleteDatabaseAsync(databaseName, cancellationToken);
    }
}
