using System.ComponentModel.DataAnnotations;

namespace MarketPlace.Infrastructure.Persistence.Options;


public class JwtSettings
{

    public const string SectionName = "JwtSettings";
    [Required]
    public string SigningKey { get; set; } = string.Empty;
    [Required]
    public string Issuer { get; set; } = string.Empty;
    [Required]  
    public string Audience { get; set; } = string.Empty;
    [Range(1, 1440, ErrorMessage = "AccessTokenMinutes must be between 1 and 1440 minutes.")]
    public int AccessTokenMinutes { get; set; } 
    [Range(1, 365, ErrorMessage = "RefreshTokenDays must be between 1 and 365 days.")]
    public int RefreshTokenDays { get; set; } 
}