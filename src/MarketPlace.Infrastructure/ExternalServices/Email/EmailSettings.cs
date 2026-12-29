using System;
using System.ComponentModel.DataAnnotations;

namespace MarketPlace.Infrastructure.ExternalServices.Email;

public class EmailSettings
{
    public const string SectionName = "EmailSettings";
    [Required]
    public string Host { get; set; } = string.Empty;
    [Required]
    public int Port { get; set; }
    [Required]
    public string Username { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
    [Required]
    public string FromAddress { get; set; } = string.Empty;
    public int WorkerCount { get; set; } = 1;

}
