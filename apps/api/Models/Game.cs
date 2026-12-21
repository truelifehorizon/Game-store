namespace GameStore.Api.Models;

// Ep04 — Database First.
// An "entity" is a C# class that describes one row in a database table.
// Each property below becomes a column in the Games table.
public class Game
{
    // Primary key: the unique ID for this row. SQL Server generates it.
    public int Id { get; set; }

    // Required text: a nameless game helps nobody.
    public required string Title { get; set; }

    // Required text, e.g. "RPG", "Racing", "Strategy".
    public required string Genre { get; set; }

    // Money is decimal, never double: decimal keeps cents exact.
    public decimal Price { get; set; }

    // Date only (no time of day) is all a release date needs.
    public DateOnly ReleaseDate { get; set; }

    // Cover image address. Optional, so it may be null.
    public string? ImageUrl { get; set; }
}
