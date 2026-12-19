using System;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using MarketPlace.Infrastructure.ExternalServices.Payments.khalti;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;

namespace MarketPlace.Infrastructure.Extensions;

public static class ResilienceExtensions
{
public static IHttpClientBuilder AddKhaltiResilience(
    this IHttpClientBuilder builder)
{
    builder.AddStandardResilienceHandler(options =>
    {
        options.Retry.MaxRetryAttempts = 2;
        options.Retry.Delay = TimeSpan.FromSeconds(1);
        options.Retry.BackoffType = DelayBackoffType.Exponential;
        options.Retry.UseJitter = true;

        ConfigureKhaltiResilience(options);
    });

    return builder;
}

private static void ConfigureKhaltiResilience(
    HttpStandardResilienceOptions options)
{
    options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(20);
    options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(8);

    options.CircuitBreaker.FailureRatio = 0.5;
    options.CircuitBreaker.MinimumThroughput = 5;
    options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(30);
    options.CircuitBreaker.BreakDuration = TimeSpan.FromSeconds(10);

    options.Retry.OnRetry = args =>
    {
        Console.WriteLine(
            $"[KHALTI RETRY] Attempt: {args.AttemptNumber}, " +
            $"Delay: {args.RetryDelay}"
        );

        return ValueTask.CompletedTask;
    };
}}
