namespace MarketPlace.Application.Features.Vendors.Jobs;

public interface IVendorApprovedEmailJob
{
  Task ExecuteAsync(Guid vendorId, CancellationToken cancellationToken = default);
}
