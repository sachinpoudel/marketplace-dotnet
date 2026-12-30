using FluentValidation;

namespace MarketPlace.Application.Features.Products.Queries.GetProductById;

public class GetProductDetailValidator : AbstractValidator<GetProductDetailQuery>
{
    public GetProductDetailValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("ProductId is required.");
    }
}
