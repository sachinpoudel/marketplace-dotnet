using MarketPlace.Domain.Common.ResultPattern;
using MarketPlace.Domain.Vendors.ValueObjects;
using MediatR;

namespace MarketPlace.Application.Features.Admin.Vendors.Command.ApproveVendors;

public record class ApproveVendorCommand
(
 Guid VendorId

): IRequest<Result<VendorId>>
;