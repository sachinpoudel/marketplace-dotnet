using MarketPlace.Domain.Carts;
using MarketPlace.Domain.Carts.Entities;
using MarketPlace.Domain.Products.ValueObjects;

namespace MarketPlace.Domain.UnitTests.Carts;

public class CartTests
{
    [Fact]
    public void Create_ShouldInitializeEmptyCartForUser()
    {
        var userId = Guid.NewGuid();

        var cart = Cart.Create(userId);

        Assert.Equal(userId, cart.UserId);
        Assert.Empty(cart.Items);
        Assert.Equal(0, cart.CalculateTotalQuantity());
        Assert.Equal(0m, cart.CalculateTotalPrice());
    }

    [Fact]
    public void AddItem_NewProduct_ShouldAddItem()
    {
        var cart = Cart.Create(Guid.NewGuid());
        var productId = ProductId.Create();

        cart.AddItem(productId, 2, 50m);

        Assert.Single(cart.Items);
        Assert.Equal(2, cart.Items.Single().Quantity);
        Assert.Equal(100m, cart.CalculateTotalPrice());
    }

    [Fact]
    public void AddItem_ExistingProduct_ShouldAccumulateQuantity()
    {
        var cart = Cart.Create(Guid.NewGuid());
        var productId = ProductId.Create();

        cart.AddItem(productId, 2, 50m);
        cart.AddItem(productId, 3, 50m);

        Assert.Single(cart.Items);
        Assert.Equal(5, cart.Items.Single().Quantity);
        Assert.Equal(250m, cart.CalculateTotalPrice());
    }

    [Fact]
    public void ChangeQuantity_IncreaseWithinStock_ShouldUpdateQuantity()
    {
        var cart = Cart.Create(Guid.NewGuid());
        var productId = ProductId.Create();
        cart.AddItem(productId, 2, 20m);

        cart.ChangeQuantity(productId, 5, availableStock: 4);

        Assert.Equal(5, cart.Items.Single().Quantity);
    }

    [Fact]
    public void ChangeQuantity_IncreaseExceedingStock_ShouldThrowInvalidOperationException()
    {
        var cart = Cart.Create(Guid.NewGuid());
        var productId = ProductId.Create();
        cart.AddItem(productId, 2, 20m);

        Assert.Throws<InvalidOperationException>(() => cart.ChangeQuantity(productId, 6, availableStock: 3));
        Assert.Equal(2, cart.Items.Single().Quantity);
    }

    [Fact]
    public void ChangeQuantity_DecreaseToPositive_ShouldUpdateQuantity()
    {
        var cart = Cart.Create(Guid.NewGuid());
        var productId = ProductId.Create();
        cart.AddItem(productId, 5, 20m);

        cart.ChangeQuantity(productId, 2, availableStock: 0);

        Assert.Single(cart.Items);
        Assert.Equal(2, cart.Items.Single().Quantity);
    }

    [Fact]
    public void ChangeQuantity_DecreaseToZero_ShouldRemoveItem()
    {
        var cart = Cart.Create(Guid.NewGuid());
        var productId = ProductId.Create();
        cart.AddItem(productId, 3, 20m);

        cart.ChangeQuantity(productId, 0, availableStock: 0);

        Assert.Empty(cart.Items);
    }

    [Fact]
    public void ChangeQuantity_NegativeQuantity_ShouldThrowInvalidOperationException()
    {
        var cart = Cart.Create(Guid.NewGuid());
        var productId = ProductId.Create();
        cart.AddItem(productId, 3, 20m);

        Assert.Throws<InvalidOperationException>(() => cart.ChangeQuantity(productId, -1, availableStock: 10));
        Assert.Equal(3, cart.Items.Single().Quantity);
    }

    [Fact]
    public void ChangeQuantity_MissingItem_ShouldThrowInvalidOperationException()
    {
        var cart = Cart.Create(Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(() =>
            cart.ChangeQuantity(ProductId.Create(), 1, availableStock: 10));
    }

    [Fact]
    public void RemoveItem_ShouldRemoveOnlyTargetItem()
    {
        var cart = Cart.Create(Guid.NewGuid());
        cart.AddItem(ProductId.Create(), 1, 10m);
        var keepProduct = ProductId.Create();
        cart.AddItem(keepProduct, 2, 20m);
        var targetId = cart.Items.First(i => i.ProductId != keepProduct).Id;

        cart.RemoveItem(targetId);

        Assert.Single(cart.Items);
        Assert.Equal(keepProduct, cart.Items.Single().ProductId);
    }

    [Fact]
    public void RemoveItems_ShouldRemoveMatchingIds()
    {
        var cart = Cart.Create(Guid.NewGuid());
        cart.AddItem(ProductId.Create(), 1, 10m);
        cart.AddItem(ProductId.Create(), 2, 20m);
        cart.AddItem(ProductId.Create(), 3, 30m);

        var idsToRemove = cart.Items.Take(2).Select(i => i.Id).ToList();
        cart.RemoveItems(idsToRemove);

        Assert.Single(cart.Items);
        Assert.Equal(3, cart.Items.Single().Quantity);
    }

    [Fact]
    public void ClearCart_ShouldRemoveAllItems()
    {
        var cart = Cart.Create(Guid.NewGuid());
        cart.AddItem(ProductId.Create(), 1, 10m);
        cart.AddItem(ProductId.Create(), 2, 20m);

        cart.ClearCart();

        Assert.Empty(cart.Items);
    }

    [Fact]
    public void CartItemEquality_ShouldBeBasedOnId()
    {
        var itemId = CartItemId.Create();
        var productId = ProductId.Create();
        var itemA = CartItem.Create(productId, 1, 10m);
        var itemB = CartItem.Create(productId, 1, 10m);

        Assert.NotEqual(itemA, itemB);
        Assert.NotEqual(itemA.Id, itemId);
    }
}
