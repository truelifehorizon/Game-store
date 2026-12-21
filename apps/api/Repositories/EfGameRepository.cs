using GameStore.Api.Data;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Repositories;

// EF Core implementation of IGameRepository (Ep05).
// AsNoTracking: reads only, so EF skips change-tracking overhead.
public class EfGameRepository(StoreDbContext db) : IGameRepository
{
    public async Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken cancellationToken = default)
        => await db.Games
            .AsNoTracking()
            .OrderBy(g => g.Title)
            .ToListAsync(cancellationToken);

    public async Task<Game?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await db.Games
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
}
