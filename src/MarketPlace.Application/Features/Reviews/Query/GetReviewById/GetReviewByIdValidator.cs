using FluentValidation;

namespace MarketPlace.Application.Features.Reviews.Query.GetReviewById;

public class GetReviewByIdValidator : AbstractValidator<GetReviewByIdQuery>
{
    public GetReviewByIdValidator()
    {
        RuleFor(x => x.ReviewId)
            .NotEmpty().WithMessage("ReviewId is required.");
    }
}
