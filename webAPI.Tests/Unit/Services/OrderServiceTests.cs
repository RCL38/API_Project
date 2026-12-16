using Entity;
using Microsoft.EntityFrameworkCore;
using Moq;
using Repository;
using Service;

namespace webAPI.Tests.Unit.Services;

[Trait("Category", "Unit")]
public class OrderServiceTests
{
    private const int ExistingUserId = 1;
    private const int ExistingProductId = 4;

    private readonly Mock<IOrdersRepository> _orderRepository = new();
    private readonly OrdersService _orderService;

    public OrderServiceTests()
    {
        _orderService = new OrdersService(_orderRepository.Object);
    }

    private static Order CreateOrder(params int[] productIds) => new()
    {
        UserId = ExistingUserId,
        OrderSum = 100,
        OrderItems = productIds.Select(id => new OrderItem { ProductId = id, Quantity = 1 }).ToList()
    };

    [Fact]
    public async Task AddOrder_ValidOrder_ReturnsSavedOrder()
    {
        var newOrder = CreateOrder(ExistingProductId);
        var savedOrder = new Order { Id = 10, OrderSum = 100 };
        _orderRepository.Setup(r => r.AddOrder(newOrder)).ReturnsAsync(savedOrder);

        var result = await _orderService.AddOrder(newOrder);

        Assert.Equal(10, result.Id);
    }

    [Fact]
    public async Task AddOrder_WithoutItems_ReturnsNullAndDoesNotSave()
    {
        var newOrder = CreateOrder();

        var result = await _orderService.AddOrder(newOrder);

        Assert.Null(result);
        _orderRepository.Verify(r => r.AddOrder(It.IsAny<Order>()), Times.Never);
    }

    [Fact]
    public async Task AddOrder_RepositoryThrows_ExceptionIsNotSwallowed()
    {
        var newOrder = CreateOrder(ExistingProductId);
        _orderRepository.Setup(r => r.AddOrder(newOrder)).ThrowsAsync(new DbUpdateException("Save failed"));

        await Assert.ThrowsAsync<DbUpdateException>(() => _orderService.AddOrder(newOrder));
    }

    [Fact]
    public async Task GetOrderById_ExistingId_ReturnsOrder()
    {
        var order = new Order { Id = 10, OrderSum = 100 };
        _orderRepository.Setup(r => r.GetOrderById(10)).ReturnsAsync(order);

        var result = await _orderService.GetOrderById(10);

        Assert.Same(order, result);
    }

    [Fact]
    public async Task GetOrderById_MissingId_ReturnsNull()
    {
        _orderRepository.Setup(r => r.GetOrderById(99)).ReturnsAsync((Order)null!);

        var result = await _orderService.GetOrderById(99);

        Assert.Null(result);
    }
}
