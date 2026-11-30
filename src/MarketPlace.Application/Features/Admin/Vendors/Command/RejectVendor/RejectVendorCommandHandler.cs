using System;
using MaketPlace.Application.Common.Interfaces.UnitOfWork;
using MarketPlace.Application.Common.Interfaces.Auth;
using MarketPlace.Application.Common.Interfaces.Repositories;
using MarketPlace.Domain.Common.BaseErrors.Errors;
using MarketPlace.Domain.Common.ResultPattern;
using MarketPlace.Domain.Vendors.ValueObjects;
using MediatR;

namespace MarketPlace.Application.Features.Admin.Vendors.Command.RejectVendor;

public class RejectVendorCommandHandler(
    IVendorRepository vendorRepository,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork
) : IRequestHandler<RejectVendorCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(
        RejectVendorCommand request,
        CancellationToken cancellationToken
    )
    {
        var vendor = await vendorRepository.GetByIdAsync(
            VendorId.Create(request.VendorId),
            cancellationToken
        );

        if (vendor is null)
            return Result.Failure<Unit>(VendorError.VendorNotFoundOrInactive());

        var currentUserId = currentUser.GetCurrentUserId();
        var result = vendor.Reject(currentUserId, request.RejectionReason);
        if (result.IsFailure)
            return Result.Failure<Unit>(VendorError.VendorRejectFailed());

        await unitOfWork.CommitAsync(cancellationToken);
        return Result.Success(Unit.Value);
    }
}
