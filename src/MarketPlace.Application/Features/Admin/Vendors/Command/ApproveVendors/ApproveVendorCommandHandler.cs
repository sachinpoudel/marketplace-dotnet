using System;
using MaketPlace.Application.Common.Interfaces.UnitOfWork;
using MarketPlace.Application.Common.Interfaces.Auth;
using MarketPlace.Application.Common.Interfaces.Repositories;
using MarketPlace.Domain.Common.BaseErrors.Errors;
using MarketPlace.Domain.Common.ResultPattern;
using MarketPlace.Domain.Vendors.ValueObjects;
using MediatR;

namespace MarketPlace.Application.Features.Admin.Vendors.Command.ApproveVendors;

public class ApproveVendorCommandHandler (IVendorRepository vendorRepository,IUnitOfWork unitOfWork, ICurrentUser currentUser): IRequestHandler<ApproveVendorCommand, Result<VendorId>>
{
    public async Task<Result<VendorId>> Handle(ApproveVendorCommand request, CancellationToken cancellationToken)
    {

        var user = currentUser.GetCurrentUserId();
        if(user == Guid.Empty)
        {
            return Result.Failure<VendorId>(UserError.UserNotFound());
        }
       var vendor = await vendorRepository.GetByIdAsync(VendorId.Create(request.VendorId), cancellationToken);
       if(vendor is null)
       {
            return Result.Failure<VendorId>(VendorError.VendorNotFoundOrInactive());
       }
       vendor.Approve(user);
       await unitOfWork.CommitAsync(cancellationToken);
         return Result.Success(vendor.Id);

    }
}
