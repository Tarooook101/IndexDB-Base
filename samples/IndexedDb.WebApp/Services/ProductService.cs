using IndexedDb.Blazor.Abstractions;
using IndexedDb.WebApp.Models;

namespace IndexedDb.WebApp.Services;

public sealed class ProductService : IAsyncDisposable
{
    private readonly IIndexedDbFactory _dbFactory;
    private IIndexedDbDatabase? _database;
    private IIndexedDbStore<Product>? _store;

    private const string DatabaseName = "InventoryDb";
    private const string StoreName = "products";

    public ProductService(IIndexedDbFactory dbFactory)
    {
        _dbFactory = dbFactory;
    }

    private async Task EnsureInitializedAsync()
    {
        if (_store is not null) return;
        _database = await _dbFactory.OpenAsync(DatabaseName);
        _store = _database.Store<Product>(StoreName);
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync()
    {
        await EnsureInitializedAsync();
        return await _store!.GetAllAsync();
    }

    public async Task<Product?> GetByIdAsync(int? id)
    {
        if (!id.HasValue) return null;
        await EnsureInitializedAsync();
        return await _store!.GetByKeyAsync<int>(id.Value);
    }

    public async Task AddAsync(Product product)
    {
        await EnsureInitializedAsync();
        product.CreatedAt = DateTime.UtcNow;
        await _store!.AddAsync(product);
    }

    public async Task UpdateAsync(Product product)
    {
        await EnsureInitializedAsync();
        await _store!.PutAsync(product);
    }

    public async Task DeleteAsync(int? id)
    {
        if (!id.HasValue) return;
        await EnsureInitializedAsync();
        await _store!.DeleteAsync<int>(id.Value);
    }

    public async Task<int> CountAsync()
    {
        await EnsureInitializedAsync();
        return await _store!.CountAsync();
    }

    public async Task ClearAllAsync()
    {
        await EnsureInitializedAsync();
        await _store!.ClearAsync();
    }

    public async Task<IReadOnlyList<Product>> GetByCategoryAsync(string category)
    {
        await EnsureInitializedAsync();
        return await _store!.GetAllByIndexAsync("idx_category", category);
    }

    public async Task AddBatchAsync(IEnumerable<Product> products)
    {
        await EnsureInitializedAsync();
        await _store!.AddBatchAsync(products);
    }

    public async ValueTask DisposeAsync()
    {
        if (_database is not null)
        {
            await _database.DisposeAsync();
        }
    }
}
