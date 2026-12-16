using DTO;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Moq;
using Service;
using webAPI.Controllers;
using webAPI.Tests.Helpers;

namespace webAPI.Tests.Unit.Controllers;

[Trait("Category", "Unit")]
public class OrdersControllerTests
{
    private static readonly DateOnly OrderDate = new(2026, 12, 6);

    private readonly Mock<IOrdersService> _orderService = new();
    private readonly OrdersController _controller;

    public OrdersControllerTests()
    {
        _controller = new OrdersController(_orderService.Object, TestMapper.Create());
    }

    private static Order CreateOrder(int id = 10) => new()
    {
        Id = id,
        UserId = 1,
        Date = OrderDate,
        OrderSum = 75m,
        OrderItems = new List<OrderItem>
        {
            new() { ProductId = 4, Quantity = 2, Product = new Product { ProductName = "Ball" } }
        }
    };

    private static OrderDTOGet CreateRequest(params OrderItemDto[] items) =>
        new(0, OrderDate, 75m, items.ToList());

    [Fact]
    public async Task GetById_ExistingId_ReturnsOrderDTOGet()
    {
        _orderService.Setup(s => s.GetOrderById(10)).ReturnsAsync(CreateOrder(10));

        var order = await _controller.Get(10);

        Assert.Equal(10, order.Id);
    }

    [Fact]
    public async Task GetById_MissingId_ReturnsNull()
    {
        _orderService.Setup(s => s.GetOrderById(99)).ReturnsAsync((Order)null!);

        var order = await _controller.Get(99);

        Assert.Null(order);
    }

    [Fact]
    public async Task Post_ValidOrder_ReturnsCreatedAtGet()
    {
        _orderService.Setup(s => s.AddOrder(It.IsAny<Order>())).ReturnsAsync(CreateOrder(10));

        var response = await _controller.Post(CreateRequest(new OrderItemDto("Ball", 2)));

        var created = Assert.IsType<CreatedAtActionResult>(response);
        Assert.Equal("Get", created.ActionName);
        Assert.Equal(10, created.RouteValues!["id"]);
        Assert.IsType<OrderDTOGet>(created.Value);
    }

    [Fact]
    public async Task Post_ValidOrder_PassesItemsToService()
    {
        _orderService.Setup(s => s.AddOrder(It.IsAny<Order>())).ReturnsAsync(CreateOrder());

        await _controller.Post(CreateRequest(new OrderItemDto("Ball", 2), new OrderItemDto("Book", 1)));

        _orderService.Verify(s => s.AddOrder(It.Is<Order>(o => o.OrderItems.Count == 2)), Times.Once);
    }

    [Fact]
    public async Task Post_ServiceReturnsNull_ReturnsBadRequest()
    {
        _orderService.Setup(s => s.AddOrder(It.IsAny<Order>())).ReturnsAsync((Order)null!);

        var response = await _controller.Post(CreateRequest(new OrderItemDto("Ball", 2)));

        Assert.Equal(400, Assert.IsAssignableFrom<IStatusCodeActionResult>(response).StatusCode);
    }
}
