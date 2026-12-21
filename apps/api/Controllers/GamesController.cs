using GameStore.Api.Dtos;
using GameStore.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Api.Controllers;

// Ep05: controllers ask, DTOs carry, repositories fetch.
// [ApiController] gives sensible API defaults (automatic 400s etc.).
// Route "api/games" means: GET /api/games and GET /api/games/{id}.
[ApiController]
[Route("api/games")]
public class GamesController(IGameRepository games) : ControllerBase
{
    // GET /api/games -> 200 OK with a JSON list of game DTOs.
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GameDto>>> GetAll(CancellationToken cancellationToken)
    {
        var all = await games.GetAllAsync(cancellationToken);
        return Ok(all.Select(GameDto.FromGame).ToList());
    }

    // GET /api/games/3 -> 200 OK, or 404 Not Found when no such game.
    // Honest status codes are part of the API contract.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GameDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var game = await games.GetByIdAsync(id, cancellationToken);
        return game is null ? NotFound() : Ok(GameDto.FromGame(game));
    }
}
