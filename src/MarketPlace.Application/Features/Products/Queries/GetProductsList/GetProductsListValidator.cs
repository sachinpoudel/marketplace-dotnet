using FluentValidation;
using MarketPlace.Application.Common.Validation;

namespace MarketPlace.Application.Features.Products.Queries.GetProductsList;

public class GetProductsListValidator : AbstractValidator<GetProductsListQuery>
{
    public GetProductsListValidator()
    {
        this.ApplyPagingRules(x => x.PageNumber, x => x.PageSize);

        RuleFor(x => x.SearchTerm)
            .MaximumLength(200).WithMessage("Search term must not exceed 200 characters.")
            .When(x => x.SearchTerm is not null);
    }
}
