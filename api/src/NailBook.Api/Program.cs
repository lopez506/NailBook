var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Health check: lo usan el hosting y el monitoreo.
// Responde lo mínimo: no revela versión, entorno ni estado interno.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();

// Permite que las pruebas de la etapa 3 arranquen la API en memoria.
public partial class Program { }