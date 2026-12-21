using GameStore.Api.Dtos;
using GameStore.Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.Api.Controllers;

// Ep05: controllers ask, DTOs carry, repositories fetch.
// [ApiController] gives sensible API defaults (automatic 400s etc.).
// Route "api/games" means: GET /api/games and GET /api/games/{id}.
[ApiController]
[Route("api/games")]
public class GamesController(IGameRepository games) : ControllerBase
{
    // Ep08 policy: reads public, writes protected. Reading is
    // marketing; writing is power.
    // GET /api/games -> 200 OK with a JSON list of game DTOs.
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GameDto>>> GetAll(CancellationToken cancellationToken)
    {
        var all = await games.GetAllAsync(cancellationToken);
        return Ok(all.Select(GameDto.FromGame).ToList());
    }

    // GET /api/games/3 -> 200 OK, or 404 Not Found when no such game.
    // Honest status codes are part of the API contract.
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GameDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var game = await games.GetByIdAsync(id, cancellationToken);
        return game is null ? NotFound() : Ok(GameDto.FromGame(game));
    }

    // Ep07 — full CRUD. Status codes tell the story:
    // POST creates -> 201 + new game; PUT/DELETE -> 204 (done, nothing
    // to say); bad input -> 400 (automatic); missing id -> 404.

    [Authorize(Policy = "AccessAsUser")]
    [HttpPost]
    public async Task<ActionResult<GameDto>> Create(
        GameInputDto input, CancellationToken cancellationToken)
    {
        var created = await games.AddAsync(input.ToGame(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id },
            GameDto.FromGame(created));
    }

    [Authorize(Policy = "AccessAsUser")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, GameInputDto input, CancellationToken cancellationToken)
        => await games.UpdateAsync(id, input.ToGame(), cancellationToken)
            ? NoContent() : NotFound();

    [Authorize(Policy = "AccessAsUser")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        => await games.DeleteAsync(id, cancellationToken)
            ? NoContent() : NotFound();
}
