using GameStore.Api.Models;

namespace GameStore.Api.Repositories;

// Repository Pattern: the controller asks this interface for games
// and never talks to the database directly. The interface is the
// promise; EfGameRepository is how the promise is kept today.
// Tests (Ep10) can fake this interface without a real database.
public interface IGameRepository
{
    Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Game?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
