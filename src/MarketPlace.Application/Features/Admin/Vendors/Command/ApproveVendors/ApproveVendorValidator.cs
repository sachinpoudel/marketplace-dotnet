using FluentValidation;

namespace MarketPlace.Application.Features.Admin.Vendors.Command.ApproveVendors;

public class ApproveVendorValidator : AbstractValidator<ApproveVendorCommand>
{
    public ApproveVendorValidator()
    {
        RuleFor(x => x.VendorId)
            .NotEmpty().WithMessage("VendorId is required.");
    }
}
