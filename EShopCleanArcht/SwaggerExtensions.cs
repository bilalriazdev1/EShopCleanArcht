using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using System.Reflection;

namespace EShopCleanArcht
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwaggerDocumentation(
            this IServiceCollection services
            ,IConfiguration configuration)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));

            var keycloak = configuration.GetSection("Keycloak");

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "EShop API",
                    Version = "v1",
                    Description = "API built with Clean Architecture",
                    Contact = new OpenApiContact
                    {
                        Name = "Bilal Riaz"
                    }
                });

                // Configure OAuth2 security scheme for Keycloak
                options.AddSecurityDefinition("keycloak", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.OAuth2,
                    Flows = new OpenApiOAuthFlows
                    {
                        AuthorizationCode = new OpenApiOAuthFlow
                        {
                            AuthorizationUrl = new Uri($"{keycloak["Authority"]}/protocol/openid-connect/auth"),
                            TokenUrl = new Uri($"{keycloak["Authority"]}/protocol/openid-connect/token"),
                            Scopes = new Dictionary<string, string>
                            {
                                { "openid", "OpenID" },
                                { "profile", "Profile" }
                            }
                        }
                    }
                });

                options.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
                {

                    {
                        new OpenApiSecuritySchemeReference("keycloak",doc),
                        []
                    }
                }); 

                var xmlFile = $"{Assembly.GetEntryAssembly()?.GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                if (File.Exists(xmlPath))
                {
                    options.IncludeXmlComments(xmlPath);
                }


            });

            return services;
        }

        public static WebApplication UseSwaggerDocumentation(this WebApplication app, IConfiguration configuration)
        {
            if (app == null) throw new ArgumentNullException(nameof(app));

            var keycloak = configuration.GetSection("Keycloak");

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "EShop API v1");
                c.RoutePrefix = string.Empty; // serve UI at application root

                c.OAuthClientId(keycloak["Audience"]);
                c.OAuthAppName("Swagger UI - EShop");
                c.OAuthClientSecret(keycloak["ClientSecret"]);
                c.OAuthUsePkce();
                
            });

            return app;
        }
    }
}
