using Entity;
using Microsoft.AspNetCore.Mvc;
using Repository;
using Service;
using webAPI.Controllers;
using webAPI.Tests.Helpers;

namespace webAPI.Tests.Integration;

[Collection(DatabaseCollection.Name)]
[Trait("Category", "Integration")]
public class ProductsIntegrationTests : IntegrationTestBase
{
    private readonly ProductsController _controller;
    private Category _toys = null!;
    private Category _books = null!;

    public ProductsIntegrationTests(DatabaseFixture fixture) : base(fixture)
    {
        var productsService = new ProductsService(new ProductsRepository(_context));
        _controller = new ProductsController(productsService, TestMapper.Create());
    }

    private async Task SeedProductsAsync()
    {
        _toys = new Category { CategoryName = "Toys" };
        _books = new Category { CategoryName = "Books" };
        await SaveSeedAsync(
            CreateProduct("Red Ball", 10, "Soft red ball", _toys),
            CreateProduct("Novel", 20, "Long story", _books),
            CreateProduct("Blue Ball", 30, "Hard blue ball", _toys),
            CreateProduct("Comic", 40, "Funny story", _books),
            CreateProduct("Doll", 50, "Small doll", _toys));
    }

    private static Product CreateProduct(string name, decimal price, string description, Category category) => new()
    {
        ProductName = name,
        Price = price,
        Description = description,
        ImageName = $"{name}.png",
        Category = category
    };

    private async Task<List<Product>> GetProductsAsync(
        string? desc = null, decimal? minPrice = null, decimal? maxPrice = null,
        int?[]? categoryIds = null, int position = 1, int skip = 8)
    {
        var response = await _controller.Get(position, skip, desc, minPrice, maxPrice, categoryIds ?? Array.Empty<int?>());
        var ok = Assert.IsType<OkObjectResult>(response);
        return AnonymousObject.Read<IEnumerable<Product>>(ok.Value!, "items").ToList();
    }

    [Fact]
    public async Task Get_NoFilters_ReturnsAllSortedByPrice()
    {
        await SeedProductsAsync();

        var products = await GetProductsAsync();

        Assert.Equal(new[] { 10m, 20m, 30m, 40m, 50m }, products.Select(p => p.Price));
    }

    [Fact]
    public async Task Get_NoFilters_ReturnsCategoryNameForEveryProduct()
    {
        await SeedProductsAsync();

        var products = await GetProductsAsync();

        Assert.All(products, p => Assert.False(string.IsNullOrEmpty(p.Category?.CategoryName)));
    }

    [Fact]
    public async Task Get_ByDescription_ReturnsMatchingProducts()
    {
        await SeedProductsAsync();

        var products = await GetProductsAsync(desc: "story");

        Assert.Equal(new[] { "Novel", "Comic" }, products.Select(p => p.ProductName));
    }

    [Theory]
    [InlineData(20, null, new[] { 20, 30, 40, 50 })]
    [InlineData(null, 30, new[] { 10, 20, 30 })]
    [InlineData(20, 40, new[] { 20, 30, 40 })]
    [InlineData(30, 30, new[] { 30 })]
    public async Task Get_ByPriceRange_ReturnsProductsInRangeIncludingBounds(int? minPrice, int? maxPrice, int[] expectedPrices)
    {
        await SeedProductsAsync();

        var products = await GetProductsAsync(minPrice: minPrice, maxPrice: maxPrice);

        Assert.Equal(expectedPrices.Select(p => (decimal)p), products.Select(p => p.Price));
    }

    [Fact]
    public async Task Get_MinPriceAboveMaxPrice_ReturnsEmptyList()
    {
        await SeedProductsAsync();

        var products = await GetProductsAsync(minPrice: 50, maxPrice: 10);

        Assert.Empty(products);
    }

    [Fact]
    public async Task Get_BySingleCategory_ReturnsOnlyThatCategory()
    {
        await SeedProductsAsync();

        var products = await GetProductsAsync(categoryIds: new int?[] { _toys.Id });

        Assert.All(products, p => Assert.Equal(_toys.Id, p.CategoryId));
        Assert.Equal(3, products.Count);
    }

    [Fact]
    public async Task Get_ByMultipleCategories_ReturnsAllOfThem()
    {
        await SeedProductsAsync();

        var products = await GetProductsAsync(categoryIds: new int?[] { _toys.Id, _books.Id });

        Assert.Equal(5, products.Count);
    }

    [Fact]
    public async Task Get_UnknownCategory_ReturnsEmptyList()
    {
        await SeedProductsAsync();

        var products = await GetProductsAsync(categoryIds: new int?[] { 999999 });

        Assert.Empty(products);
    }

    [Fact]
    public async Task Get_CombinedFilters_AppliesAllOfThem()
    {
        await SeedProductsAsync();

        var products = await GetProductsAsync(desc: "ball", maxPrice: 20, categoryIds: new int?[] { _toys.Id });

        Assert.Equal("Red Ball", Assert.Single(products).ProductName);
    }

    [Fact]
    public async Task Get_NoMatch_ReturnsEmptyList()
    {
        await SeedProductsAsync();

        var products = await GetProductsAsync(desc: "zzz");

        Assert.Empty(products);
    }

    [Fact]
    public async Task Get_NullCategories_ReturnsAll()
    {
        await SeedProductsAsync();

        var response = await _controller.Get(1, 8, null, null, null, null!);

        var ok = Assert.IsType<OkObjectResult>(response);
        Assert.Equal(5, AnonymousObject.Read<IEnumerable<Product>>(ok.Value!, "items").Count());
    }

    [Fact]
    public async Task Get_SecondPage_ReturnsOnlyThatPage()
    {
        await SeedProductsAsync();

        var products = await GetProductsAsync(position: 2, skip: 2);

        Assert.Equal(new[] { 30m, 40m }, products.Select(p => p.Price));
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsProductWithCategoryName()
    {
        var product = CreateProduct("Red Ball", 10, "Soft red ball", new Category { CategoryName = "Toys" });
        await SaveSeedAsync(product);

        var result = await _controller.Get(product.Id);

        Assert.Equal("Toys", result.Category?.CategoryName);
    }

    [Fact]
    public async Task GetById_MissingId_ReturnsNull()
    {
        var result = await _controller.Get(999999);

        Assert.Null(result);
    }
}
