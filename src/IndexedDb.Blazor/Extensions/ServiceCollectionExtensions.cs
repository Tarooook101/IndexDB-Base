using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using IndexedDb.Blazor.Abstractions;
using IndexedDb.Blazor.Configuration;
using IndexedDb.Blazor.Internal;
using IndexedDb.Blazor.Services;

namespace IndexedDb.Blazor.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddKeyedIndexedCache<T>(
        this IServiceCollection services,
        string serviceKey,
        Action<CacheBuilder> configure) where T : class
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceKey);
        ArgumentNullException.ThrowIfNull(configure);

        CacheBuilder builder = new CacheBuilder();
        configure(builder);
        CacheOptions options = builder.Build();

        services.TryAddScoped<JsInteropService>();

        services.AddKeyedScoped<IIndexedDbStore<T>>(serviceKey, (sp, key) =>
        {
            JsInteropService interop = sp.GetRequiredService<JsInteropService>();
            ILoggerFactory loggerFactory = sp.GetRequiredService<ILoggerFactory>();
            
            return new IndexedDbStore<T>(options, interop, loggerFactory);
        });

        return services;
    }
}


