using Entity;
using Moq;
using Repository;
using Service;

namespace webAPI.Tests.Unit.Services;

[Trait("Category", "Unit")]
public class ProductsServiceTests
{
    private readonly Mock<IProductsRepository> _productsRepository = new();
    private readonly ProductsService _productsService;

    public ProductsServiceTests()
    {
        _productsService = new ProductsService(_productsRepository.Object);
    }

    private void SetupListing(IEnumerable<Product> items, int totalCount = 0) =>
        _productsRepository
            .Setup(r => r.GetAllProducts(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>(),
                It.IsAny<decimal?>(), It.IsAny<decimal?>(), It.IsAny<int?[]>()))
            .ReturnsAsync((items, totalCount));

    [Fact]
    public async Task GetAllProducts_WithFilters_PassesFiltersToRepository()
    {
        int?[] categoryIds = { 1, 2 };
        SetupListing(new List<Product>());

        await _productsService.GetAllProducts(2, 4, "red", 10, 50, categoryIds);

        _productsRepository.Verify(r => r.GetAllProducts(2, 4, "red", 10, 50, categoryIds), Times.Once);
    }

    [Fact]
    public async Task GetAllProducts_ReturnsRepositoryResult()
    {
        var products = new List<Product>
        {
            new() { Id = 1, ProductName = "Ball" },
            new() { Id = 2, ProductName = "Book" },
            new() { Id = 3, ProductName = "Doll" }
        };
        SetupListing(products, totalCount: 3);

        var (items, totalCount) = await _productsService.GetAllProducts(1, 8, null, null, null, Array.Empty<int?>());

        Assert.Same(products, items);
        Assert.Equal(3, totalCount);
    }

    [Fact]
    public async Task GetProductById_ExistingId_ReturnsProduct()
    {
        var product = new Product { Id = 2, ProductName = "Book" };
        _productsRepository.Setup(r => r.GetProductById(2)).ReturnsAsync(product);

        var result = await _productsService.GetProductById(2);

        Assert.Same(product, result);
    }

    [Fact]
    public async Task GetProductById_MissingId_ReturnsNull()
    {
        _productsRepository.Setup(r => r.GetProductById(99)).ReturnsAsync((Product)null!);

        var result = await _productsService.GetProductById(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllProducts_NullCategories_PassesNullToRepository()
    {
        SetupListing(new List<Product>());

        await _productsService.GetAllProducts(1, 8, null, null, null, null!);

        _productsRepository.Verify(r => r.GetAllProducts(1, 8, null, null, null, null!), Times.Once);
    }

    [Fact]
    public async Task GetAllProducts_MinPriceAboveMaxPrice_PassesValuesAsIs()
    {
        SetupListing(new List<Product>());

        var (items, _) = await _productsService.GetAllProducts(1, 8, null, 100, 10, Array.Empty<int?>());

        Assert.Empty(items);
        _productsRepository.Verify(r => r.GetAllProducts(1, 8, null, 100, 10, It.IsAny<int?[]>()), Times.Once);
    }

    [Fact]
    public async Task GetAllProducts_RepositoryReturnsEmpty_ReturnsEmpty()
    {
        SetupListing(new List<Product>());

        var (items, totalCount) = await _productsService.GetAllProducts(1, 8, "zzz", null, null, Array.Empty<int?>());

        Assert.Empty(items);
        Assert.Equal(0, totalCount);
    }
}
