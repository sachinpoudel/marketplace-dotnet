using MarketPlace.Domain.Categories.ValueObjects;
using MarketPlace.Domain.Common.Exceptions;
using MarketPlace.Domain.Common.ValueObjects;
using MarketPlace.Domain.Products.Entities;
using MarketPlace.Domain.Vendors.ValueObjects;

namespace MarketPlace.Domain.UnitTests.Products;

public class CreateTests
{
    [Fact]
    public void Create_WithValidData_ShouldReturnSuccess()
    {
        //arrange
        var name = "Laptop";
        var description = "A high-performance laptop for gaming and work.";
        var price = 1500.00m;
        var stockQuantity = 10;
        var sku = "LAP12345";

        var images = new List<Img>
        {
            new Img("https://example.com/images/laptop1.jpg"),
            new Img("https://example.com/images/laptop2.jpg"),
        };
        var tags = new List<Tag>
        {
            Tag.Create("Electronics"),
            Tag.Create("Computers"),
        };
        var vendorId = VendorId.Create(Guid.NewGuid());
        var categoryIds = new List<CategoryId>
        {
            CategoryId.Create(Guid.NewGuid()),
            CategoryId.Create(Guid.NewGuid()),
        };

        var product = Product.Create(
            name,
            description,
            price,
            stockQuantity,
            sku,
            images,
            tags,
            vendorId,
            categoryIds
        );

        Assert.True(product.IsSuccess);
        Assert.Equal(name, product.Value.Name);
        Assert.Equal(price, product.Value.Price);
        Assert.Equal(stockQuantity, product.Value.StockQuantity);
        Assert.Equal(sku, product.Value.Sku);
        Assert.Equal(images, product.Value.Images);
        Assert.Equal(tags, product.Value.Tags);
        Assert.Equal(vendorId, product.Value.VendorId);
        Assert.Equal(categoryIds, product.Value.CategoryIds);
    }


    [Fact]
    public void Create_WithInvalidData_ShouldReturnFailure()
    {
        //arrange
        var name = ""; // Invalid name
        var description = "A high-performance laptop for gaming and work.";
        var price = -1500.00m; // Invalid price
        var stockQuantity = -10; // Invalid stock quantity
        var sku = ""; // Invalid SKU

        var images = new List<Img>
        {
            new Img("https://example.com/images/laptop1.jpg"),
            new Img("https://example.com/images/laptop2.jpg"),
        };
        var tags = new List<Tag>
        {
            Tag.Create("Electronics"),
            Tag.Create("Computers"),
        };
        var vendorId = VendorId.Create(Guid.NewGuid());
        var categoryIds = new List<CategoryId>
        {
            CategoryId.Create(Guid.NewGuid()),
            CategoryId.Create(Guid.NewGuid()),
        };

        var product = Product.Create(
            name,
            description,
            price,
            stockQuantity,
            sku,
            images,
            tags,
            vendorId,
            categoryIds
        );

        Assert.True(product.IsFailure);
    }
    [Fact]
    public void Create_WithEmptyImages_ShouldReturnSuccess()
    {
        //arrange
        var name = "Laptop";
        var description = "A high-performance laptop for gaming and work.";
        var price = 1500.00m;
        var stockQuantity = 10;
        var sku = "LAP12345";

        var images = new List<Img>(); // Empty images list
        var tags = new List<Tag>
        {
            Tag.Create("Electronics"),
            Tag.Create("Computers"),
        };
        var vendorId = VendorId.Create(Guid.NewGuid());
        var categoryIds = new List<CategoryId>
        {
            CategoryId.Create(Guid.NewGuid()),
            CategoryId.Create(Guid.NewGuid()),
        };

        var product = Product.Create(
            name,
            description,
            price,
            stockQuantity,
            sku,
            images,
            tags,
            vendorId,
            categoryIds
        );

        Assert.True(product.IsSuccess);
        Assert.Empty(product.Value.Images);
    } 

}
