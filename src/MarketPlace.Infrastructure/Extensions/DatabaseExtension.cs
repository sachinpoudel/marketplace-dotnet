
using MarketPlace.Infrastructure.Persistence;
using MarketPlace.Infrastructure.Persistence.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MarketPlace.Infrastructure.Extensions;

public static class DatabaseExtension
{
    public static  IServiceCollection AddDatabase(this IServiceCollection services)
    {
        services.AddDbContextPool<ApplicationDbContext>((provider, options) =>
        {
            var connString = provider.GetRequiredService<IOptions<ConnectionSettings>>().Value.ConnectionString;

            if (string.IsNullOrWhiteSpace(connString))
            {
                throw new ArgumentException("Connection string is not configured");
            }

            options.UseNpgsql(connString, npgsqloptions =>
                    {
                        npgsqloptions.EnableRetryOnFailure(
                            maxRetryCount: provider.GetRequiredService<IOptions<ConnectionSettings>>().Value.MaxRetryCount,
                            maxRetryDelay: TimeSpan.FromSeconds(provider.GetRequiredService<IOptions<ConnectionSettings>>().Value.MaxRetryDelaySeconds),
                            errorCodesToAdd: null
                        );
                        npgsqloptions.CommandTimeout(60);
                    }).LogTo(Console.WriteLine, LogLevel.Information);
        });

        return services;
    }
}