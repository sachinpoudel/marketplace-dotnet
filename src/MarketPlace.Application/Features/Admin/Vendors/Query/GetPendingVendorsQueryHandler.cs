using System;
using System.Linq;
using MarketPlace.Application.Common.Interfaces.Repositories;
using MarketPlace.Application.Common.Models;
using MarketPlace.Application.Features.Admin.Vendors.Dto;
using MarketPlace.Domain.Common.ResultPattern;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Application.Features.Admin.Vendors.Query;

public class GetPendingVendorsQueryHandler(IVendorRepository vendorRepository)
    : IRequestHandler<GetPendingVendorsQuery, PaginatedList<PendingVendorsDto>>
{
    public async Task<PaginatedList<PendingVendorsDto>> Handle(
        GetPendingVendorsQuery request,
        CancellationToken cancellationToken
    )
    {
        var query = vendorRepository.Query();

        var result = await query
            .Where(v => v.Status == Domain.Vendors.Enums.VendorStatus.Pending)
            .OrderBy(v => v.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var profileUrl = result.Select(v => v.ProfileUrl).ToString();
        var totalCount = await query.CountAsync(cancellationToken);
        var items = result
            .Select(v => new PendingVendorsDto(
                v.LegalName,
                v.TradeName,
                v.ContactEmail,
                profileUrl,
                v.CreatedAt
            ))
            .ToList();

        return new PaginatedList<PendingVendorsDto>(
            items,
            totalCount,
            request.PageNumber,
            request.PageSize
        );
    }
}
