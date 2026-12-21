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

    // Ep07: writes use tracked entities so EF can save the changes.
    public async Task<Game> AddAsync(Game game, CancellationToken cancellationToken = default)
    {
        db.Games.Add(game);
        await db.SaveChangesAsync(cancellationToken);
        return game; // now carries the database-generated Id
    }

    public async Task<bool> UpdateAsync(int id, Game changes, CancellationToken cancellationToken = default)
    {
        var game = await db.Games.FindAsync([id], cancellationToken);
        if (game is null) return false;
        game.Title = changes.Title; game.Genre = changes.Genre;
        game.Price = changes.Price; game.ReleaseDate = changes.ReleaseDate;
        game.ImageUrl = changes.ImageUrl;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var game = await db.Games.FindAsync([id], cancellationToken);
        if (game is null) return false;
        db.Games.Remove(game);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
