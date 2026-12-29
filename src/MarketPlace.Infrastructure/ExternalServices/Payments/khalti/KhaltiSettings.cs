using System;
using System.ComponentModel.DataAnnotations;

namespace MarketPlace.Infrastructure.ExternalServices.Payments.khalti;

public class KhaltiSettings 
{
    public const string SectionName = "KhaltiSettings";
  public string ReturnUrl { get; set; } = string.Empty;
  public string WebsiteUrl { get; set; } = string.Empty;
  [Required]
  public string SecretKey { get; set; } = string.Empty;
  [Required]
  public string BaseUrl {get;set;} = string.Empty;
    [Range(1, 120, ErrorMessage = "TimeoutInSeconds must be between 1 and 120 seconds.")]
  public int TimeoutInSeconds { get; set; } = 30; // Default timeout
}
