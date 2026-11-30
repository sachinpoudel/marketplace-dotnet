using MarketPlace.Application.Common.Interfaces.Repositories;
using MarketPlace.Domain.Vendors.Entities;
using MarketPlace.Domain.Vendors.Enums;
using MarketPlace.Domain.Vendors.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Persistence.Repositories;

public sealed class VendorRepository(ApplicationDbContext context) : IVendorRepository
{
    public async Task<Vendor?> GetByIdAsync(
        VendorId vendorId,
        CancellationToken cancellationToken = default
    )
    {
        return await context.Vendors.FirstOrDefaultAsync(v => v.Id == vendorId, cancellationToken);
    }

    public async Task<Vendor> AddAsync(Vendor vendor, CancellationToken cancellationToken = default)
    {
        await context.Vendors.AddAsync(vendor, cancellationToken);
        return vendor;
    }

    public async Task<Vendor?> GetActiveByIdAsync(
        VendorId vendorId,
        CancellationToken cancellationToken = default
    )
    {
        var vendor = await context.Vendors.FirstOrDefaultAsync(
            v => v.Id == vendorId,
            cancellationToken
        );

        Console.WriteLine($"Requested VendorId: {vendorId.Value}");
        Console.WriteLine($"Vendor found: {vendor is not null}");
        Console.WriteLine($"Vendor status: {vendor?.Status}");

        if (vendor is not null && vendor.Status != VendorStatus.Active)
        {
            Console.WriteLine("Vendor exists but is not Active.");
        }

        return vendor?.Status == VendorStatus.Active ? vendor : null;
    }

    public async Task<bool> ExistsAsync(
        string contactEmail,
        CancellationToken cancellationToken = default
    )
    {
        return await context.Vendors.AnyAsync(
            v => v.ContactEmail == contactEmail,
            cancellationToken
        );
    }

    public async Task UpdateAsync(Vendor vendor, CancellationToken cancellationToken = default)
    {
        context.Vendors.Update(vendor);
    }

    public IQueryable<Vendor> Query()
    {
        return context.Vendors.AsQueryable(); // this will allow us to query the vendors in the database
    }

    public async Task<Vendor?> GetVendorUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default
    )
    {
        return await context.Vendors.FirstOrDefaultAsync(
            v => v.UserId == userId,
            cancellationToken
        );
    }
}
