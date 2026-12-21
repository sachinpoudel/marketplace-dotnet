using MarketPlace.Domain.Categories.ValueObjects;
using MarketPlace.Domain.Common.Exceptions;
using MarketPlace.Domain.Common.ValueObjects;
using MarketPlace.Domain.Products.Entities;
using MarketPlace.Domain.Vendors.ValueObjects;

namespace MarketPlace.Domain.UnitTests.Products;

public class StockTests
{
    [Fact]
    public void AdjustStock_WithValidQuantity_ShouldUpdateStockQuantity()
    {
        var product = CreateValidProduct();
        product.AdjustStock(20);
        Assert.Equal(30, product.StockQuantity);
    }

    [Fact]
    public void AdjustStock_WithNegativeQuantity_ShouldThrowException()
    {
        var product = CreateValidProduct();
        Assert.Throws<ArgumentException>(() => product.AdjustStock(-5));
    }

    [Fact]
    public void ReserveStock_WithValidQuantity_ShouldUpdateReservedStockQuantity()
    {
        var product = CreateValidProduct();
        product.ReserveStock(5);
        Assert.Equal(5, product.ReservedStockQuantity);
    }

    [Fact]
    public void ReserveStock_WithExceedingQuantity_ShouldThrowException()
    {
        var product = CreateValidProduct();
        Assert.Throws<DomainException>(() => product.ReserveStock(15));
    }

    [Fact]
    public void ReserveStock_WithNegativeQuantity_ShouldThrowException()
    {
        var product = CreateValidProduct();
        Assert.Throws<ArgumentException>(() => product.ReserveStock(-5));
    }

    [Fact]
    public void CommitReservedStock_WithInvalidQuantity_ShouldThrowException()
    {
        var product = CreateValidProduct();
        product.ReserveStock(5);
        Assert.Throws<DomainException>(() => product.CommitReservedStock(10));
    }

    [Fact]
    public void CommitReservedStock_WithValidQuantity_ShouldUpdateStockQuantities()
    {
        var product = CreateValidProduct();
        product.ReserveStock(5);
        product.CommitReservedStock(5);
        Assert.Equal(5, product.StockQuantity);
        Assert.Equal(0, product.ReservedStockQuantity);
    }

    [Fact]
    public void ReleaseReservedStock_WithInvalidQuantity_ShouldThrowException()
    {
        var product = CreateValidProduct();
        product.ReserveStock(5);
        Assert.Throws<DomainException>(() => product.ReleaseReservedStock(10));
    }

    [Fact]
    public void ReleaseReservedStock_WithValidQuantity_ShouldUpdateReservedStockQuantity()
    {
        var product = CreateValidProduct();
        product.ReserveStock(5);
        product.ReleaseReservedStock(5);
        Assert.Equal(0, product.ReservedStockQuantity);
    }

    [Fact]
    public void ReduceStock_WithValidQuantity_ShouldUpdateStockQuantity()
    {
        var product = CreateValidProduct();
        product.ReduceStock(5);
        Assert.Equal(5, product.StockQuantity);
    }

    [Fact]
    public void ReduceStock_WithInvalidQuantity_ShouldThrowException()
    {
        var product = CreateValidProduct();
        Assert.Throws<DomainException>(() => product.ReduceStock(-5));
    }

    [Fact]
    public void ReduceStock_WithExceedingQuantity_ShouldThrowException()
    {
        var product = CreateValidProduct();
        Assert.Throws<DomainException>(() => product.ReduceStock(15));
    }

    [Fact]
    public void ReStock_WithValidQuantity_ShouldUpdateStockQuantity()
    {
        var product = CreateValidProduct();
        product.ReStock(10);
        Assert.Equal(20, product.StockQuantity);
    }

    [Fact]
    public void ReStock_WithInvalidQuantity_ShouldThrowException()
    {
        var product = CreateValidProduct();
        Assert.Throws<DomainException>(() => product.ReStock(-5));
    }

    [Fact]
    public void ReStock_WithZeroQuantity_ShouldThrowException()
    {
        var product = CreateValidProduct();
        Assert.Throws<DomainException>(() => product.ReStock(0));
    }

    [Fact]
    public void IncreaseStock_WithValidQuantity_ShouldUpdateStockQuantity()
    {
        var product = CreateValidProduct();
        product.IncreaseStock(10);
        Assert.Equal(20, product.StockQuantity);
    }

    [Fact]
    public void IncreaseStock_WithInvalidQuantity_ShouldThrowException()
    {
        var product = CreateValidProduct();
        Assert.Throws<DomainException>(() => product.IncreaseStock(-5));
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
