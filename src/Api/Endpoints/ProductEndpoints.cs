using System.Security.Cryptography;
using Api.Contracts;
using Core;
using Core.Abstractions;
using Core.Domain;
using Microsoft.AspNetCore.Http.HttpResults;
using ProductDto = Api.Contracts.ProductDto;

namespace Api.Endpoints;

public static class ProductEndpoints
{
    public static void MapProducts(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/products").WithTags("Products");

        // 1. GET списку всіх товарів (з пошуком, сортуванням і пагінацією)
        group.MapGet("/", (ICatalogStore store, int page = 1, int pageSize = 20, string? search = null, string? sort = null) =>
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var query = store.List().AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p =>
                    p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    p.Sku.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            query = sort switch
            {
                "name" => query.OrderBy(p => p.Name),
                "qty_asc" => query.OrderBy(p => p.Quantity),
                "qty_desc" => query.OrderByDescending(p => p.Quantity),
                _ => query.OrderBy(p => p.Sku)
            };

            var filtered = query.ToList();
            var total = filtered.Count;
            var items = filtered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(ProductMappingExtensions.ToDto)
                .ToList();

            return TypedResults.Ok(new PagedProductsResponse(items, total));
        });

        // Додатковий маршрут: товари з низьким залишком
        group.MapGet("/low-stock", (ICatalogStore store, int threshold = 5) =>
            TypedResults.Ok(store.List()
                .Where(p => p.Quantity <= threshold)
                .Select(p => ProductMappingExtensions.ToDto(p))
                .ToList()));

        // 2. GET одного товару за Id
        group.MapGet("/{id}", Results<Ok<ProductDto>, ProblemHttpResult> (string id, ICatalogStore store) =>
            store.GetById(id) is { } found
                ? TypedResults.Ok(ProductMappingExtensions.ToDto(found))
                : TypedResults.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Item not found",
                    detail: $"Product with id '{id}' was not found."));

        // 3. POST створення нового товару
        group.MapPost("/", Results<Created<ProductDto>, ValidationProblem> (SaveProductRequest request, ICatalogStore store) =>
        {
            if (store.List().Any(p => p.Sku.Equals(request.Sku.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                throw new DomainException($"Товар з артикулом '{request.Sku}' уже існує на складі.");
            }

            var id = Convert.ToHexString(RandomNumberGenerator.GetBytes(4)).ToLowerInvariant();
            var created = Product.Create(id, request.Sku, request.Name, request.Unit, request.Quantity);
            store.Add(created);

            return TypedResults.Created($"/api/v1/products/{created.Id}", ProductMappingExtensions.ToDto(created));
        })
        .AddEndpointFilter<ValidationFilter<SaveProductRequest>>();

        // 4. PUT повне оновлення товару
        group.MapPut("/{id}", Results<Ok<ProductDto>, ProblemHttpResult, ValidationProblem> (string id, SaveProductRequest request, ICatalogStore store) =>
        {
            if (store.GetById(id) is null)
            {
                return TypedResults.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Item not found",
                    detail: $"Product with id '{id}' was not found.");
            }

            var replacement = Product.Create(id, request.Sku, request.Name, request.Unit, request.Quantity);
            store.Update(replacement);

            return TypedResults.Ok(ProductMappingExtensions.ToDto(replacement));
        })
        .AddEndpointFilter<ValidationFilter<SaveProductRequest>>();

        // 5. DELETE видалення товару
        group.MapDelete("/{id}", Results<NoContent, ProblemHttpResult> (string id, ICatalogStore store) =>
            store.Remove(id)
                ? TypedResults.NoContent()
                : TypedResults.Problem(
                    statusCode: StatusCodes.Status404NotFound,
                    title: "Item not found",
                    detail: $"Product with id '{id}' was not found."));
    }
}
