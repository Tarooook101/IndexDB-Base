namespace IndexedDb.Blazor.Configuration;

public sealed class CacheBuilder
{
    private readonly CacheOptions _options = new();

    // ─── Identity ─────────────────────────────────────────────────────────────
    public CacheBuilder WithCacheName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        _options.CacheName = name;
        return this;
    }

    public CacheBuilder WithVersion(string version)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        _options.Version = version;
        return this;
    }

    // ─── TTL ──────────────────────────────────────────────────────────────────
    public CacheBuilder WithTtl(TimeSpan? defaultTtl = null)
    {
        if (defaultTtl.HasValue && defaultTtl.Value <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(defaultTtl), "TTL must be positive.");

        _options.TtlEnabled = true;
        _options.DefaultTtl = defaultTtl;
        return this;
    }

    public CacheBuilder WithLazyEviction()
    {
        _options.LazyEviction = true;
        return this;
    }

    public CacheBuilder WithEagerEviction()
    {
        _options.LazyEviction = false;
        return this;
    }

    // ─── Store ────────────────────────────────────────────────────────────────
    public CacheBuilder ConfigureStore<T>(string storeName = "DefaultStore", Action<StoreSchema>? configure = null) where T : class
    {
        var schema = new StoreSchema(storeName, typeof(T));
        configure?.Invoke(schema);
        _options.Schema = schema;
        return this;
    }

    // ─── Build ────────────────────────────────────────────────────────────────
    internal CacheOptions Build() => _options;
}
