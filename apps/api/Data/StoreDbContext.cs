using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

// The DbContext is the translator between C# objects and SQL tables.
// EF Core is the ORM (Object-Relational Mapper) doing that translation.
public class StoreDbContext(DbContextOptions<StoreDbContext> options)
    : DbContext(options)
{
    // One DbSet = one table. This line declares the Games table.
    public DbSet<Game> Games => Set<Game>();

    // Ep09: orders and their lines.
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Money columns get two decimal places: decimal(18,2).
        modelBuilder.Entity<Game>()
            .Property(g => g.Price)
            .HasPrecision(18, 2);

        // Ep09: money precision + one order per idempotency key
        // per user (the database backs up the controller check).
        modelBuilder.Entity<Order>()
            .Property(o => o.Total).HasPrecision(18, 2);
        modelBuilder.Entity<Order>()
            .HasIndex(o => new { o.UserId, o.IdempotencyKey }).IsUnique();
        modelBuilder.Entity<OrderItem>()
            .Property(i => i.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Order>()
            .HasMany(o => o.Items).WithOne(i => i.Order)
            .HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Game).WithMany()
            .HasForeignKey(i => i.GameId).OnDelete(DeleteBehavior.Restrict);

        // Seed data: six starter games, inserted by the first migration.
        // Fix a wrong row here (not by hand in the table) so every
        // machine that runs the migration gets the same truth.
        modelBuilder.Entity<Game>().HasData(
            new Game { Id = 1, Title = "Starfall Odyssey", Genre = "RPG", Price = 59.99m, ReleaseDate = new DateOnly(2025, 3, 14), ImageUrl = "https://placehold.co/600x800?text=Starfall+Odyssey" },
            new Game { Id = 2, Title = "Neon Drift", Genre = "Racing", Price = 39.99m, ReleaseDate = new DateOnly(2025, 6, 20), ImageUrl = "https://placehold.co/600x800?text=Neon+Drift" },
            new Game { Id = 3, Title = "The Last Cartographer", Genre = "Adventure", Price = 29.99m, ReleaseDate = new DateOnly(2024, 11, 8), ImageUrl = "https://placehold.co/600x800?text=The+Last+Cartographer" },
            new Game { Id = 4, Title = "Pixel Harvest", Genre = "Simulation", Price = 19.99m, ReleaseDate = new DateOnly(2025, 1, 31), ImageUrl = "https://placehold.co/600x800?text=Pixel+Harvest" },
            new Game { Id = 5, Title = "Voidrunner", Genre = "Action", Price = 49.99m, ReleaseDate = new DateOnly(2025, 9, 12), ImageUrl = "https://placehold.co/600x800?text=Voidrunner" },
            new Game { Id = 6, Title = "Emberfall Tactics", Genre = "Strategy", Price = 44.99m, ReleaseDate = new DateOnly(2025, 4, 25), ImageUrl = "https://placehold.co/600x800?text=Emberfall+Tactics" });
    }
}
