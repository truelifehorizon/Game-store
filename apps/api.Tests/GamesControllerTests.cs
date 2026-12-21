using GameStore.Api.Controllers;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using GameStore.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace GameStore.Api.Tests;

// Ep10 — unit tests: small, fast, no database, no network.
// Arrange, Act, Assert: set up, do the thing, check the result.
// The fake repository is why Ep05's interface matters: the controller
// cannot tell it apart from the real EF Core implementation.
public class GamesControllerTests
{
    private sealed class FakeGameRepository : IGameRepository
    {
        public List<Game> Games { get; } =
        [
            new() { Id = 1, Title = "Starfall Odyssey", Genre = "RPG",
                    Price = 59.99m, ReleaseDate = new DateOnly(2025, 3, 14) },
            new() { Id = 2, Title = "Neon Drift", Genre = "Racing",
                    Price = 39.99m, ReleaseDate = new DateOnly(2025, 6, 20) },
        ];

        public Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Game>>(Games);

        public Task<Game?> GetByIdAsync(int id, CancellationToken ct = default)
            => Task.FromResult(Games.FirstOrDefault(g => g.Id == id));

        public Task<Game> AddAsync(Game game, CancellationToken ct = default)
        {
            game.Id = Games.Max(g => g.Id) + 1; // like the database would
            Games.Add(game);
            return Task.FromResult(game);
        }

        public Task<bool> UpdateAsync(int id, Game changes, CancellationToken ct = default)
            => Task.FromResult(Games.Any(g => g.Id == id));

        public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
            => Task.FromResult(Games.RemoveAll(g => g.Id == id) > 0);
    }

    [Fact]
    public async Task GetAll_Returns200WithEveryGame()
    {
        var controller = new GamesController(new FakeGameRepository());
        var result = await controller.GetAll(default);
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var games = Assert.IsType<List<GameDto>>(ok.Value);
        Assert.Equal(2, games.Count);
        Assert.Equal("Starfall Odyssey", games[0].Title);
    }

    [Fact]
    public async Task GetById_ExistingGame_Returns200()
    {
        var controller = new GamesController(new FakeGameRepository());
        var result = await controller.GetById(2, default);
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal("Neon Drift", Assert.IsType<GameDto>(ok.Value).Title);
    }

    [Fact]
    public async Task GetById_MissingGame_Returns404()
    {
        var controller = new GamesController(new FakeGameRepository());
        var result = await controller.GetById(999, default);
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ValidGame_Returns201WithNewId()
    {
        var controller = new GamesController(new FakeGameRepository());
        var input = new GameInputDto("Voidrunner", "Action", 49.99m,
            new DateOnly(2025, 9, 12), null);
        var result = await controller.Create(input, default);
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(201, created.StatusCode);
        Assert.Equal(3, Assert.IsType<GameDto>(created.Value).Id);
    }
}
