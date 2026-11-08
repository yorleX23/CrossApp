using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;

namespace Core.Storage;

public sealed class FileCatalogStore : ICatalogStore
{
    private readonly string _path;
    private readonly Dictionary<string, Product> _cache = [];
    private bool _loaded;

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public FileCatalogStore(string path)
    {
        _path = path ?? throw new ArgumentNullException(nameof(path));
    }

    private void EnsureLoaded()
    {
        if (_loaded) return;
        if (!File.Exists(_path))
        {
            _loaded = true;
            return;
        }

        try
        {
            var json = File.ReadAllText(_path);
            var dtos = JsonSerializer.Deserialize<List<ProductDto>>(json, Options) ?? [];
            _cache.Clear();
            foreach (var dto in dtos)
            {
                var product = Product.Create(dto.Id ?? Guid.NewGuid().ToString("N")[..8], dto.Sku, dto.Name, dto.Unit, dto.Quantity);
                _cache[product.Id] = product;
            }
        }
        catch (JsonException ex)
        {
            throw new DomainException($"Файл {_path} пошкоджено або має некоректний JSON.", ex);
        }

        _loaded = true;
    }

    private void Flush()
    {
        var dtos = _cache.Values.Select(p => new ProductDto(p.Id, p.Sku, p.Name, p.Unit, p.Quantity)).ToList();
        var tmp = _path + ".tmp";
        
        var dir = Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(tmp, JsonSerializer.Serialize(dtos, Options));
        File.Move(tmp, _path, overwrite: true);
    }

    public IReadOnlyList<Product> List()
    {
        EnsureLoaded();
        return _cache.Values.ToList();
    }

    public Product? GetById(string id)
    {
        EnsureLoaded();
        return _cache.GetValueOrDefault(id);
    }

    public void Add(Product product)
    {
        EnsureLoaded();
        _cache[product.Id] = product;
        Flush();
    }

    public void Update(Product product)
    {
        EnsureLoaded();
        _cache[product.Id] = product;
        Flush();
    }

    public bool Remove(string id)
    {
        EnsureLoaded();
        var removed = _cache.Remove(id);
        if (removed) Flush();
        return removed;
    }
}