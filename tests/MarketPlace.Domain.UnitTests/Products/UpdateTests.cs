using MarketPlace.Domain.Categories.ValueObjects;
using MarketPlace.Domain.Common.Exceptions;
using MarketPlace.Domain.Common.ValueObjects;
using MarketPlace.Domain.Products.Entities;
using MarketPlace.Domain.Vendors.ValueObjects;

namespace MarketPlace.Domain.UnitTests.Products;

public class UpdateTests
{
    [Fact]
    public void UpdateDetails_WithValidData_ShouldUpdateProperties()
    {
        var product = CreateValidProduct();

        // Act
        product.UpdateDetails(
            "Updated Laptop",
            "Updated description",
            1500m,
            20,
            new List<string> { "Gaming", "Electronics" }
        );

        // Assert
        Assert.Equal("Updated Laptop", product.Name);
        Assert.Equal("Updated description", product.Description);
        Assert.Equal(1500m, product.Price);
        Assert.Equal(20, product.StockQuantity);
        Assert.Equal(2, product.Tags.Count);
    }

    [Fact]
    public void UpdateDetails_WithInvalidData_ShouldThrowException()
    {
        var product = CreateValidProduct();

        // Act & Assert
        Assert.Throws<DomainException>(() =>
            product.UpdateDetails(
                "",
                "Updated description",
                1500m,
                20,
                new List<string> { "Gaming", "Electronics" }
            )
        );

        Assert.Throws<DomainException>(() =>
            product.UpdateDetails(
                "Updated Laptop",
                "Updated description",
                -100m,
                20,
                new List<string> { "Gaming", "Electronics" }
            )
        );

        Assert.Throws<DomainException>(() =>
            product.UpdateDetails(
                "Updated Laptop",
                "Updated description",
                1500m,
                -5, 
                new List<string> { "Gaming", "Electronics" }
            )
        );
    }

    [Fact]
    public void UpdateImages_ShouldUpdateImageList()
    {
        var product = CreateValidProduct();
        var img = new List<Img>
        {
            new Img("https://example.com/images/laptop1.jpg"),
            new Img("https://example.com/images/laptop2.jpg"),
        };

        // Act
        product.UpdateImages(img);

        // Assert
        Assert.Equal(2, product.Images.Count);
        Assert.Equal("https://example.com/images/laptop1.jpg", product.Images.First().Url);
        Assert.Equal("https://example.com/images/laptop2.jpg", product.Images.Last().Url);
    }
 [Fact]
 public void UpdateImages_WithEmptyList_ShouldClearImages()
    {
        var product = CreateValidProduct();
        var img = new List<Img>
        {
            new Img("https://example.com/images/laptop1.jpg"),
            new Img("https://example.com/images/laptop2.jpg"),
        };

        // Act
        product.UpdateImages(img);
        product.UpdateImages(new List<Img>()); // Clear images

        // Assert
        Assert.Empty(product.Images);
    }
    [Fact]
    public void UpdateDetails_ShouldUpdateUpdatedAt()
    {
        var product = CreateValidProduct();
        var originalUpdatedAt = product.UpdatedAt;

        // Act
        product.UpdateDetails(
            "Updated Laptop",
            "Updated description",
            1500m,
            20,
            new List<string> { "Gaming", "Electronics" }
        );

        // Assert
        Assert.True(product.UpdatedAt > originalUpdatedAt);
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
