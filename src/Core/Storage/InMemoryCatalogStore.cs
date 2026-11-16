using System;
using System.Collections.Generic;
using System.Linq;
using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

public sealed class InMemoryCatalogStore(IEnumerable<Product>? seed = null) : ICatalogStore
{
    private readonly object _lock = new(); // Якщо .NET 8, заміни на: private readonly object _lock = new();
    private readonly Dictionary<string, Product> _items = 
        (seed ?? []).ToDictionary(p => p.Id, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<Product> List()
    {
        lock (_lock)
        {
            return _items.Values.ToList();
        }
    }
    
    public Product? GetById(string id)
    {
        lock (_lock)
        {
            return _items.GetValueOrDefault(id);
        }
    }
    
    public void Update(Product item)
    {
        ArgumentNullException.ThrowIfNull(item);
        lock (_lock)
        {
            _items[item.Id] = item;
        }
    }
    
    public bool Remove(string id)
    {
        lock (_lock)
        {
            return _items.Remove(id);
        }
    }

    public void Add(Product item)
    {
        ArgumentNullException.ThrowIfNull(item);
        lock (_lock)
        {
            if (_items.ContainsKey(item.Id))
                throw new InvalidOperationException($"Запис з id={item.Id} уже існує.");
            
            _items.Add(item.Id, item);
        }
    }
}