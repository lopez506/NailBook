using NailBook.Application.ServiceCatalog;

namespace NailBook.Api.Endpoints;

public static class ServicesEndpoints
{
    public static IEndpointRouteBuilder MapServicesEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/services", async (GetServiceCategoriesHandler handler, CancellationToken cancellationToken) =>
        {
            var categories = await handler.HandleAsync(cancellationToken);
            return Results.Ok(new ServicesResponse(categories));
        });

        return app;
    }
}

public sealed record ServicesResponse(IReadOnlyList<ServiceCategoryDto> Categories);
