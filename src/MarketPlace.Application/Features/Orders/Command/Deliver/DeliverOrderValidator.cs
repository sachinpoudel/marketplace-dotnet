using FluentValidation;

namespace MarketPlace.Application.Features.Orders.Command.Deliver;

public class DeliverOrderValidator : AbstractValidator<DeliverOrderCommand>
{
    public DeliverOrderValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("OrderId is required.");
    }
}
