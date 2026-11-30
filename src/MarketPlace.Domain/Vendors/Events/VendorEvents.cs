
using MarketPlace.Domain.Common.Entities;
using MarketPlace.Domain.Vendors.ValueObjects;

namespace MarketPlace.Domain.Vendors.Events;

public sealed record VendorRegisteredEvent(VendorId VendorId) : IDomainEvent;

public sealed record VendorDelistedEvent(VendorId VendorId) : IDomainEvent;

public sealed record VendorAcceptedEvent(VendorId VendorId) : IDomainEvent;
public sealed record VendorApprovedEvent(VendorId VendorId) : IDomainEvent;
public sealed record VendorRejectedEvent(VendorId VendorId, string RejectionReason) : IDomainEvent;