using System;
using MarketPlace.Domain.Common.Enums;

namespace MarketPlace.Domain.Common.BaseErrors.Errors;

public static class PaymentError
{
    public static BaseError PaymentNotFound()
    {
        return BaseError.NotFound("Payment.NotFound", "The payment was not found.");
    }
    public static BaseError PaymentNotPending()
    {
        return BaseError.BadRequest("Payment.NotPending", "The payment is not in a pending state.");
    }
    public static BaseError PaymentGatewayError()
    {
        return BaseError.BadRequest("Payment.GatewayError", $"Payment gateway error: ");
    }
    public static BaseError PaymentAlreadyPaid()
    {
        return BaseError.BadRequest("Payment.AlreadyPaid", "The payment has already been completed.");
    }
    public static BaseError PaymentMethodNotSupported()
    {
        return BaseError.BadRequest("Payment.MethodNotSupported", "The payment method is not supported.");
    }
    public static BaseError PaymentNotRefunded()
    {
        return BaseError.BadRequest("Payment.NotRefunded", "The payment could not be refunded.");
    }
    public static BaseError PaymentAmountMismatch()
    {
        return BaseError.BadRequest("Payment.AmountMismatch", "The payment amount does not match the expected amount.");
    }
    public static BaseError PaymentPending()
    {
        return BaseError.Conflict("Payment.Pending", "The payment is still pending confirmation.");
    }
    public static BaseError PaymentFailed()
    {
        return BaseError.BadRequest("Payment.Failed", "The payment failed or expired at the gateway.");
    }
    public static BaseError PaymentReferenceMismatch()
    {
        return BaseError.BadRequest("Payment.ReferenceMismatch", "The payment reference does not match the order.");
    }
    public static BaseError PaymentInconclusive()
    {
        return new GeneralError(
            "Payment.Inconclusive",
            "Payment status could not be confirmed. Please retry.",
            StatusCode.ServiceUnavailable
        );
    }
}
