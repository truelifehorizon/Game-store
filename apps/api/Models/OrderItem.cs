namespace GameStore.Api.Models;

// Ep09 — one row per game in an order. UnitPrice is a snapshot of
// the price at purchase time: game prices change, receipts should not.
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int GameId { get; set; }
    public Game? Game { get; set; }
    public required string Title { get; set; } // snapshot, like price
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}
