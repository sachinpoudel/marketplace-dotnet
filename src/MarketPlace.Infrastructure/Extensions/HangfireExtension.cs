using System;
using Hangfire;
using Hangfire.PostgreSql;
using MarketPlace.Application.Common.Interfaces.BackgroundJobs;
using MarketPlace.Infrastructure.BackgroundJobs;
using MarketPlace.Infrastructure.BackgroundJobs.Hangfire;
using MarketPlace.Infrastructure.ExternalServices.Email;
using MarketPlace.Infrastructure.Persistence.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace MarketPlace.Infrastructure.Extensions;

public static class HangfireExtension
{
 public static IServiceCollection AddHangfire(this IServiceCollection services)
    {
        services.AddHangfire((provider,config) =>
        {
            var hangfireSettings = provider.GetRequiredService<IOptions<HangfireSettings>>().Value;
            var connString = provider.GetRequiredService<IOptions<ConnectionSettings>>().Value.ConnectionString;

               config.SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UsePostgreSqlStorage(options =>
                {
                    if (string.IsNullOrWhiteSpace(connString))
                    {
                        throw new InvalidOperationException("Postgres connection string is not configured.");
                    }

                    options.UseNpgsqlConnection(connString);
                });

        });

            services.AddHangfireServer(options =>
            {
                options.WorkerCount = services.BuildServiceProvider().GetRequiredService<IOptions<HangfireSettings>>().Value.WorkerCount;
            });
        return services;
    }
}
