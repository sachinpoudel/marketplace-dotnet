using MarketPlace.Domain.Common.ResultPattern;
using MediatR;

namespace MarketPlace.Application.Features.Admin.Vendors.Command.RejectVendor;

public record class RejectVendorCommand
(
    Guid VendorId,
    string RejectionReason
) : IRequest<Result<Unit>>;
