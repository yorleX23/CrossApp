using System.Net;
using System.Net.Http.Json;
using Api.Contracts;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.Tests;

public sealed class ProductsApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Post_CreatesProduct_And_GetByLocation_Returns200()
    {
        // Arrange
        var sku = $"TEST-{Guid.NewGuid():N}"[..12].ToUpperInvariant();
        var newProduct = new SaveProductRequest(sku, "Тестова цегла", "шт", 50);

        // Act 1: POST
        var postResponse = await _client.PostAsJsonAsync("/api/v1/products", newProduct);

        // Assert 1: 201 Created + заголовок Location
        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        Assert.NotNull(postResponse.Headers.Location);

        // Act 2: GET за отриманим Location
        var getResponse = await _client.GetAsync(postResponse.Headers.Location);

        // Assert 2: 200 OK і коректні дані DTO
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var dto = await getResponse.Content.ReadFromJsonAsync<ProductDto>();
        Assert.NotNull(dto);
        Assert.Equal(sku, dto.Sku);
        Assert.Equal("Тестова цегла", dto.Name);
    }
    [Fact]
    public async Task Post_InvalidProduct_Returns400()
    {
        var invalid = new SaveProductRequest("", "", "", -10);

        var response = await _client.PostAsJsonAsync("/api/v1/products", invalid);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
