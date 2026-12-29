using System.ComponentModel.DataAnnotations;

namespace MarketPlace.Infrastructure.Persistence.Options;


public class ConnectionSettings
{
    public const string SectionName = "ConnectionSettings";
    [Required]
        public string ConnectionString { get; set; } = string.Empty;
        [Range(0, 100, ErrorMessage = "MaxRetryCount must be between 0 and 100.")]
        public int MaxRetryCount { get; set; } = 3;
        [Range(0, 300, ErrorMessage = "MaxRetryDelaySeconds must be between 0 and 300.")]
        public int MaxRetryDelaySeconds { get; set; } = 10;
}