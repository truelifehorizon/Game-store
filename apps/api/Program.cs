// Program.cs is where the API starts: build the app, wire services, run.
// Ep03 scaffold: one health endpoint proves the API box is alive.
// Ep04 adds the database. Controllers/DTOs/repository arrive in Ep05.

using GameStore.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Ep04: register the DbContext so controllers can ask for it later.
// The connection string lives in appsettings.json for local dev only.
// Real secrets never go in Git: use user-secrets locally
// (dotnet user-secrets set "ConnectionStrings:DefaultConnection" "...")
// and app settings / Key Vault in Azure (Ep11).
builder.Services.AddDbContext<StoreDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Controllers are added now so Ep05 can drop GamesController straight in.
builder.Services.AddControllers();

var app = builder.Build();

// GET /health -> { "status": "ok", "message": "Game Store API is running" }
// A health check is the simplest possible proof the server works.
app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    message = "Game Store API is running"
}));

app.MapControllers();
app.Run();
