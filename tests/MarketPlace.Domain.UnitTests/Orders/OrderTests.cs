using MarketPlace.Domain.Common.Exceptions;
using MarketPlace.Domain.Orders.Entities;
using MarketPlace.Domain.Orders.Enums;
using MarketPlace.Domain.Orders.Events;
using MarketPlace.Domain.Orders.ValueObjects;
using MarketPlace.Domain.Products.ValueObjects;
using MarketPlace.Domain.Vendors.ValueObjects;

namespace MarketPlace.Domain.UnitTests.Orders;

public class OrderTests
{
    [Fact]
    public void Create_ShouldInitializePendingOrderWithActiveReservation()
    {
        var userId = Guid.NewGuid();
        var address = CreateAddress();

        var order = Order.Create(userId, address);

        Assert.NotEqual(Guid.Empty, order.Id.Value);
        Assert.Equal(userId, order.UserId);
        Assert.Equal(address, order.ShippingAddress);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(OrderReservationStatus.Active, order.ReservationStatus);
        Assert.Equal(0m, order.SubTotal);
        Assert.Equal(0m, order.TotalAmount);
        Assert.False(order.StockRestored);
        Assert.NotNull(order.ReservationExpiresAt);
        Assert.True(order.ReservationExpiresAt > DateTime.UtcNow.AddMinutes(10));
        Assert.Empty(order.Items);
    }

    [Fact]
    public void AddItem_NewProduct_ShouldAddItemAndRecalculateTotals()
    {
        var order = CreateValidOrder();
        var productId = ProductId.Create();
        var vendorId = VendorId.Create(Guid.NewGuid());

        order.AddItem(productId, 2, "Laptop", 1000m, vendorId);

        Assert.Single(order.Items);
        Assert.Equal(2, order.Items.Single().Quantity);
        Assert.Equal(2000m, order.SubTotal);
        Assert.Equal(2000m, order.TotalAmount);
    }

