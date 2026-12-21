using System.ComponentModel.DataAnnotations;
using GameStore.Api.Models;

namespace GameStore.Api.Dtos;

// Ep07 — what the browser may send when creating or updating a game.
// Validation attributes run automatically with [ApiController]:
// bad input earns an honest 400 before our code even runs.
public record GameInputDto(
    [Required, StringLength(120)] string Title,
    [Required, StringLength(60)] string Genre,
    // Price must be greater than zero: free games are a business decision,
    // not a typo we accept silently.
    [Range(0.01, 10000)] decimal Price,
    DateOnly ReleaseDate,
    string? ImageUrl)
{
    public Game ToGame() => new()
    {
        Title = Title.Trim(), Genre = Genre.Trim(), Price = Price,
        ReleaseDate = ReleaseDate, ImageUrl = ImageUrl
    };

    public void ApplyTo(Game game)
    {
        game.Title = Title.Trim(); game.Genre = Genre.Trim();
        game.Price = Price; game.ReleaseDate = ReleaseDate;
        game.ImageUrl = ImageUrl;
    }
}
