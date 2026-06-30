var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "net-single (single .csproj at repo root, Microsoft.NET.Sdk.Web)");

app.Run();
