var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello from Azure Zero-Cost .NET CI/CD Demo! (v2 - Automated CI/CD Verified)");

app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTime.UtcNow }));

app.MapGet("/api/info", () => new {
    environment = app.Environment.EnvironmentName,
    os = Environment.OSVersion.ToString(),
    machineName = Environment.MachineName
});

app.Run();
