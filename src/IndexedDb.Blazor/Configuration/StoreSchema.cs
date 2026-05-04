namespace IndexedDb.Blazor.Configuration;

/// <summary>
/// Defines the schema for an IndexedDB object store, including its key path,
/// auto-increment setting, and indexes.
/// </summary>
public sealed class StoreSchema
{
    private readonly List<IndexSchema> _indexes = [];

    /// <summary>
    /// Gets the name of the object store.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the CLR type of the records stored in this store.
    /// </summary>
    public Type RecordType { get; }

    /// <summary>
    /// Gets or sets the key path property name used as the primary key.
    /// Defaults to <c>"id"</c>.
    /// </summary>
    public string KeyPath { get; set; } = "id";

    /// <summary>
    /// Gets or sets a value indicating whether the store uses auto-incrementing keys.
    /// </summary>
    public bool AutoIncrement { get; set; }

    /// <summary>
    /// Gets the list of indexes configured for this store.
    /// </summary>
    public IReadOnlyList<IndexSchema> Indexes => _indexes.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of <see cref="StoreSchema"/>.
    /// </summary>
    /// <param name="name">The store name.</param>
    /// <param name="recordType">The CLR type stored in this store.</param>
    internal StoreSchema(string name, Type recordType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(recordType);

        Name = name;
        RecordType = recordType;
    }

    /// <summary>
    /// Adds an index definition to this store.
    /// </summary>
    /// <param name="name">The index name.</param>
    /// <param name="keyPath">The property name to index.</param>
    /// <param name="unique">Whether the index enforces unique values.</param>
    /// <param name="multiEntry">Whether the index supports array key paths.</param>
    /// <returns>This <see cref="StoreSchema"/> instance for fluent chaining.</returns>
    public StoreSchema AddIndex(string name, string keyPath, bool unique = false, bool multiEntry = false)
    {
        _indexes.Add(new IndexSchema(name, keyPath, unique, multiEntry));
        return this;
    }
}
