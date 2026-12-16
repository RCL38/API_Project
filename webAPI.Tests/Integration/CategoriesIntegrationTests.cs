using Entity;
using Repository;
using Service;
using webAPI.Controllers;
using webAPI.Tests.Helpers;

namespace webAPI.Tests.Integration;

[Collection(DatabaseCollection.Name)]
[Trait("Category", "Integration")]
public class CategoriesIntegrationTests : IntegrationTestBase
{
    private readonly CategoriesController _controller;

    public CategoriesIntegrationTests(DatabaseFixture fixture) : base(fixture)
    {
        var categoriesService = new CategoryService(new CategoriesRepository(_context));
        _controller = new CategoriesController(categoriesService, TestMapper.Create());
    }

    [Fact]
    public async Task Get_ReturnsSavedCategories()
    {
        await SaveSeedAsync(new Category { CategoryName = "Toys" }, new Category { CategoryName = "Books" });

        var categories = await _controller.Get();

        Assert.Equal(new[] { "Books", "Toys" }, categories.Select(c => c.CategoryName).OrderBy(n => n));
    }

    [Fact]
    public async Task Get_EmptyTable_ReturnsEmptyList()
    {
        var categories = await _controller.Get();

        Assert.Empty(categories);
    }
}
