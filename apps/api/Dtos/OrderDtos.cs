using System.ComponentModel.DataAnnotations;
using GameStore.Api.Models;

namespace GameStore.Api.Dtos;

// Ep09 — what the browser may send: game IDs + quantities ONLY.
// No prices, no total. The server is the cashier; the browser is
// just the shopping basket.
public record CreateOrderDto(
    [Required, MinLength(1)] List<OrderLineDto> Items,
    [Required, StringLength(64)] string IdempotencyKey);

public record OrderLineDto(
    int GameId,
    [Range(1, 10)] int Quantity);

// What the API returns: the confirmation receipt.
public record OrderDto(
    int Id,
    string Status,
    decimal Total,
    DateTimeOffset PlacedAt,
    List<OrderItemDto> Items)
{
    public static OrderDto FromOrder(Order order) => new(
        order.Id, order.Status, order.Total, order.PlacedAt,
        order.Items.Select(i => new OrderItemDto(
            i.GameId, i.Title, i.UnitPrice, i.Quantity)).ToList());
}

public record OrderItemDto(int GameId, string Title, decimal UnitPrice, int Quantity);
