namespace IndexedDb.Blazor.Configuration;

/// <summary>
/// Defines the schema for an IndexedDB database, including its version
/// and the object stores it contains.
/// </summary>
public sealed class DatabaseSchema
{
    private readonly List<StoreSchema> _stores = [];

    /// <summary>
    /// Gets the database name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets or sets the database schema version.
    /// Increment this when modifying stores or indexes to trigger an upgrade.
    /// Defaults to <c>1</c>.
    /// </summary>
    public int Version { get; set; } = 1;

    /// <summary>
    /// Gets the list of object stores configured for this database.
    /// </summary>
    public IReadOnlyList<StoreSchema> Stores => _stores.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of <see cref="DatabaseSchema"/>.
    /// </summary>
    /// <param name="name">The database name.</param>
    internal DatabaseSchema(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    /// <summary>
    /// Adds a typed object store to this database schema.
    /// </summary>
    /// <typeparam name="T">The CLR type of the records in this store.</typeparam>
    /// <param name="storeName">The object store name.</param>
    /// <param name="configure">A delegate to configure the store schema.</param>
    /// <returns>This <see cref="DatabaseSchema"/> instance for fluent chaining.</returns>
    public DatabaseSchema AddStore<T>(string storeName, Action<StoreSchema> configure) where T : class
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(storeName);
        ArgumentNullException.ThrowIfNull(configure);

        var store = new StoreSchema(storeName, typeof(T));
        configure(store);
        _stores.Add(store);
        return this;
    }
}
