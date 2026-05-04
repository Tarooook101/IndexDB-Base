namespace IndexedDb.Blazor.Configuration;

/// <summary>
/// Defines an index on an IndexedDB object store.
/// </summary>
public sealed class IndexSchema
{
    /// <summary>
    /// Gets the name of the index.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the key path (property name) that this index targets.
    /// </summary>
    public string KeyPath { get; }

    /// <summary>
    /// Gets a value indicating whether the index enforces unique values.
    /// </summary>
    public bool Unique { get; }

    /// <summary>
    /// Gets a value indicating whether the index supports multi-entry (array) key paths.
    /// </summary>
    public bool MultiEntry { get; }

    /// <summary>
    /// Initializes a new instance of <see cref="IndexSchema"/>.
    /// </summary>
    /// <param name="name">The index name.</param>
    /// <param name="keyPath">The property name to index.</param>
    /// <param name="unique">Whether the index enforces unique values.</param>
    /// <param name="multiEntry">Whether the index supports array key paths.</param>
    public IndexSchema(string name, string keyPath, bool unique = false, bool multiEntry = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(keyPath);

        Name = name;
        KeyPath = keyPath;
        Unique = unique;
        MultiEntry = multiEntry;
    }
}
