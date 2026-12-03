using System;
using MarketPlace.Api.Extensions.OpenApi;
using Scalar.AspNetCore;

namespace MarketPlace.API.Extensions;

public static class OpenApiExtension
{
   public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
        });
        return services;
    }

    public static WebApplication UseApiDocumentation(
        this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();

            app.MapScalarApiReference(options =>
            {
                options
                    .WithTitle("MarketPlace API")
                    .WithTheme(ScalarTheme.Purple).AddPreferredSecuritySchemes(
                        new[] { "Bearer" }
                    );
            });
        }

        return app;
    }
}
