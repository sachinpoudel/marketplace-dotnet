using MarketPlace.Domain.Categories.ValueObjects;
using MarketPlace.Domain.Common.ResultPattern;
using MarketPlace.Domain.Common.ValueObjects;
using MarketPlace.Domain.Products.Entities;
using MarketPlace.Domain.Vendors.ValueObjects;
using MarketPlace.Infrastructure.IntegrationTests.Fixtures;
using MarketPlace.Infrastructure.Persistence;
using MarketPlace.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.IntegrationTests.Products;

public class ProductRepositoryTests(PostgresFixture fixture) : IClassFixture<PostgresFixture>
{
    [Fact]
    public async Task AddAsync_ShouldPersistProductToDatabase()
    {
        var context = CreateDbContext(fixture.ConnectionString);
        var repository = new ProductRepository(context);
        var productResult = CreateTestProduct();
        await repository.AddAsync(productResult.Value);
        await context.SaveChangesAsync();

        var savedProduct = await context
            .Set<Product>() 
            .FirstOrDefaultAsync(p => p.Id == productResult.Value.Id);
        Assert.NotNull(savedProduct);
        Assert.Equal(productResult.Value.Name, savedProduct!.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnProductFromDatabase()
    {
        var context = CreateDbContext(fixture.ConnectionString);
        var repository = new ProductRepository(context);
        var productResult = CreateTestProduct();
        await repository.AddAsync(productResult.Value);
        await context.SaveChangesAsync();

        var getProduct = await repository.GetByIdAsync(productResult.Value.Id);
        Assert.NotNull(getProduct);
        Assert.Equal(productResult.Value.Name, getProduct!.Name);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateProductInDatabase()
    {
        var context = CreateDbContext(fixture.ConnectionString);
        var repository = new ProductRepository(context);
        var productResult = CreateTestProduct();
        await repository.AddAsync(productResult.Value);



        await context.SaveChangesAsync();
        var productToUpdate = await repository.GetByIdAsync(productResult.Value.Id);
        productToUpdate.UpdateDetails(
            "Updated Laptop",
            "Updated description",
            1500m,
            20,
            new List<string> { "Gaming", "Electronics" }
        );
        await context.SaveChangesAsync();
        var updatedProduct = await repository.GetByIdAsync(productResult.Value.Id);
        Assert.NotNull(updatedProduct);
        Assert.Equal("Updated Laptop", updatedProduct!.Name);
        Assert.Equal("Updated description", updatedProduct.Description);
    }

    private static Result<Product> CreateTestProduct()
    {
        var result = Product.Create(
            "Laptop",
            "Gaming laptop",
            1000m,
            10,
            "LAP-001",
            new List<Img>(),
            new List<Tag>(),
            VendorId.Create(),
            new List<CategoryId>()
        );

        return result;
    }

    private static ApplicationDbContext CreateDbContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        var context = new ApplicationDbContext(options);
        context.Database.MigrateAsync();

        return context;
    }
}
