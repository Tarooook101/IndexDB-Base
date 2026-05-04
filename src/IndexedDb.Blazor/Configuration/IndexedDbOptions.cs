using IndexedDb.Blazor.Exceptions;

namespace IndexedDb.Blazor.Configuration;

/// <summary>
/// Root configuration object for the IndexedDB library.
/// Register databases and their schemas using <see cref="AddDatabase"/>.
/// </summary>
public sealed class IndexedDbOptions
{
    private readonly Dictionary<string, DatabaseSchema> _databases = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Gets the configured database schemas keyed by database name.
    /// </summary>
    public IReadOnlyDictionary<string, DatabaseSchema> Databases => _databases;

    /// <summary>
    /// Registers a database with the given name and schema configuration.
    /// </summary>
    /// <param name="name">The database name.</param>
    /// <param name="configure">A delegate to configure the database schema.</param>
    /// <returns>This <see cref="IndexedDbOptions"/> instance for fluent chaining.</returns>
    public IndexedDbOptions AddDatabase(string name, Action<DatabaseSchema> configure)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(configure);

        var schema = new DatabaseSchema(name);
        configure(schema);
        _databases[name] = schema;
        return this;
    }

    /// <summary>
    /// Retrieves the schema for a configured database.
    /// </summary>
    /// <param name="name">The database name.</param>
    /// <returns>The <see cref="DatabaseSchema"/> for the specified database.</returns>
    /// <exception cref="DatabaseNotConfiguredException">
    /// Thrown when no database with the given name has been configured.
    /// </exception>
    internal DatabaseSchema GetDatabaseSchema(string name)
    {
        if (_databases.TryGetValue(name, out var schema))
        {
            return schema;
        }

        throw new DatabaseNotConfiguredException(name);
    }
}
