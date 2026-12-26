using NailBook.Api.Endpoints;
using NailBook.Application.ServiceCatalog;
using NailBook.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' is not configured.");

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<GetServiceCategoriesHandler>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapServicesEndpoints();

app.Run();

public partial class Program { }
