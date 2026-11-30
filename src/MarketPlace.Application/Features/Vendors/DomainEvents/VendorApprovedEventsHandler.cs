using System;
using MarketPlace.Application.Common.Interfaces.BackgroundJobs;
using MarketPlace.Application.Features.Vendors.Jobs;
using MarketPlace.Domain.Vendors.Events;
using MediatR;

namespace MarketPlace.Application.Features.Vendors.DomainEvents;

public class VendorApprovedEventsHandler(IBackgroundJobService backgroundJobService) : INotificationHandler<VendorApprovedEvent>
{
    public Task Handle(VendorApprovedEvent notification, CancellationToken cancellationToken)
    {
        backgroundJobService.Enqueue<IVendorApprovedEmailJob>(job => job.ExecuteAsync(notification.VendorId.Value)) ;
        return Task.CompletedTask;
    }
}
