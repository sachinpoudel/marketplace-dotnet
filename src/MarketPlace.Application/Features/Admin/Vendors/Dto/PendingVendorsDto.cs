namespace MarketPlace.Application.Features.Admin.Vendors.Dto;

public record class PendingVendorsDto
(
    string LegalName,
    string TradeName,
    string ContactEmail,
    string ProfileImageUrl,
    DateTime CreatedAt

);
