using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using IndexedDb.Blazor.Extensions;
using IndexedDb.WebApp;
using IndexedDb.WebApp.Models;
using IndexedDb.WebApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddIndexedDb(options =>
{
    options.AddDatabase("InventoryDb", db =>
    {
        db.Version = 1;
        db.AddStore<Product>("products", store =>
        {
            store.KeyPath = "id";
            store.AutoIncrement = true;
            store.AddIndex("idx_name", "name", unique: false);
            store.AddIndex("idx_category", "category", unique: false);
            store.AddIndex("idx_price", "price", unique: false);
            store.AddIndex("idx_active", "isActive", unique: false);
        });
    });
});

builder.Services.AddScoped<ProductService>();

await builder.Build().RunAsync();
