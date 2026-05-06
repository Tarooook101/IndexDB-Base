using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using IndexedDb.Blazor.Extensions;
using IndexedDb.WebApp;
using IndexedDb.WebApp.Models;
using IndexedDb.WebApp.Services;

WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddKeyedIndexedCache<Product>("ProductsDb", cache => cache
    .WithCacheName("Products")
    .WithVersion("v1")
    .WithTtl(TimeSpan.FromMinutes(1))
    .WithEagerEviction()
    .ConfigureStore<Product>("products", store =>
    {
        store.KeyPath = "id";
        store.AutoIncrement = true;
        store.AddIndex("idx_name", "name", unique: false);
        store.AddIndex("idx_category", "category", unique: false);
        store.AddIndex("idx_price", "price", unique: false);
        store.AddIndex("idx_active", "isActive", unique: false);
    }));

builder.Services.AddKeyedIndexedCache<SessionEvent>("SessionEventsDb", cache => cache
    .WithCacheName("SessionEvents")
    .WithVersion("v1")
    .WithTtl(TimeSpan.FromSeconds(5))
    .WithLazyEviction()
    .ConfigureStore<SessionEvent>("events", store =>
    {
        store.KeyPath = "id";
        store.AutoIncrement = true;
    }));

builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<SessionEventService>();

await builder.Build().RunAsync();
