using FluentValidation;
using MarketPlace.Application.Common.Validation;

namespace MarketPlace.Application.Features.Orders.Queries.GetMyOrders;

public class GetMyOrdersValidator : AbstractValidator<GetMyOrdersQuery>
{
    public GetMyOrdersValidator()
    {
        this.ApplyPagingRules(x => x.PageNumber, x => x.PageSize);
    }
}
