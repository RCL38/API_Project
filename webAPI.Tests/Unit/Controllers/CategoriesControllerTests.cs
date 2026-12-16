using DTO;
using Entity;
using Moq;
using Service;
using webAPI.Controllers;
using webAPI.Tests.Helpers;

namespace webAPI.Tests.Unit.Controllers;

[Trait("Category", "Unit")]
public class CategoriesControllerTests
{
    private readonly Mock<ICategoryService> _categoriesService = new();
    private readonly CategoriesController _controller;

    public CategoriesControllerTests()
    {
        _controller = new CategoriesController(_categoriesService.Object, TestMapper.Create());
    }

    [Fact]
    public async Task Get_ReturnsCategoryDTOs()
    {
        _categoriesService.Setup(s => s.GetAllCategories()).ReturnsAsync(new List<Category>
        {
            new() { Id = 1, CategoryName = "Toys" },
            new() { Id = 2, CategoryName = "Books" }
        });

        var categories = await _controller.Get();

        Assert.Equal(new[] { new CategoryDTO("Toys"), new CategoryDTO("Books") }, categories);
    }

    [Fact]
    public async Task Get_NoCategories_ReturnsEmptyList()
    {
        _categoriesService.Setup(s => s.GetAllCategories()).ReturnsAsync(new List<Category>());

        var categories = await _controller.Get();

        Assert.Empty(categories);
    }
}
