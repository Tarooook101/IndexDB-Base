namespace IndexedDb.Blazor.Configuration;

public sealed class IndexSchema
{
    public string Name { get; }
    public string KeyPath { get; }
    public bool Unique { get; }
    public bool MultiEntry { get; }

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
