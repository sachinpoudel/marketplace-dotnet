using System;
using System.ComponentModel.DataAnnotations;

namespace MarketPlace.Infrastructure.BackgroundJobs.Hangfire;

public class HangfireSettings
{
    public const string SectionName = "HangfireSettings";
    [Required]
  public int WorkerCount { get; set; } = 1;
}
