using System.Linq.Expressions;
using FluentValidation;

namespace MarketPlace.Application.Common.Validation;

public static class PagingRules
{
    public const int DefaultMaxPageSize = 100;

    public static void ApplyPagingRules<T>(this AbstractValidator<T> validator, Expression<Func<T, int>> pageNumberSelector, Expression<Func<T, int>> pageSizeSelector)
    {
        validator.RuleFor(pageNumberSelector)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Page number must be greater than or equal to 1.");

        validator.RuleFor(pageSizeSelector)
            .InclusiveBetween(1, DefaultMaxPageSize)
            .WithMessage($"Page size must be between 1 and {DefaultMaxPageSize}.");
    }
}
