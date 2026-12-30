using FluentValidation;

namespace MarketPlace.Application.Features.Khalti.Command;

public sealed class VerifyKhaltiPaymentValidator : AbstractValidator<VerifyKhaltiPaymentCommand>
{
    public VerifyKhaltiPaymentValidator()
    {
        RuleFor(x => x.Pidx)
            .NotEmpty().WithMessage("Pidx is required.")
            .MaximumLength(100).WithMessage("Pidx must not exceed 100 characters.");

        RuleFor(x => x.OrderId)
            .Must(orderId => !orderId.HasValue || orderId.Value != Guid.Empty)
            .WithMessage("OrderId must be a non-empty GUID when provided.");
    }
}
