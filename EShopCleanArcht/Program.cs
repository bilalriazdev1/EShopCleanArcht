using EShop.Application;
using EShopCleanArcht;
using EShop.Infrastructure.Persistence;
using EShop.Infrastructure.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddKeyCloakAuthentication(builder.Configuration);

builder.Services.AddControllers();
// Configure Swagger/OpenAPI
builder.Services.AddSwaggerDocumentation(builder.Configuration);

// Persistence (DbContext) registration using extension method
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddApplication();

var app = builder.Build();

// Configure the HTTP request pipeline.
// Enable Swagger UI in Development and optionally in other environments
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation(builder.Configuration);
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
