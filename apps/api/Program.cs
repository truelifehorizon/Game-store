// Program.cs is where the API starts: build the app, wire services, run.
// Ep03 scaffold: one health endpoint proves the API box is alive.
// Ep04 added the database; Ep05 adds controllers, DTOs, repository.

using GameStore.Api.Data;
using GameStore.Api.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;

var builder = WebApplication.CreateBuilder(args);

// Ep04: register the DbContext so controllers can ask for it later.
// The connection string lives in appsettings.json for local dev only.
// Real secrets never go in Git: use user-secrets locally
// (dotnet user-secrets set "ConnectionStrings:DefaultConnection" "...")
// and app settings / Key Vault in Azure (Ep11).
builder.Services.AddDbContext<StoreDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Ep08: Entra ID validates the person; this API validates the token.
// AddMicrosoftIdentityWebApi checks signature, issuer, audience, expiry.
// Until real registration IDs replace the placeholders, writes fail
// closed (401) while public GETs keep working — never fail open.
var azureAd = builder.Configuration.GetSection("AzureAd");
var entraConfigured = Guid.TryParse(azureAd["ClientId"], out _)
    && Guid.TryParse(azureAd["TenantId"], out _);
if (entraConfigured)
{
    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddMicrosoftIdentityWebApi(azureAd);
}
else
{
    // Placeholder mode: a JwtBearer handler with no authority can
    // validate nothing, so every protected write earns an honest 401.
    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer();
}

// Authorization policy: signed in AND granted our access_as_user scope.
// No/invalid token -> 401 (who are you?); valid token, no scope -> 403.
builder.Services.AddAuthorization(options =>
    options.AddPolicy("AccessAsUser", policy => policy
        .RequireAuthenticatedUser()
        .RequireAssertion(context => context.User.Claims.Any(claim =>
            (claim.Type == "scp"
             || claim.Type == "http://schemas.microsoft.com/identity/claims/scope")
            && claim.Value.Split(' ').Contains("access_as_user")))));

// Controllers are added now so Ep05 can drop GamesController straight in.
builder.Services.AddControllers();

// Ep05: dependency injection. When a controller asks for
// IGameRepository, hand it the EF Core implementation.
// "Scoped" = one instance per HTTP request, like the DbContext.
builder.Services.AddScoped<IGameRepository, EfGameRepository>();

// CORS: browsers block cross-origin calls unless the API allows them.
// Ep11: allowed origins come from config — localhost in dev, your
// Static Web Apps URL in Azure (Cors__AllowedOrigins__0 app setting).
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:4200"];
builder.Services.AddCors(options =>
    options.AddPolicy("AngularDev", policy => policy
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

// GET /health -> { "status": "ok", "message": "Game Store API is running" }
// A health check is the simplest possible proof the server works.
app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    message = "Game Store API is running"
}));

app.UseCors("AngularDev");
// Order matters: who are you? (authentication) before what may you
// do? (authorization), and both before the controllers run.
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
