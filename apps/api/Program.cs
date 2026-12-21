// Program.cs is where the API starts: build the app, wire services, run.
// Ep03 scaffold: one health endpoint proves the API box is alive.
// Controllers, DTOs and the Repository Pattern arrive in Ep05.

var builder = WebApplication.CreateBuilder(args);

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
