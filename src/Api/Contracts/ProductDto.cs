using Core.Domain;

namespace Api.Contracts;

public sealed record PagedProductsResponse(IReadOnlyList<ProductDto> Items, int Total);
public sealed record ProductDto(string Id, string Sku, string Name, string Unit, int Quantity);

public static class ProductMappingExtensions
{
    public static ProductDto ToDto(this Product p) =>
        new(p.Id, p.Sku, p.Name, p.Unit, p.Quantity);
}
