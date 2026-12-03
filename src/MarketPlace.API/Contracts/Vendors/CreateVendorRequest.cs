namespace MarketPlace.API.Contracts.Vendors;

public sealed class CreateVendorRequest
{
    public string LegalName { get; set; } = string.Empty;
    public string TradeName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<IFormFile>? ProfileUrl { get; set; }
    public string BusinessAddress { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
}