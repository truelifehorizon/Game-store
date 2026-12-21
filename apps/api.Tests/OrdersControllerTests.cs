using System.Security.Claims;
using GameStore.Api.Controllers;
using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GameStore.Api.Tests;

// Ep10 — the money rules from Ep09, pinned down as tests:
// server pricing (browser never sets the total) and idempotency
// (a retry returns the first order, never a second charge).
// EF Core's in-memory provider gives a real DbContext with no server.
public class OrdersControllerTests
{
    private static StoreDbContext NewDb()
    {
        var options = new DbContextOptionsBuilder<StoreDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // fresh each test
            .Options;
        var db = new StoreDbContext(options);
        db.Games.AddRange(
            new Game { Id = 1, Title = "Starfall Odyssey", Genre = "RPG",
                       Price = 59.99m, ReleaseDate = new DateOnly(2025, 3, 14) },
            new Game { Id = 2, Title = "Neon Drift", Genre = "Racing",
                       Price = 39.99m, ReleaseDate = new DateOnly(2025, 6, 20) });
        db.SaveChanges();
        return db;
    }

    private static OrdersController ControllerFor(StoreDbContext db)
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim("oid", "test-user-1")], "TestAuth"));
        return new OrdersController(db)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user },
            },
        };
    }

    [Fact]
    public async Task Create_PricesFromDatabase_NotFromBrowser()
    {
        await using var db = NewDb();
        var input = new CreateOrderDto(
            [new OrderLineDto(1, 2), new OrderLineDto(2, 1)], "key-pricing");
        var result = await ControllerFor(db).Create(input, default);
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var order = Assert.IsType<OrderDto>(created.Value);
        // 2 x 59.99 + 1 x 39.99, calculated by the server.
        Assert.Equal(159.97m, order.Total);
        Assert.Equal(59.99m, order.Items[0].UnitPrice); // price snapshot
    }

    [Fact]
    public async Task Create_SameIdempotencyKey_ReturnsOriginalOrder()
    {
        await using var db = NewDb();
        var input = new CreateOrderDto([new OrderLineDto(1, 1)], "key-retry");
        var first = await ControllerFor(db).Create(input, default);
        var retry = await ControllerFor(db).Create(input, default);
        var firstOrder = Assert.IsType<OrderDto>(
            Assert.IsType<CreatedAtActionResult>(first.Result).Value);
        // Retry: 200 with the SAME order id, and still one row in the db.
        var retryOrder = Assert.IsType<OrderDto>(
            Assert.IsType<OkObjectResult>(retry.Result).Value);
        Assert.Equal(firstOrder.Id, retryOrder.Id);
        Assert.Equal(1, await db.Orders.CountAsync());
    }

    [Fact]
    public async Task Create_UnknownGame_Returns400()
    {
        await using var db = NewDb();
        var input = new CreateOrderDto([new OrderLineDto(999, 1)], "key-bad");
        var result = await ControllerFor(db).Create(input, default);
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }
}
