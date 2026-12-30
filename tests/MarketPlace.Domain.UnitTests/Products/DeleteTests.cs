using MarketPlace.Domain.Categories.ValueObjects;
using MarketPlace.Domain.Common.Exceptions;
using MarketPlace.Domain.Common.ValueObjects;
using MarketPlace.Domain.Products.Entities;
using MarketPlace.Domain.Vendors.ValueObjects;

namespace MarketPlace.Domain.UnitTests.Products;

public class DeleteTests
{
    [Fact]
    public void DeleteProduct_ShouldMarkAsDeleted()
    {
        var product = CreateValidProduct();
        product.ReduceStock(product.StockQuantity);
        product.Delete();
        Assert.True(product.IsDeleted);
        Assert.NotNull(product.DeletedOnUtc);
    }
    [Fact]
    public void DeleteProduct_WhenAlreadyDeleted_ShouldThrowException()
    {
        var product = CreateValidProduct();
        product.ReduceStock(product.StockQuantity);
        product.Delete();
        var deletedOnUtc = product.DeletedOnUtc;

        Assert.Throws<DomainException>(() => product.Delete());
        Assert.True(product.IsDeleted);
        Assert.Equal(deletedOnUtc, product.DeletedOnUtc);
    }

    [Fact]
    public void DeleteProduct_WithStockGreaterThanZero_ShouldThrowException()
    {
        var product = CreateValidProduct();
      
        Assert.Throws<DomainException>(() => product.Delete());
    }

    private static Product CreateValidProduct()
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

        return result.Value;
    }
}
