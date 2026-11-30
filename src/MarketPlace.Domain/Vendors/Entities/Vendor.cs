using MarketPlace.Domain.Common.BaseErrors.Errors;
using MarketPlace.Domain.Common.Entities;
using MarketPlace.Domain.Common.Exceptions;
using MarketPlace.Domain.Common.ResultPattern;
using MarketPlace.Domain.Products.Entities;
using MarketPlace.Domain.Products.ValueObjects;
using MarketPlace.Domain.Vendors.Enums;
using MarketPlace.Domain.Vendors.Events;
using MarketPlace.Domain.Vendors.ValueObjects;

namespace MarketPlace.Domain.Vendors.Entities;

public sealed class Vendor : AggregateRoot<VendorId>
{
    public string LegalName { get; private set; } = string.Empty;
    public string TradeName { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public ProfileImage? ProfileUrl { get; private set; }   
    public bool IsDeleted { get; private set; }
    public VendorStatus Status { get; private set; } = VendorStatus.Inactive;

    public string BusinessAddress { get; private set; } = string.Empty;
    public string ContactEmail { get; private set; } = string.Empty;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
    public string ApprovedBy { get; private set; } = string.Empty;
    public DateTime? ApprovedAt { get; private set; }
    public string? RejectedBy { get; private set; }
    public string RejectionReason { get; private set; } = string.Empty;

    public ICollection<Product> Products { get; private set; } = new List<Product>();
    public Guid UserId { get; private set; }

    private Vendor(
        VendorId id,
        Guid userId,
        string legalName,
        string tradeName,
        string description,
        VendorStatus status,
        string businessAddress,
        string contactEmail
    )
        : base(id)
    {
        UserId = userId;
        LegalName = legalName;
        TradeName = tradeName;
        Description = description;
        Status = status;
        BusinessAddress = businessAddress;
        ContactEmail = contactEmail;
    }

    private Vendor() { }

    public static Result<Vendor> Create(
        Guid userId,
        string legalName,
        string tradeName,
        string description,
        
        string businessAddress,
        string contactEmail
    ) // status param removed
    {
        if (string.IsNullOrWhiteSpace(legalName) && string.IsNullOrWhiteSpace(tradeName))
            return Result<Vendor>.Failure(VendorError.VendorNameIsRequired());

        if (contactEmail == null || !contactEmail.Contains("@"))
            return Result<Vendor>.Failure(VendorError.VendorContactEmailIsInvalid());

        var vendor = new Vendor(
            VendorId.Create(),
            userId,
            legalName,
            tradeName,
            description,
            VendorStatus.Pending,
            businessAddress,
            contactEmail
        );

        vendor.RaiseDomainEvent(new VendorRegisteredEvent(vendor.Id));
        return Result<Vendor>.Success(vendor);
    }

    public Result UploadProfile(ProfileImage profileUrl
        )
    {
        if (profileUrl == null)
            return Result.Failure(VendorError.VendorProfileUrlIsInvalid());

        ProfileUrl = profileUrl;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public Result UpdateDetails(
        string legalName,
        string tradeName,
        string description,
        string businessAddress
    )
    {
        if (string.IsNullOrWhiteSpace(legalName) && string.IsNullOrWhiteSpace(tradeName))
        {
            return Result.Failure(VendorError.VendorNameIsRequired());
        }

        LegalName = legalName;
        TradeName = tradeName;
        Description = description;
        BusinessAddress = businessAddress;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public Result Publish()
    {
        if (Status != VendorStatus.Pending)
        {
            return Result.Failure(VendorError.InvalidStatusTransition());
        }

        Status = VendorStatus.Active;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }


 public Result Approve(Guid adminId)
    {
        if (Status != VendorStatus.Pending)
        {
            return Result.Failure(VendorError.InvalidStatusTransition());
        }

        Status = VendorStatus.Active;
        UpdatedAt = DateTime.UtcNow;
        ApprovedBy = adminId.ToString();
        ApprovedAt = DateTime.UtcNow;
        RaiseDomainEvent(new VendorApprovedEvent(Id));
        return Result.Success();
    }

    public Result Reject(Guid adminId, string rejectionReason)
    {
        if (Status != VendorStatus.Pending)
        {
            return Result.Failure(VendorError.InvalidStatusTransition());
        }

        Status = VendorStatus.Rejected;
        UpdatedAt = DateTime.UtcNow;
        RejectedBy = adminId.ToString();
        RejectionReason = rejectionReason;
        RaiseDomainEvent(new VendorRejectedEvent(Id, rejectionReason));
        return Result.Success();
    }
    public void Delete()
    {
        if (Status == VendorStatus.Deleted)
        {
            throw new DomainException("Vendor is already deleted.");
        }

        Status = VendorStatus.Deleted;
        IsDeleted = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public Result Delist()
    {
        Status = VendorStatus.Inactive;
        UpdatedAt = DateTime.UtcNow;
        RaiseDomainEvent(new VendorDelistedEvent(Id));
        return Result.Success();
    }

    public void HandleOutOfStock(ProductId productId)
    {
        var product = Products.FirstOrDefault(p => p.Id == productId);
        if (product is null)
            throw new DomainException("Product not found for this vendor.");

            product.Delist();
    }
}
