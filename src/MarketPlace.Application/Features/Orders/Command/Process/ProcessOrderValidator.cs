using FluentValidation;

namespace MarketPlace.Application.Features.Orders.Command.Process;

public class ProcessOrderValidator : AbstractValidator<ProcessOrderCommand>
{
    public ProcessOrderValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("OrderId is required.");
    }
}
