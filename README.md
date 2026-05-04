# IndexedDb.Blazor

A **production-ready, reusable Razor Class Library** that provides a clean, strongly-typed abstraction over the browser's [IndexedDB API](https://developer.mozilla.org/en-US/docs/Web/API/IndexedDB_API) for **Blazor** applications (WebAssembly and Server).

## Features

- **Type-safe CRUD** — Generic `IIndexedDbStore<T>` with Add, Put, Get, GetAll, Delete, Clear, Count
- **Index queries** — Query records by any configured index
- **Batch inserts** — Add multiple records in a single transaction
- **Fluent configuration** — EF Core–inspired schema builder with `AddDatabase` / `AddStore` / `AddIndex`
- **JS Isolation** — ES module loaded on demand; no global scripts required
- **Error handling** — Rich exception hierarchy with database/store context
- **Logging** — Structured logging via `ILogger` at Debug/Info/Error levels
- **DI-first** — Single `AddIndexedDb()` call registers everything
- **Zero dependencies** — Only `Microsoft.AspNetCore.Components.Web` and `Microsoft.Extensions.Logging.Abstractions`

---

## Installation

Add a project reference from your Blazor application:

```xml
<ProjectReference Include="path/to/src/IndexedDb.Blazor/IndexedDb.Blazor.csproj" />
```

Or, if published as a NuGet package:

```bash
dotnet add package IndexedDb.Blazor
```

---

## Quick Start

### 1. Define Your Model

```csharp
public class TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

### 2. Register Services (`Program.cs`)

```csharp
using IndexedDb.Blazor.Extensions;

builder.Services.AddIndexedDb(options =>
{
    options.AddDatabase("MyAppDb", db =>
    {
        db.Version = 1;

        db.AddStore<TodoItem>("todos", store =>
        {
            store.KeyPath = "id";
            store.AutoIncrement = true;
            store.AddIndex("idx_title", "title", unique: false);
            store.AddIndex("idx_completed", "isCompleted", unique: false);
        });
    });
});
```

### 3. Use in a Blazor Component

```razor
@page "/todos"
@using IndexedDb.Blazor.Abstractions
@inject IIndexedDbFactory DbFactory

<h3>My Todos</h3>

@code {
    private IIndexedDbDatabase? _db;
    private IIndexedDbStore<TodoItem>? _store;
    private List<TodoItem> _todos = new();

    protected override async Task OnInitializedAsync()
    {
        _db = await DbFactory.OpenAsync("MyAppDb");
        _store = _db.Store<TodoItem>("todos");
        await LoadTodosAsync();
    }

    private async Task LoadTodosAsync()
    {
        var items = await _store!.GetAllAsync();
        _todos = items.ToList();
    }
}
```

### 4. Use in a Service (Recommended for Clean Architecture)

```csharp
public class TodoService
{
    private readonly IIndexedDbFactory _dbFactory;

    public TodoService(IIndexedDbFactory dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<IReadOnlyList<TodoItem>> GetAllAsync()
    {
        await using var db = await _dbFactory.OpenAsync("MyAppDb");
        var store = db.Store<TodoItem>("todos");
        return await store.GetAllAsync();
    }

    public async Task AddAsync(TodoItem item)
    {
        await using var db = await _dbFactory.OpenAsync("MyAppDb");
        var store = db.Store<TodoItem>("todos");
        await store.AddAsync(item);
    }

    public async Task UpdateAsync(TodoItem item)
    {
        await using var db = await _dbFactory.OpenAsync("MyAppDb");
        var store = db.Store<TodoItem>("todos");
        await store.PutAsync(item);
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await _dbFactory.OpenAsync("MyAppDb");
        var store = db.Store<TodoItem>("todos");
        await store.DeleteAsync(id);
    }
}
```

---

## API Reference

### `IIndexedDbFactory`

| Method | Description |
|---|---|
| `OpenAsync(databaseName)` | Opens or creates a database using the registered schema |
| `DeleteDatabaseAsync(databaseName)` | Deletes a database and all its data |

### `IIndexedDbDatabase`

| Method | Description |
|---|---|
| `Store<T>(storeName)` | Gets a typed store accessor |
| `CloseAsync()` | Closes the database connection |
| `DisposeAsync()` | Closes the connection (supports `await using`) |

### `IIndexedDbStore<T>`

| Method | Description |
|---|---|
| `AddAsync(item)` | Adds a new record |
| `PutAsync(item)` | Adds or updates a record (upsert) |
| `GetByKeyAsync<TKey>(key)` | Gets a record by primary key |
| `GetAllAsync()` | Gets all records |
| `DeleteAsync<TKey>(key)` | Deletes a record by primary key |
| `ClearAsync()` | Removes all records |
| `CountAsync()` | Returns the record count |
| `GetAllByIndexAsync(indexName, value)` | Queries records by index |
| `AddBatchAsync(items)` | Adds multiple records in one transaction |

---

## Configuration Options

### Database Schema

```csharp
options.AddDatabase("DbName", db =>
{
    db.Version = 2;  // Increment when changing stores/indexes

    db.AddStore<MyModel>("storeName", store =>
    {
        store.KeyPath = "id";              // Property used as primary key
        store.AutoIncrement = true;        // Auto-generate keys

        store.AddIndex("indexName",        // Index identifier
                       "propertyName",     // Property to index
                       unique: false,      // Unique constraint
                       multiEntry: false); // Array key support
    });
});
```

---

## Error Handling

The library provides a structured exception hierarchy:

| Exception | When |
|---|---|
| `IndexedDbException` | Base class for all IndexedDB errors |
| `DatabaseNotConfiguredException` | `OpenAsync` called for an unregistered database |
| `StoreNotFoundException` | `Store<T>` called with an unconfigured store name |

All exceptions include `DatabaseName` and `StoreName` properties for diagnostics.

```csharp
try
{
    await using var db = await dbFactory.OpenAsync("MyDb");
    var store = db.Store<TodoItem>("todos");
    await store.AddAsync(newTodo);
}
catch (IndexedDbException ex)
{
    logger.LogError(ex, "IndexedDB error on {Database}/{Store}",
        ex.DatabaseName, ex.StoreName);
}
```

---

## Architecture

```
┌─────────────────────────────────────────────────┐
│              Your Blazor Application             │
│    (injects IIndexedDbFactory via DI)            │
└──────────────────┬──────────────────────────────┘
                   │
┌──────────────────▼──────────────────────────────┐
│            IndexedDb.Blazor (RCL)                │
│                                                  │
│  Abstractions/    ← Public interfaces            │
│  Configuration/   ← Fluent schema builder        │
│  Services/        ← Interface implementations    │
│  Exceptions/      ← Typed error hierarchy        │
│  Internal/        ← JS Interop (sealed)          │
│  Extensions/      ← DI registration              │
│  wwwroot/         ← Embedded JS module           │
└──────────────────┬──────────────────────────────┘
                   │  JS Isolation (import)
┌──────────────────▼──────────────────────────────┐
│        Browser IndexedDB API                     │
└─────────────────────────────────────────────────┘
```

---

## Requirements

- .NET 9.0 or later
- Blazor WebAssembly or Blazor Server

---

## License

This project is available under the MIT License.
