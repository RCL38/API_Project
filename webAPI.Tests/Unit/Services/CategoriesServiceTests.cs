using Entity;
using Moq;
using Repository;
using Service;

namespace webAPI.Tests.Unit.Services;

[Trait("Category", "Unit")]
public class CategoriesServiceTests
{
    private readonly Mock<ICategoriesRepository> _categoriesRepository = new();
    private readonly CategoryService _categoriesService;

    public CategoriesServiceTests()
    {
        _categoriesService = new CategoryService(_categoriesRepository.Object);
    }

    [Fact]
    public async Task GetAllCategories_ReturnsAllCategories()
    {
        var categories = new List<Category>
        {
            new() { Id = 1, CategoryName = "Toys" },
            new() { Id = 2, CategoryName = "Books" }
        };
        _categoriesRepository.Setup(r => r.GetAllCategories()).ReturnsAsync(categories);

        var result = await _categoriesService.GetAllCategories();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetAllCategories_NoCategories_ReturnsEmpty()
    {
        _categoriesRepository.Setup(r => r.GetAllCategories()).ReturnsAsync(new List<Category>());

        var result = await _categoriesService.GetAllCategories();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllCategories_RepositoryThrows_ExceptionIsNotSwallowed()
    {
        _categoriesRepository
            .Setup(r => r.GetAllCategories())
            .ThrowsAsync(new InvalidOperationException("Database unavailable"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _categoriesService.GetAllCategories());
    }
}
