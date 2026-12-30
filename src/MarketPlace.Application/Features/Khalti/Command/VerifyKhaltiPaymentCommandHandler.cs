using MaketPlace.Application.Common.Interfaces.UnitOfWork;
using MarketPlace.Application.Common.Interfaces.PaymentGateway;
using MarketPlace.Application.Common.Interfaces.PaymentGateway.Enums;
using MarketPlace.Application.Common.Interfaces.PaymentGateway.Models;
using MarketPlace.Application.Common.Interfaces.Repositories;
using MarketPlace.Application.Features.Khalti.Dto;
using MarketPlace.Domain.Common.BaseErrors;
using MarketPlace.Domain.Common.BaseErrors.Errors;
using MarketPlace.Domain.Common.ResultPattern;
using MarketPlace.Domain.Orders.Enums;
using MarketPlace.Domain.Payments;
using MarketPlace.Domain.Payments.Enums;
using MediatR;
using Microsoft.Extensions.Logging;

namespace MarketPlace.Application.Features.Khalti.Command;

public sealed class VerifyKhaltiPaymentCommandHandler(
    IPaymentRepository paymentRepository,
    IOrderRepository orderRepository,
    IPaymentGateway paymentGateway,
    IUnitOfWork unitOfWork,
    ILogger<VerifyKhaltiPaymentCommandHandler> logger
) : IRequestHandler<VerifyKhaltiPaymentCommand, Result<VerifyKhaltiPaymentDto>>
{
    public async Task<Result<VerifyKhaltiPaymentDto>> Handle(
        VerifyKhaltiPaymentCommand request,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(request.Pidx))
        {
            return Result<VerifyKhaltiPaymentDto>.Failure(
                BaseError.BadRequest("Payment.InvalidPidx", "Missing pidx parameter.")
            );
        }

        var payment = await paymentRepository.GetPaymentByExternalReferenceIdAsync(
            request.Pidx,
            cancellationToken
        );
        if (payment is null)
            return Result<VerifyKhaltiPaymentDto>.Failure(PaymentError.PaymentNotFound());

        if (
            request.OrderId.HasValue
            && request.OrderId.Value != Guid.Empty
            && request.OrderId.Value != payment.OrderId.Value
        )
        {
            return Result<VerifyKhaltiPaymentDto>.Failure(PaymentError.PaymentReferenceMismatch());
        }

        var order = await orderRepository.GetOrderByIdAsync(payment.OrderId, cancellationToken);
        if (order is null)
            return Result<VerifyKhaltiPaymentDto>.Failure(OrderError.OrderNotFound());

        if (order.UserId != payment.UserId)
            return Result<VerifyKhaltiPaymentDto>.Failure(PaymentError.PaymentReferenceMismatch());

        if (
            payment.Status
            is PaymentStatus.Completed
            or PaymentStatus.RefundPending
            or PaymentStatus.Refunded
        )
        {
            return Result<VerifyKhaltiPaymentDto>.Success(ToDto(payment, "Completed"));
        }

        if (payment.Status != PaymentStatus.Pending)
            return Result<VerifyKhaltiPaymentDto>.Failure(PaymentError.PaymentNotPending());

        if (order.Status == OrderStatus.Cancelled)
            return Result<VerifyKhaltiPaymentDto>.Failure(OrderError.OrderCancelled());

        PaymentVerifyResponse verification;
        try
        {
            verification = await paymentGateway.VerifyPaymentAsync(
                new PaymentVerifyRequest(request.Pidx),
                cancellationToken
            );
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Khalti lookup failed for pidx {Pidx}", request.Pidx);
            return Result<VerifyKhaltiPaymentDto>.Failure(PaymentError.PaymentInconclusive());
        }

        if (
            verification is null
            || !verification.IsSuccess
            || verification.PaymentStatus == GatewayPaymentStatus.Unknown
            || !string.Equals(
                verification.ExternalReferenceId,
                request.Pidx,
                StringComparison.Ordinal
            )
        )
        {
            // Never mark a payment failed on ambiguous gateway/transport errors.
            return Result<VerifyKhaltiPaymentDto>.Failure(PaymentError.PaymentInconclusive());
        }

        switch (verification.PaymentStatus)
        {
            case GatewayPaymentStatus.Completed:
                if (verification.Amount != payment.Amount)
                    return Result<VerifyKhaltiPaymentDto>.Failure(
                        PaymentError.PaymentAmountMismatch()
                    );

                if (string.IsNullOrWhiteSpace(verification.TransactionId))
                    return Result<VerifyKhaltiPaymentDto>.Failure(
                        PaymentError.PaymentInconclusive()
                    );

                payment.MarkAsPaid(verification.TransactionId);
                await unitOfWork.CommitAsync(cancellationToken);
                return Result<VerifyKhaltiPaymentDto>.Success(ToDto(payment, "Completed"));

            case GatewayPaymentStatus.Pending:
                return Result<VerifyKhaltiPaymentDto>.Failure(PaymentError.PaymentPending());

            case GatewayPaymentStatus.Expired:
            case GatewayPaymentStatus.Failed:
                payment.MarkAsFailed();
                await unitOfWork.CommitAsync(cancellationToken);
                return Result<VerifyKhaltiPaymentDto>.Failure(PaymentError.PaymentFailed());

            default:
                return Result<VerifyKhaltiPaymentDto>.Failure(PaymentError.PaymentInconclusive());
        }
    }

    private static VerifyKhaltiPaymentDto ToDto(Payment payment, string status) =>
        new(
            payment.OrderId.Value,
            payment.ExternalReferenceId ?? string.Empty,
            status,
            payment.TransactionId,
            null
        );
}
