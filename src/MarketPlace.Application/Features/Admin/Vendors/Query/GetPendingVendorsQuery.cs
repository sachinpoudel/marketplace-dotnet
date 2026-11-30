using MarketPlace.Application.Common.Models;
using MarketPlace.Application.Features.Admin.Vendors.Dto;
using MarketPlace.Domain.Common.ResultPattern;
using MediatR;

namespace MarketPlace.Application.Features.Admin.Vendors.Query;

public record class GetPendingVendorsQuery
(
    int PageNumber =1,
    int PageSize = 10
) : IRequest<PaginatedList<PendingVendorsDto>>;
