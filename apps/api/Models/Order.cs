namespace GameStore.Api.Models;

// Ep09 — an order is a receipt: who, when, status, server total.
// Mock checkout: status says so plainly. No card, no money moves.
// A real store would hand payment to a provider (e.g. Stripe) and
// only mark the order paid after the provider confirms.
public class Order
{
    public int Id { get; set; }

    // Entra object id (oid claim) of the signed-in buyer.
    public required string UserId { get; set; }

    public DateTimeOffset PlacedAt { get; set; } = DateTimeOffset.UtcNow;

    public required string Status { get; set; }

    // Computed on the server from database prices. Never trust a
    // total sent by the browser: anyone can edit browser data.
    public decimal Total { get; set; }

    // Idempotency: a double-click or network retry reuses this key,
    // so the API returns the first order instead of creating two.
    public required string IdempotencyKey { get; set; }

    public List<OrderItem> Items { get; set; } = [];
}
