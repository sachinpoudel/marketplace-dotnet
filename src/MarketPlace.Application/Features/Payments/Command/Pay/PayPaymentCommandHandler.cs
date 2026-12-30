using MaketPlace.Application.Common.Interfaces.UnitOfWork;
using MarketPlace.Application.Common.Interfaces.Auth;
using MarketPlace.Application.Common.Interfaces.PaymentGateway;
using MarketPlace.Application.Common.Interfaces.PaymentGateway.Enums;
using MarketPlace.Application.Common.Interfaces.PaymentGateway.Models;
using MarketPlace.Application.Common.Interfaces.Repositories;
using MarketPlace.Application.Features.Payments.Dtos;
using MarketPlace.Domain.Common.BaseErrors.Errors;
using MarketPlace.Domain.Common.ResultPattern;
using MarketPlace.Domain.Orders.Enums;
using MarketPlace.Domain.Orders.ValueObjects;
using MarketPlace.Domain.Payments.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace MarketPlace.Application.Features.Payments.Command.Pay;

public class PayPaymentCommandHandler(
    ICurrentUser currentUser,
    IPaymentRepository paymentRepository,
    IUnitOfWork unitOfWork,
    IPaymentGateway paymentGateway,
    IOrderRepository orderRepository,
    ILogger<PayPaymentCommandHandler> logger
) : IRequestHandler<PayPaymentCommand, Result<PayPaymentDto>>
{
    public async Task<Result<PayPaymentDto>> Handle(
        PayPaymentCommand request,
        CancellationToken cancellationToken
    )
    {
        var payment = await paymentRepository.GetPaymentByOrderIdAsync(
            OrderId.Create(request.OrderId),
            cancellationToken
        );
        if (payment is null)
            return Result<PayPaymentDto>.Failure(PaymentError.PaymentNotFound());

        var currentUserId = currentUser.GetCurrentUserId();
        if (currentUserId == Guid.Empty || payment.UserId != currentUserId)
            return Result<PayPaymentDto>.Failure(UserError.UserNotAuthorized());

        if (payment.Status == PaymentStatus.Completed)
            return Result<PayPaymentDto>.Success(ToDto(payment));

        if (payment.Status != PaymentStatus.Pending)
            return Result<PayPaymentDto>.Failure(PaymentError.PaymentNotPending());

        if (
            string.IsNullOrWhiteSpace(request.Pidx)
            || !string.Equals(payment.ExternalReferenceId, request.Pidx, StringComparison.Ordinal)
        )
        {
            return Result<PayPaymentDto>.Failure(PaymentError.PaymentReferenceMismatch());
        }

        var order = await orderRepository.GetOrderByIdAsync(
            payment.OrderId,
            cancellationToken
        );
        if (order is null)
            return Result<PayPaymentDto>.Failure(OrderError.OrderNotFound());

        if (order.Status == OrderStatus.Cancelled)
            return Result<PayPaymentDto>.Failure(OrderError.OrderCancelled());

        PaymentVerifyResponse verification;
        try
        {
            verification = await paymentGateway.VerifyPaymentAsync(
                new PaymentVerifyRequest(payment.ExternalReferenceId),
                cancellationToken
            );
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Khalti lookup failed for pidx {Pidx}", payment.ExternalReferenceId);
            return Result<PayPaymentDto>.Failure(PaymentError.PaymentInconclusive());
        }

        if (
            verification is null
            || !verification.IsSuccess
            || verification.PaymentStatus == GatewayPaymentStatus.Unknown
            || !string.Equals(
                verification.ExternalReferenceId,
                payment.ExternalReferenceId,
                StringComparison.Ordinal
            )
        )
        {
            return Result<PayPaymentDto>.Failure(PaymentError.PaymentInconclusive());
        }

        switch (verification.PaymentStatus)
        {
            case GatewayPaymentStatus.Completed:
                if (verification.Amount != payment.Amount)
                    return Result<PayPaymentDto>.Failure(PaymentError.PaymentAmountMismatch());

                if (string.IsNullOrWhiteSpace(verification.TransactionId))
                    return Result<PayPaymentDto>.Failure(PaymentError.PaymentInconclusive());

                payment.MarkAsPaid(verification.TransactionId);
                await unitOfWork.CommitAsync(cancellationToken);
                return Result<PayPaymentDto>.Success(ToDto(payment));

            case GatewayPaymentStatus.Pending:
                return Result<PayPaymentDto>.Failure(PaymentError.PaymentPending());

            case GatewayPaymentStatus.Expired:
            case GatewayPaymentStatus.Failed:
                payment.MarkAsFailed();
                await unitOfWork.CommitAsync(cancellationToken);
                return Result<PayPaymentDto>.Failure(PaymentError.PaymentFailed());

            default:
                return Result<PayPaymentDto>.Failure(PaymentError.PaymentInconclusive());
        }
    }

    private static PayPaymentDto ToDto(Domain.Payments.Payment payment) =>
        new(
            payment.Id.Value,
            payment.OrderId.Value,
            payment.UserId,
            payment.Amount,
            payment.Status,
            payment.Method,
            payment.PaidAt,
            payment.TransactionId
        );
}
