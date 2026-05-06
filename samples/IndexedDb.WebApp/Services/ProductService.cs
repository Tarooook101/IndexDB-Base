using Microsoft.Extensions.DependencyInjection;
using IndexedDb.Blazor.Abstractions;
using IndexedDb.WebApp.Models;

namespace IndexedDb.WebApp.Services;

public sealed class ProductService
{
    private readonly IIndexedDbStore<Product> _store;

    public ProductService([FromKeyedServices("ProductsDb")] IIndexedDbStore<Product> store)
    {
        _store = store;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync()
    {
        return await _store.GetAllAsync();
    }

    public async Task<Product?> GetByIdAsync(int? id)
    {
        if (!id.HasValue) return null;
        return await _store.GetByKeyAsync<int>(id.Value);
    }

    public async Task AddAsync(Product product)
    {
        product.CreatedAt = DateTime.UtcNow;
        await _store.AddAsync(product);
    }

    public async Task UpdateAsync(Product product)
    {
        await _store.PutAsync(product);
    }

    public async Task DeleteAsync(int? id)
    {
        if (!id.HasValue) return;
        await _store.DeleteAsync<int>(id.Value);
    }

    public async Task<int> CountAsync()
    {
        return await _store.CountAsync();
    }

    public async Task ClearAllAsync()
    {
        await _store.ClearAsync();
    }

    public async Task<IReadOnlyList<Product>> GetByCategoryAsync(string category)
    {
        return await _store.GetAllByIndexAsync("idx_category", category);
    }

    public async Task AddBatchAsync(IEnumerable<Product> products)
    {
        await _store.AddBatchAsync(products);
    }
}
