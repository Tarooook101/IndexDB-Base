namespace IndexedDb.Blazor.Configuration;

public sealed class StoreSchema
{
    private readonly List<IndexSchema> _indexes = [];

    public string Name { get; }
    public Type RecordType { get; }
    public string KeyPath { get; set; } = "id";
    public bool AutoIncrement { get; set; }
    public IReadOnlyList<IndexSchema> Indexes => _indexes.AsReadOnly();

    internal StoreSchema(string name, Type recordType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(recordType);

        Name = name;
        RecordType = recordType;
    }

    public StoreSchema AddIndex(string name, string keyPath, bool unique = false, bool multiEntry = false)
    {
        _indexes.Add(new IndexSchema(name, keyPath, unique, multiEntry));
        return this;
    }
}
