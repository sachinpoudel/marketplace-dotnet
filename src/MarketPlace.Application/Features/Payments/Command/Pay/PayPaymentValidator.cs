using FluentValidation;

namespace MarketPlace.Application.Features.Payments.Command.Pay;

public class PayPaymentValidator : AbstractValidator<PayPaymentCommand>
{
    public PayPaymentValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("OrderId is required.");
        RuleFor(x => x.PaymentMethod)
            .IsInEnum().WithMessage("Invalid payment method.");
        RuleFor(x => x.Pidx)
            .NotEmpty().WithMessage("Pidx is required.")
            .MaximumLength(100).WithMessage("Pidx must not exceed 100 characters.");
    }
}
