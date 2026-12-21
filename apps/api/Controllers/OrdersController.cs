using System.Security.Claims;
using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Controllers;

// Ep09 — checkout. Protected like every write (Ep08): sign-in plus
// the access_as_user scope. Mock checkout: saves the order and
// confirms; it never asks for a card and no money moves.
[ApiController]
[Route("api/orders")]
[Authorize(Policy = "AccessAsUser")]
public class OrdersController(StoreDbContext db) : ControllerBase
{
    // POST /api/orders -> 201 + confirmation (200 if this exact
    // idempotency key was already placed: same request, same order).
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(
        CreateOrderDto input, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue("oid")
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? "unknown";

        // Idempotency first: a retry returns the original receipt.
        var existing = await db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(
                o => o.UserId == userId
                     && o.IdempotencyKey == input.IdempotencyKey,
                cancellationToken);
        if (existing is not null) return Ok(OrderDto.FromOrder(existing));

        // Merge duplicate lines for the same game into one row.
        var lines = input.Items
            .GroupBy(i => i.GameId)
            .Select(g => new { GameId = g.Key, Quantity = g.Sum(i => i.Quantity) })
            .ToList();
        if (lines.Any(l => l.Quantity > 10))
            return BadRequest("At most 10 copies of one game per order.");

        // Server pricing: load real prices from the database.
        var ids = lines.Select(l => l.GameId).ToList();
        var games = await db.Games
            .Where(g => ids.Contains(g.Id))
            .ToDictionaryAsync(g => g.Id, cancellationToken);
        if (games.Count != ids.Count)
            return BadRequest("One or more games no longer exist.");

        var order = new Order
        {
            UserId = userId,
            Status = "Confirmed (mock checkout — no payment taken)",
            IdempotencyKey = input.IdempotencyKey,
            Items = lines.Select(l => new OrderItem
            {
                GameId = l.GameId,
                Title = games[l.GameId].Title,
                UnitPrice = games[l.GameId].Price, // snapshot
                Quantity = l.Quantity,
            }).ToList(),
        };
        order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(Create), new { id = order.Id },
            OrderDto.FromOrder(order));
    }
}
