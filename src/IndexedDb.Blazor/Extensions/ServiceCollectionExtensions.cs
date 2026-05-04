using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using IndexedDb.Blazor.Abstractions;
using IndexedDb.Blazor.Configuration;
using IndexedDb.Blazor.Internal;
using IndexedDb.Blazor.Services;

namespace IndexedDb.Blazor.Extensions;

/// <summary>
/// Extension methods for registering IndexedDB services with the dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the IndexedDB abstraction layer and configures database schemas.
    /// Call this in your <c>Program.cs</c> to enable IndexedDB support.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">A delegate to configure database schemas.</param>
    /// <returns>The service collection for chaining.</returns>
    /// <example>
    /// <code>
    /// builder.Services.AddIndexedDb(options =>
    /// {
    ///     options.AddDatabase("MyAppDb", db =>
    ///     {
    ///         db.Version = 1;
    ///         db.AddStore&lt;Product&gt;("products", store =>
    ///         {
    ///             store.KeyPath = "id";
    ///             store.AutoIncrement = true;
    ///         });
    ///     });
    /// });
    /// </code>
    /// </example>
    public static IServiceCollection AddIndexedDb(
        this IServiceCollection services,
        Action<IndexedDbOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        // Build and register the options as a singleton
        var options = new IndexedDbOptions();
        configure(options);
        services.TryAddSingleton(options);

        // Register internal interop service (scoped — one per circuit/tab)
        services.TryAddScoped<JsInteropService>();

        // Register the public factory interface (scoped)
        services.TryAddScoped<IIndexedDbFactory, IndexedDbFactory>();

        return services;
    }
}
