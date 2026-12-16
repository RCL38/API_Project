using Entity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Service;
using webAPI.Controllers;
using webAPI.Tests.Helpers;

namespace webAPI.Tests.Unit.Controllers;

[Trait("Category", "Unit")]
public class ProductsControllerTests
{
    private readonly Mock<IProductsService> _productsService = new();
    private readonly ProductsController _controller;

    public ProductsControllerTests()
    {
        _controller = new ProductsController(_productsService.Object, TestMapper.Create());
    }

    private static Product CreateProduct(int id, string name, string categoryName) => new()
    {
        Id = id,
        ProductName = name,
        Price = 10m * id,
        Description = $"{name} description",
        ImageName = $"{name}.png",
        Category = new Category { Id = id, CategoryName = categoryName }
    };

    private void SetupListing(IEnumerable<Product> items, int totalCount) =>
        _productsService
            .Setup(s => s.GetAllProducts(1, 8, null, null, null, It.IsAny<int?[]>()))
            .ReturnsAsync((items, totalCount));

    [Fact]
    public async Task Get_ReturnsOkWithProductsAndTotalCount()
    {
        SetupListing(new List<Product> { CreateProduct(1, "Ball", "Toys"), CreateProduct(2, "Novel", "Books") }, 2);

        var response = await _controller.Get(1, 8, null, null, null, Array.Empty<int?>());

        var ok = Assert.IsType<OkObjectResult>(response);
        var products = AnonymousObject.Read<IEnumerable<Product>>(ok.Value!, "items");
        Assert.Equal(new[] { "Toys", "Books" }, products.Select(p => p.Category.CategoryName));
        Assert.Equal(2, AnonymousObject.Read<int>(ok.Value!, "totalCount"));
    }

    [Fact]
    public async Task Get_WithFilters_PassesFiltersToService()
    {
        int?[] categoryIds = { 1, 2 };
        _productsService
            .Setup(s => s.GetAllProducts(2, 4, "red", 10, 50, categoryIds))
            .ReturnsAsync((new List<Product>(), 0));

        await _controller.Get(2, 4, "red", 10, 50, categoryIds);

        _productsService.Verify(s => s.GetAllProducts(2, 4, "red", 10, 50, categoryIds), Times.Once);
    }

    [Fact]
    public async Task Get_NoProducts_ReturnsOkWithEmptyList()
    {
        SetupListing(new List<Product>(), 0);

        var response = await _controller.Get(1, 8, null, null, null, Array.Empty<int?>());

        var ok = Assert.IsType<OkObjectResult>(response);
        Assert.Empty(AnonymousObject.Read<IEnumerable<Product>>(ok.Value!, "items"));
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsProduct()
    {
        _productsService.Setup(s => s.GetProductById(3)).ReturnsAsync(CreateProduct(3, "Ball", "Toys"));

        var product = await _controller.Get(3);

        Assert.Equal("Toys", product.Category.CategoryName);
    }

    [Fact]
    public async Task GetById_MissingId_ReturnsNull()
    {
        _productsService.Setup(s => s.GetProductById(99)).ReturnsAsync((Product)null!);

        var product = await _controller.Get(99);

        Assert.Null(product);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetById_ZeroOrNegativeId_ReturnsNull(int id)
    {
        _productsService.Setup(s => s.GetProductById(id)).ReturnsAsync((Product)null!);

        var product = await _controller.Get(id);

        Assert.Null(product);
    }
}
