using Hangfire;
using MarketPlace.Api.Extensions;
using MarketPlace.API.Extensions;
using MarketPlace.Application.Extensions;
using MarketPlace.Infrastructure;
using MarketPlace.Infrastructure.BackgroundJobs;
using MarketPlace.Infrastructure.Extensions;
using MarketPlace.Infrastructure.Identity.Services;
using Scalar.AspNetCore;
using Serilog;

Log.Logger = new LoggerConfiguration().Enrich.FromLogContext().WriteTo.Console().CreateLogger();

try
{
    Log.Information("Starting web host");
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddInfrastructure();
    builder.Services.AddDatabase();
    builder.Services.AddApplication();
    builder.AddPresentation();

builder.Services.AddApiDocumentation();
    var app = builder.Build();

    await app.Services.SeedIdentityRolesAsync();
    if (app.Environment.IsDevelopment())
    {
        app.UseApiDocumentation();
    }
    app.UseRouting();
    app.UseExceptionHandler();
    app.UseCors("myPolicyName");
    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    app.MapHealthCheckEndpoint();
    app.MapPrometheusScrapingEndpoint();
app.UseHangfireDashboard().UseAuthentication();   
 app.MapGet("/", () => "Hello World!");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
