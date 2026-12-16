using DTO;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Repository;
using Service;
using webAPI.Controllers;
using webAPI.Tests.Helpers;

namespace webAPI.Tests.Integration;

[Collection(DatabaseCollection.Name)]
[Trait("Category", "Integration")]
public class OrderIntegrationTests : IntegrationTestBase
{
    private static readonly DateOnly OrderDate = new(2026, 12, 6);

    private readonly OrdersController _controller;
    private User _user = null!;
    private Product _ball = null!;
    private Product _book = null!;

    public OrderIntegrationTests(DatabaseFixture fixture) : base(fixture)
    {
        var orderService = new OrdersService(new OrdersRepository(_context));
        _controller = new OrdersController(orderService, TestMapper.Create());
    }

    private async Task SeedUserAndProductsAsync()
    {
        var category = new Category { CategoryName = "Toys" };
        _user = new User { Email = "dana@test.com", Password = "Gx7!pLq9#vR2zT", FirstName = "Dana", LastName = "Levi" };
        _ball = new Product { ProductName = "Ball", Price = 10, Description = "Red ball", ImageName = "ball.png", Category = category };
        _book = new Product { ProductName = "Book", Price = 20, Description = "Novel", ImageName = "book.png", Category = category };
        await SaveSeedAsync(_user, _ball, _book);
    }

    private static OrderDTOGet CreateRequest(params OrderItemDto[] items) =>
        new(0, OrderDate, 40m, items.ToList());

    [Fact]
    public async Task Post_WithItems_SavesOrderAndItems()
    {
        await SeedUserAndProductsAsync();

        var response = await _controller.Post(CreateRequest(new OrderItemDto("Ball", 2), new OrderItemDto("Book", 1)));

        var created = Assert.IsType<CreatedAtActionResult>(response);
        var orderId = (int)created.RouteValues!["id"]!;
        _context.ChangeTracker.Clear();
        Assert.Equal(2, await _context.OrderItems.CountAsync(item => item.OrderId == orderId));
    }

    [Fact]
    public async Task Post_WithoutItems_ReturnsBadRequestAndDoesNotSave()
    {
        await SeedUserAndProductsAsync();

        var response = await _controller.Post(CreateRequest());

        Assert.Equal(400, Assert.IsAssignableFrom<IStatusCodeActionResult>(response).StatusCode);
        Assert.False(await _context.Orders.AnyAsync());
    }

    [Fact]
    public async Task Post_UnknownProduct_ReturnsBadRequest()
    {
        await SeedUserAndProductsAsync();

        var response = await _controller.Post(CreateRequest(new OrderItemDto("No such product", 1)));

        Assert.Equal(400, Assert.IsAssignableFrom<IStatusCodeActionResult>(response).StatusCode);
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsOrderWithItems()
    {
        await SeedUserAndProductsAsync();
        var order = new Order
        {
            UserId = _user.Id,
            Date = OrderDate,
            OrderSum = 40m,
            OrderItems = new List<OrderItem>
            {
                new() { ProductId = _ball.Id, Quantity = 2 },
                new() { ProductId = _book.Id, Quantity = 1 }
            }
        };
        await SaveSeedAsync(order);

        var dto = await _controller.Get(order.Id);

        Assert.Equal(new[] { "Ball", "Book" }, dto.OrderItems.Select(item => item.ProductName).OrderBy(n => n));
    }

    [Fact]
    public async Task GetById_MissingId_ReturnsNull()
    {
        var dto = await _controller.Get(999999);

        Assert.Null(dto);
    }
}