    [Fact]
    public void AddItem_ExistingProduct_ShouldIncreaseQuantityInsteadOfDuplicating()
    {
        var order = CreateValidOrder();
        var productId = ProductId.Create();
        var vendorId = VendorId.Create(Guid.NewGuid());

        order.AddItem(productId, 2, "Laptop", 100m, vendorId);
        order.AddItem(productId, 3, "Laptop", 100m, vendorId);

        Assert.Single(order.Items);
        Assert.Equal(5, order.Items.Single().Quantity);
        Assert.Equal(500m, order.SubTotal);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_InvalidQuantity_ShouldThrowDomainException(int quantity)
    {
        var order = CreateValidOrder();

        Assert.Throws<DomainException>(() =>
            order.AddItem(ProductId.Create(), quantity, "Laptop", 100m, VendorId.Create(Guid.NewGuid())));
    }

    [Fact]
    public void AddItem_NegativePrice_ShouldThrowDomainException()
    {
        var order = CreateValidOrder();

        Assert.Throws<DomainException>(() =>
            order.AddItem(ProductId.Create(), 1, "Laptop", -1m, VendorId.Create(Guid.NewGuid())));
    }

    [Fact]
    public void AddItem_WhenOrderNotPending_ShouldThrowDomainException()
    {
        var order = CreateConfirmedOrder();

        Assert.Throws<DomainException>(() =>
            order.AddItem(ProductId.Create(), 1, "Mouse", 50m, VendorId.Create(Guid.NewGuid())));
    }

    [Fact]
    public void RemoveItem_ExistingItem_ShouldRemoveAndRecalculateTotals()
    {
        var order = CreateValidOrder();
        var productId = ProductId.Create();
        order.AddItem(productId, 2, "Laptop", 100m, VendorId.Create(Guid.NewGuid()));
        order.AddItem(ProductId.Create(), 1, "Mouse", 50m, VendorId.Create(Guid.NewGuid()));

        order.RemoveItem(productId);

        Assert.Single(order.Items);
        Assert.Equal(50m, order.SubTotal);
        Assert.Equal(50m, order.TotalAmount);
    }

    [Fact]
    public void RemoveItem_MissingItem_ShouldThrowDomainException()
    {
        var order = CreateValidOrder();

        Assert.Throws<DomainException>(() => order.RemoveItem(ProductId.Create()));
    }

    [Fact]
    public void ChangeItemQuantity_ShouldUpdateQuantityAndTotals()
    {
        var order = CreateValidOrder();
        var productId = ProductId.Create();
        order.AddItem(productId, 2, "Laptop", 100m, VendorId.Create(Guid.NewGuid()));

        order.ChangeItemQuantity(productId, 5);

        Assert.Equal(5, order.Items.Single().Quantity);
        Assert.Equal(500m, order.SubTotal);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void ChangeItemQuantity_InvalidQuantity_ShouldThrowDomainException(int quantity)
    {
        var order = CreateValidOrder();
        var productId = ProductId.Create();
        order.AddItem(productId, 2, "Laptop", 100m, VendorId.Create(Guid.NewGuid()));

        Assert.Throws<DomainException>(() => order.ChangeItemQuantity(productId, quantity));
    }

    [Fact]
    public void SetShippingCost_And_ApplyDiscount_ShouldRecalculateTotalAmount()
    {
        var order = CreateValidOrder();
        order.AddItem(ProductId.Create(), 2, "Laptop", 500m, VendorId.Create(Guid.NewGuid()));

        order.SetShippingCost(50m);
        order.ApplyDiscount(100m);

        Assert.Equal(1000m, order.SubTotal);
        Assert.Equal(50m, order.ShippingCost);
        Assert.Equal(100m, order.DiscountAmount);
        Assert.Equal(950m, order.TotalAmount);
    }

    [Fact]
    public void ApplyDiscount_GreaterThanSubTotal_ShouldThrowDomainException()
    {
        var order = CreateValidOrder();
        order.AddItem(ProductId.Create(), 1, "Laptop", 100m, VendorId.Create(Guid.NewGuid()));

        Assert.Throws<DomainException>(() => order.ApplyDiscount(150m));
    }

    [Fact]
    public void SetShippingCost_WhenNotPending_ShouldThrowDomainException()
    {
        var order = CreateConfirmedOrder();

        Assert.Throws<DomainException>(() => order.SetShippingCost(10m));
    }

    [Fact]
    public void Confirm_WhenReservationConsumedAndItemsExist_ShouldConfirmAndRaiseEvent()
    {
        var order = CreateValidOrder();
        order.AddItem(ProductId.Create(), 1, "Laptop", 100m, VendorId.Create(Guid.NewGuid()));
        Assert.False(order.ConsumeReservation().IsFailure);

        var result = order.Confirm();

        Assert.False(result.IsFailure);
        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.NotNull(order.UpdatedAt);
        var evt = Assert.IsType<OrderPlacedEvent>(Assert.Single(order.DomainEvents));
        Assert.Equal(order.Id, evt.OrderId);
    }

    [Fact]
    public void Confirm_WithoutConsumedReservation_ShouldReturnFailure()
    {
        var order = CreateValidOrder();
        order.AddItem(ProductId.Create(), 1, "Laptop", 100m, VendorId.Create(Guid.NewGuid()));

        var result = order.Confirm();

        Assert.True(result.IsFailure);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Empty(order.DomainEvents);
    }

    [Fact]
    public void Confirm_EmptyOrder_ShouldThrowDomainException()
    {
        var order = CreateValidOrder();
        Assert.False(order.ConsumeReservation().IsFailure);

        Assert.Throws<DomainException>(() => order.Confirm());
    }

    [Fact]
    public void Confirm_WhenAlreadyConfirmed_ShouldThrowDomainException()
    {
        var order = CreateConfirmedOrder();

        Assert.Throws<DomainException>(() => order.Confirm());
    }

    [Fact]
    public void FulfillmentTransitions_FollowExpectedOrderStateMachine()
    {
        var order = CreateConfirmedOrder();

        order.StartProcessing();
        Assert.Equal(OrderStatus.Processing, order.Status);

        order.MarkAsShipped();
        Assert.Equal(OrderStatus.Shipped, order.Status);

        order.MarkAsDelivered();
        Assert.Equal(OrderStatus.Delivered, order.Status);
    }

    [Fact]
    public void FulfillmentTransitions_OutOfOrder_ShouldThrowDomainException()
    {
        var order = CreateValidOrder();
        Assert.Throws<DomainException>(() => order.StartProcessing());
        Assert.Throws<DomainException>(() => order.MarkAsShipped());
        Assert.Throws<DomainException>(() => order.MarkAsDelivered());

        var confirmed = CreateConfirmedOrder();
        Assert.Throws<DomainException>(() => confirmed.MarkAsDelivered());
    }

    [Fact]
    public void Cancel_PendingOrder_ShouldCancelAndRaiseEvent()
    {
        var order = CreateValidOrder();

        var result = order.Cancel();

        Assert.False(result.IsFailure);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.NotEqual(default, order.CancelledAt);
        var evt = Assert.IsType<OrderCancelledEvent>(Assert.Single(order.DomainEvents));
        Assert.Equal(order.Id, evt.OrderId);
        Assert.Equal(order.UserId, evt.UserId);
    }

    [Fact]
    public void Cancel_ShippedOrder_ShouldThrowDomainException()
    {
        var order = CreateConfirmedOrder();
        order.StartProcessing();
        order.MarkAsShipped();

        Assert.Throws<DomainException>(() => order.Cancel());
    }

    [Theory]
    [InlineData(OrderReservationStatus.Active)]
    [InlineData(OrderReservationStatus.Released)]
    [InlineData(OrderReservationStatus.Consumed)]
    public void ConsumeReservation_OnlyAllowedFromActive(OrderReservationStatus initialStatus)
    {
        var order = CreateValidOrder();
        if (initialStatus == OrderReservationStatus.Released)
            Assert.False(order.ReleaseReservation().IsFailure);
        else if (initialStatus == OrderReservationStatus.Consumed)
            Assert.False(order.ConsumeReservation().IsFailure);

        var result = order.ConsumeReservation();

        Assert.Equal(initialStatus == OrderReservationStatus.Active, !result.IsFailure);
        Assert.Equal(
            initialStatus == OrderReservationStatus.Active ? OrderReservationStatus.Consumed : initialStatus,
            order.ReservationStatus);
    }

    [Fact]
    public void ReleaseReservation_WhenConsumed_ShouldReturnFailure()
    {
        var order = CreateValidOrder();
        Assert.False(order.ConsumeReservation().IsFailure);

        var result = order.ReleaseReservation();

        Assert.True(result.IsFailure);
        Assert.Equal(OrderReservationStatus.Consumed, order.ReservationStatus);
    }

    [Fact]
    public void RestoreStock_ShouldBeIdempotent()
    {
        var order = CreateValidOrder();

        Assert.False(order.RestoreStock().IsFailure);
        Assert.True(order.StockRestored);
        Assert.False(order.RestoreStock().IsFailure);
        Assert.True(order.StockRestored);
    }

    private static Order CreateValidOrder() => Order.Create(Guid.NewGuid(), CreateAddress());

    private static Order CreateConfirmedOrder()
    {
        var order = CreateValidOrder();
        order.AddItem(ProductId.Create(), 2, "Laptop", 100m, VendorId.Create(Guid.NewGuid()));
        order.ConsumeReservation();
        Assert.False(order.Confirm().IsFailure);
        order.ClearDomainEvents();
        return order;
    }

    private static ShippingAddress CreateAddress() =>
        ShippingAddress.Create("John Doe", "Street 1", "Apt 2", "Kathmandu", "Bagmati", "9800000000");
}
