using MarketPlace.API.Extensions;
using MarketPlace.API.Handlers;
using MarketPlace.Infrastructure.BackgroundJobs.Hangfire;
using MarketPlace.Infrastructure.Extensions;
using MarketPlace.Infrastructure.ExternalServices.Cloudinary;
using MarketPlace.Infrastructure.ExternalServices.Email;
using MarketPlace.Infrastructure.ExternalServices.Payments.khalti;
using MarketPlace.Infrastructure.Persistence.Options;
using Serilog;

namespace MarketPlace.Api.Extensions;

public static class WebExtension
{
    public static void AddPresentation(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog(
            (context, configuration) =>
            {
                configuration.ReadFrom.Configuration(context.Configuration);
            }
        );

        builder
            .Services.AddAuthorizationBuilder()
            .AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"))
            .AddPolicy("VendorOnly", policy => policy.RequireRole("Vendor"))
            .AddPolicy("CustomerOnly", policy => policy.RequireRole("Customer"));

        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = ctx =>
            {
                ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;
                ctx.ProblemDetails.Extensions["timestamp"] = DateTime.UtcNow;
                ctx.ProblemDetails.Instance =
                    $"{ctx.HttpContext.Request.Method} {ctx.HttpContext.Request.Path}";
            };
        });
       

        builder.Services.AddHealthCheckServices();
        builder.Services.AddObervability();
        builder = builder.AddCorsConfiguration();
        builder.Services.AddControllers();
        builder.Services.AddHttpContextAccessor();
    }
}
