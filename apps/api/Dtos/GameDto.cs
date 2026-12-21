using GameStore.Api.Models;

namespace GameStore.Api.Dtos;

// Ep05 — Build the API.
// A DTO (Data Transfer Object) is the envelope we send over HTTP.
// The Game entity never leaves the API: DTOs decide exactly what
// the browser may see, so database details stay private.
public record GameDto(
    int Id,
    string Title,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate,
    string? ImageUrl)
{
    // One clear place that turns an entity into its public envelope.
    public static GameDto FromGame(Game game) => new(
        game.Id, game.Title, game.Genre,
        game.Price, game.ReleaseDate, game.ImageUrl);
}
