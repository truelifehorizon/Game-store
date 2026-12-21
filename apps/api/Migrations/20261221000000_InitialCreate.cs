using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameStore.Api.Migrations
{
    // Ep04 first migration: "version control for the database".
    // Up() builds the Games table and seeds six games.
    // Down() undoes it. Read a migration before you apply it:
    //   dotnet ef database update
    // NOTE: hand-authored to match the Ep04 model (see StoreDbContext);
    // regenerate with "dotnet ef migrations add InitialCreate" if you
    // change the model before first applying it.
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Games",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ReleaseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Games", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Games",
                columns: new[] { "Id", "Genre", "ImageUrl", "Price", "ReleaseDate", "Title" },
                values: new object[,]
                {
                    { 1, "RPG", "https://placehold.co/600x800?text=Starfall+Odyssey", 59.99m, new DateOnly(2025, 3, 14), "Starfall Odyssey" },
                    { 2, "Racing", "https://placehold.co/600x800?text=Neon+Drift", 39.99m, new DateOnly(2025, 6, 20), "Neon Drift" },
                    { 3, "Adventure", "https://placehold.co/600x800?text=The+Last+Cartographer", 29.99m, new DateOnly(2024, 11, 8), "The Last Cartographer" },
                    { 4, "Simulation", "https://placehold.co/600x800?text=Pixel+Harvest", 19.99m, new DateOnly(2025, 1, 31), "Pixel Harvest" },
                    { 5, "Action", "https://placehold.co/600x800?text=Voidrunner", 49.99m, new DateOnly(2025, 9, 12), "Voidrunner" },
                    { 6, "Strategy", "https://placehold.co/600x800?text=Emberfall+Tactics", 44.99m, new DateOnly(2025, 4, 25), "Emberfall Tactics" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Games");
        }
    }
}
