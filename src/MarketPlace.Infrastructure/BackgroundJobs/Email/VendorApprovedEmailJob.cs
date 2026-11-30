using System;
using MarketPlace.Application.Common.Interfaces.Email;
using MarketPlace.Application.Common.Interfaces.Repositories;
using MarketPlace.Application.Features.Vendors.Jobs;
using MarketPlace.Domain.Vendors.ValueObjects;

namespace MarketPlace.Infrastructure.BackgroundJobs.Email;

public class VendorApprovedEmailJob(IEmailService emailService, IVendorRepository vendorRepository) : IVendorApprovedEmailJob
{
    public async Task ExecuteAsync(Guid vendorId, CancellationToken cancellationToken = default)
    {
       var vendor = await vendorRepository.GetByIdAsync(VendorId.Create(vendorId), cancellationToken);
       if (vendor is null) return;
       
        var subject = $"Vendor Approved - Vendor #{vendor.Id.Value}";
        var body = $"Dear {vendor.LegalName},\n\nCongratulations! Your vendor account with ID {vendor.Id.Value} has been approved.\n\nWe are excited to have you on board and look forward to a successful partnership.\n\nBest regards,\nMarketPlace Team";
        var userEmail = vendor.ContactEmail;
        await emailService.SendEmailAsync(userEmail, subject, body, cancellationToken);
    }

}
