using System;

namespace MarketPlace.API.Extensions;

public static class CorsExtension
{
  public static WebApplicationBuilder AddCorsConfiguration(this WebApplicationBuilder builder)
    {
          builder.Services.AddCors(options =>
        {

            var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
            options.AddPolicy(
                "myPolicyName",
                policy =>
                {
                    policy.WithOrigins(origins) 
                        .WithMethods("GET", "POST", "PUT", "DELETE")
                        .WithHeaders("Authorization", "Content-Type")
                        .AllowCredentials();
                }
            );
          
        });
        return builder;
}
}