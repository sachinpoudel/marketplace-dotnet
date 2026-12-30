using FluentValidation;

namespace MarketPlace.Application.Features.Carts.Commands.RemoveItem;

public class RemoveItemValidator : AbstractValidator<RemoveItemCommand>
{
    public RemoveItemValidator()
    {
        RuleFor(x => x.CartItemId)
            .NotEmpty().WithMessage("CartItemId is required.");
    }
}
