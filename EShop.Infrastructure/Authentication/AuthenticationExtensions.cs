using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text.Json;


namespace EShop.Infrastructure.Authentication
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddKeyCloakAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var keycloak = configuration.GetSection("KeyCloak");

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.Authority = keycloak["Authority"];
                options.Audience = keycloak["Audience"];

                options.RequireHttpsMetadata = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = true,
                    ValidateIssuer = true,
                    ValidateLifetime = true,

                    ValidIssuer = keycloak["ValidIssuer"],

                    NameClaimType = "preferred_username",
                    RoleClaimType = ClaimTypes.Role
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        var identity = context.Principal?.Identity as ClaimsIdentity;

                        var realmAccess = context.Principal?.FindFirst("realm_access")?.Value;

                        if (!string.IsNullOrEmpty(realmAccess))
                        {
                            var roles = JsonDocument.Parse(realmAccess)
                                .RootElement
                                .GetProperty("roles");

                            foreach (var role in roles.EnumerateArray())
                            {
                                identity?.AddClaim(new Claim(ClaimTypes.Role, role.GetString()!));
                            }
                        }

                        return Task.CompletedTask;
                    }
                };
            });

            services.AddAuthorization();

            return services;
        }
    }
}
