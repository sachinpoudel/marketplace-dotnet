using System.Net.Http.Json;
using MarketPlace.API.IntegrationTests.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Marketplace.Api.IntegrationTests.Products;

public class ProductControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _unauthenticatedFactory;
    private readonly AuthenticatedApiFactory _authenticatedFactory;
    
    private readonly Xunit.Abstractions.ITestOutputHelper _output;

    public ProductControllerTests(Xunit.Abstractions.ITestOutputHelper output)
    {
        _output = output;
        _unauthenticatedFactory = new WebApplicationFactory<Program>();
        _authenticatedFactory = new AuthenticatedApiFactory();
    }

    [Fact]
    public async Task GetAllProducts_ShouldReturnOk()
    {
        var _client = _authenticatedFactory.CreateClient();
        var response = await _client.GetAsync("/api/Product");
        response.EnsureSuccessStatusCode();
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WithoutAuth_ShouldReturnUnauthorized()
    {
        var _client = _unauthenticatedFactory.CreateClient();
        var resp = await _client.PostAsJsonAsync(
            "/api/product",
            new
            {
                Name = "Test Product",
                Description = "This is a test product.",
                Price = 19.99,
                StockQuantity = 100,
                Sku = "TESTSKU123",
                ImageUrl = "https://example.com/test-product.jpg",
                Tags = new List<string> { "test", "product" },
                CategoryId = Guid.NewGuid(),
            }
        );
        var body = await resp.Content.ReadAsStringAsync();
        Console.WriteLine($"Response Body: {body}");
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WithAuth_ShouldReturnOk()
    {
        var _client = _authenticatedFactory.CreateClient();
        var resp = await _client.PostAsJsonAsync(
            "/api/product",
            new
            {
                Name = "Test Product",
                Description = "This is a test product.",
                Price = 19.99,
                StockQuantity = 100,
                Sku = "TESTSKU123",
                ImageUrl = new List<string> { "https://example.com/test-product.jpg" },
                Tags = new List<string> { "test", "product" },
                CategoryIds = new List<Guid> { Guid.NewGuid() },
            }
        );
        var body = await resp.Content.ReadAsStringAsync();
        Console.WriteLine($"Response Body: {body}");
        _output.WriteLine($"Response Body: {body}");
        Assert.Equal(System.Net.HttpStatusCode.OK, resp.StatusCode);
    }
}
