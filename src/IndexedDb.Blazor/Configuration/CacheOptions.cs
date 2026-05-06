namespace IndexedDb.Blazor.Configuration;

public sealed class CacheOptions
{
    public string CacheName { get; internal set; } = "DefaultDatabase";
    public string Version { get; internal set; } = "v1";
    public bool TtlEnabled { get; internal set; }
    public TimeSpan? DefaultTtl { get; internal set; }
    public bool LazyEviction { get; internal set; } = true;
    internal StoreSchema? Schema { get; set; }
}
