using MarketPlace.Domain.Common.Exceptions;
using MarketPlace.Domain.Orders.ValueObjects;
using MarketPlace.Domain.Payments;
using MarketPlace.Domain.Payments.Enums;
using MarketPlace.Domain.Payments.Events;

namespace MarketPlace.Domain.UnitTests.Payments;

public class PaymentTests
{
    [Fact]
    public void Create_ShouldInitializePendingPayment()
    {
        var orderId = OrderId.Create();
        var userId = Guid.NewGuid();

        var payment = Payment.Create(orderId, userId, 500m, PaymentMethod.Khalti);

        Assert.NotEqual(Guid.Empty, payment.Id.Value);
        Assert.Equal(orderId, payment.OrderId);
        Assert.Equal(userId, payment.UserId);
        Assert.Equal(500m, payment.Amount);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Equal(PaymentMethod.Khalti, payment.Method);
        Assert.Null(payment.ExternalReferenceId);
        Assert.Null(payment.TransactionId);
        Assert.Empty(payment.DomainEvents);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SetExternalReferenceId_EmptyOrWhitespace_ShouldThrowDomainException(string pidx)
    {
        var payment = CreatePendingPayment();

        Assert.Throws<DomainException>(() => payment.SetExternalReferenceId(pidx));
    }

    [Fact]
    public void SetExternalReferenceId_ValidValue_ShouldSetExternalReferenceId()
    {
        var payment = CreatePendingPayment();

        payment.SetExternalReferenceId("ORDER-PIDX-1");

        Assert.Equal("ORDER-PIDX-1", payment.ExternalReferenceId);
    }

    [Fact]
    public void MarkAsPaid_WhenPending_ShouldCompleteAndRaiseEvent()
    {
        var payment = CreatePendingPayment();
        payment.SetExternalReferenceId("ORDER-PIDX-1");

        payment.MarkAsPaid("TXN-123");

        Assert.Equal(PaymentStatus.Completed, payment.Status);
        Assert.Equal("TXN-123", payment.TransactionId);
        Assert.True(payment.PaidAt <= DateTime.UtcNow && payment.PaidAt > DateTime.UtcNow.AddMinutes(-1));
        var evt = Assert.IsType<PaymentPaidEvent>(Assert.Single(payment.DomainEvents));
        Assert.Equal(payment.Id, evt.PaymentId);
        Assert.Equal(payment.OrderId, evt.OrderId);
        Assert.Equal(payment.Amount, evt.Amount);
        Assert.Equal("TXN-123", evt.TransactionId);
    }

    [Fact]
    public void MarkAsPaid_WhenAlreadyPaid_ShouldThrowDomainException()
    {
        var payment = CreatePendingPayment();
        payment.MarkAsPaid("TXN-123");

        Assert.Throws<DomainException>(() => payment.MarkAsPaid("TXN-456"));
        Assert.Equal("TXN-123", payment.TransactionId);
    }

    [Fact]
    public void MarkAsFailed_WhenPending_ShouldSetFailed()
    {
        var payment = CreatePendingPayment();

        payment.MarkAsFailed();

        Assert.Equal(PaymentStatus.Failed, payment.Status);
        Assert.Null(payment.TransactionId);
    }

    [Fact]
    public void MarkAsFailed_WhenCompleted_ShouldThrowDomainException()
    {
        var payment = CreatePaidPayment();

        Assert.Throws<DomainException>(() => payment.MarkAsFailed());
        Assert.Equal(PaymentStatus.Completed, payment.Status);
    }

    [Fact]
    public void ResetForRetry_WhenFailed_ShouldSetPendingAndUpdateReferenceAndMethod()
    {
        var payment = CreatePendingPayment();
        payment.MarkAsFailed();

        payment.ResetForRetry("NEW-PIDX", PaymentMethod.ConnectIPS);

        Assert.Equal(PaymentStatus.Pending, payment.Status);
        Assert.Equal("NEW-PIDX", payment.ExternalReferenceId);
        Assert.Equal(PaymentMethod.ConnectIPS, payment.Method);
    }

    [Fact]
    public void ResetForRetry_WhenCompleted_ShouldThrowDomainException()
    {
        var payment = CreatePaidPayment();

        Assert.Throws<DomainException>(() => payment.ResetForRetry("NEW-PIDX", PaymentMethod.ConnectIPS));
        Assert.Equal(PaymentStatus.Completed, payment.Status);
    }

    [Fact]
    public void MarkAsRefundPending_WhenCompleted_ShouldSetRefundPending()
    {
        var payment = CreatePaidPayment();

        payment.MarkAsRefundPending();

        Assert.Equal(PaymentStatus.RefundPending, payment.Status);
    }

    [Fact]
    public void MarkAsRefundPending_WhenPending_ShouldThrowDomainException()
    {
        var payment = CreatePendingPayment();

        Assert.Throws<DomainException>(() => payment.MarkAsRefundPending());
        Assert.Equal(PaymentStatus.Pending, payment.Status);
    }

    [Fact]
    public void MarkAsRefunded_WhenRefundPending_ShouldRefundAndRaiseEvent()
    {
        var payment = CreatePaidPayment();
        payment.MarkAsRefundPending();

        var result = payment.MarkAsRefunded("REFUND-TXN-1");

        Assert.False(result.IsFailure);
        Assert.Equal(PaymentStatus.Refunded, payment.Status);
        Assert.Equal("REFUND-TXN-1", payment.RefundTransactionId);
        Assert.True(payment.RefundAt > DateTime.UtcNow.AddMinutes(-1));
        var evt = Assert.IsType<PaymentRefundedEvent>(Assert.Single(payment.DomainEvents));
        Assert.Equal(payment.Id, evt.PaymentId);
        Assert.Equal("REFUND-TXN-1", evt.RefundTransactionId);
    }

    [Fact]
    public void MarkAsRefunded_WhenOnlyCompleted_ShouldThrowDomainException()
    {
        var payment = CreatePaidPayment();

        Assert.Throws<DomainException>(() => payment.MarkAsRefunded("REFUND-TXN-1"));
        Assert.Equal(PaymentStatus.Completed, payment.Status);
        Assert.Empty(payment.DomainEvents);
    }

    private static Payment CreatePendingPayment() =>
        Payment.Create(OrderId.Create(), Guid.NewGuid(), 500m, PaymentMethod.Khalti);

    private static Payment CreatePaidPayment()
    {
        var payment = CreatePendingPayment();
        payment.MarkAsPaid("TXN-123");
        payment.ClearDomainEvents();
        return payment;
    }
}
