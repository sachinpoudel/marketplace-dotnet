using MaketPlace.Application.Common.Interfaces.UnitOfWork;
using MarketPlace.Application.Common.Interfaces.PaymentGateway;
using MarketPlace.Application.Common.Interfaces.PaymentGateway.Enums;
using MarketPlace.Application.Common.Interfaces.PaymentGateway.Models;
using MarketPlace.Application.Common.Interfaces.Repositories;
using MarketPlace.Application.Features.Khalti.Command;
using MarketPlace.Domain.Orders.Entities;
using MarketPlace.Domain.Orders.ValueObjects;
using MarketPlace.Domain.Payments;
using MarketPlace.Domain.Payments.Enums;
using Microsoft.Extensions.Logging;
using Moq;

namespace MarketPlace.Application.UnitTests.Khalti;

public class VerifyKhaltiPaymentCommandHandlerTests
{
    private const string Pidx = "pidx-123";
    private const decimal Amount = 250m;

    private readonly Mock<IPaymentRepository> _paymentRepository = new();
    private readonly Mock<IOrderRepository> _orderRepository = new();
    private readonly Mock<IPaymentGateway> _paymentGateway = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public async Task Handle_WhenCompletedAndValid_MarksPaymentPaidOnce()
    {
        var payment = CreatePendingPayment();
        var order = CreateOrder(payment);
        SetupEntities(payment, order);
        SetupVerification(
            new PaymentVerifyResponse(
                true,
                Amount,
                "txn-1",
                Pidx,
                null!,
                GatewayPaymentStatus.Completed
            )
        );

        var result = await CreateHandler().Handle(
            new VerifyKhaltiPaymentCommand(Pidx, payment.OrderId.Value),
            CancellationToken.None
        );

        Assert.True(result.IsSuccess);
        Assert.Equal(PaymentStatus.Completed, payment.Status);
        Assert.Equal("txn-1", payment.TransactionId);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenPaymentAlreadyCompleted_IsIdempotent()
    {
        var payment = CreatePendingPayment();
        payment.MarkAsPaid("txn-existing");
        var order = CreateOrder(payment);
        SetupEntities(payment, order);

        var result = await CreateHandler().Handle(
            new VerifyKhaltiPaymentCommand(Pidx),
            CancellationToken.None
        );

        Assert.True(result.IsSuccess);
        _paymentGateway.Verify(
            x => x.VerifyPaymentAsync(It.IsAny<PaymentVerifyRequest>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenLookupInconclusive_DoesNotMutateOrFailPayment()
    {
        var payment = CreatePendingPayment();
        var order = CreateOrder(payment);
        SetupEntities(payment, order);
        SetupVerification(
            new PaymentVerifyResponse(
                false,
                0,
                null!,
                null!,
                "gateway timeout",
                GatewayPaymentStatus.Unknown
            )
        );

        var result = await CreateHandler().Handle(
            new VerifyKhaltiPaymentCommand(Pidx),
            CancellationToken.None
        );

        Assert.True(result.IsFailure);
        Assert.Equal("Payment.Inconclusive", result.Error.Title);
        Assert.Equal(PaymentStatus.Pending, payment.Status);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenGatewayDefinitivelyExpired_MarksPaymentFailed()
    {
        var payment = CreatePendingPayment();
        var order = CreateOrder(payment);
        SetupEntities(payment, order);
        SetupVerification(
            new PaymentVerifyResponse(
                true,
                0,
                null!,
                Pidx,
                null!,
                GatewayPaymentStatus.Expired
            )
        );

        var result = await CreateHandler().Handle(
            new VerifyKhaltiPaymentCommand(Pidx),
            CancellationToken.None
        );

        Assert.True(result.IsFailure);
        Assert.Equal(PaymentStatus.Failed, payment.Status);
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCallbackOrderIdMismatch_DoesNotCallGateway()
    {
        var payment = CreatePendingPayment();
        var order = CreateOrder(payment);
        SetupEntities(payment, order);

        var result = await CreateHandler().Handle(
            new VerifyKhaltiPaymentCommand(Pidx, Guid.NewGuid()),
            CancellationToken.None
        );

        Assert.True(result.IsFailure);
        Assert.Equal("Payment.ReferenceMismatch", result.Error.Title);
        _paymentGateway.Verify(
            x => x.VerifyPaymentAsync(It.IsAny<PaymentVerifyRequest>(), It.IsAny<CancellationToken>()),
            Times.Never
        );
        _unitOfWork.Verify(x => x.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private VerifyKhaltiPaymentCommandHandler CreateHandler() =>
        new(
            _paymentRepository.Object,
            _orderRepository.Object,
            _paymentGateway.Object,
            _unitOfWork.Object,
            Mock.Of<ILogger<VerifyKhaltiPaymentCommandHandler>>()
        );

    private void SetupEntities(Payment payment, Order order)
    {
        _paymentRepository
            .Setup(x => x.GetPaymentByExternalReferenceIdAsync(Pidx, It.IsAny<CancellationToken>()))
            .ReturnsAsync(payment);
        _orderRepository
            .Setup(x => x.GetOrderByIdAsync(payment.OrderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);
    }

    private void SetupVerification(PaymentVerifyResponse response) =>
        _paymentGateway
            .Setup(x => x.VerifyPaymentAsync(It.IsAny<PaymentVerifyRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

    private static Payment CreatePendingPayment()
    {
        var orderId = Domain.Orders.ValueObjects.OrderId.Create();
        var payment = Payment.Create(orderId, Guid.NewGuid(), Amount, PaymentMethod.Khalti);
        payment.SetExternalReferenceId(Pidx);
        return payment;
    }

    private static Order CreateOrder(Payment payment) =>
        new(
            payment.OrderId,
            payment.UserId,
            ShippingAddress.Create("Test User", "Line 1", "", "City", "State", "9800000000"),
            DateTime.UtcNow.AddMinutes(15)
        );
}
