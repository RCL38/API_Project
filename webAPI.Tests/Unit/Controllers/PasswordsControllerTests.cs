using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Repositories;
using Services;
using webAPI.Controllers;
using webAPI.Tests.Helpers;

namespace webAPI.Tests.Unit.Controllers;

// The password endpoint is POST api/Users/password, an action of UsersController.
[Trait("Category", "Unit")]
public class PasswordsControllerTests
{
    private static UsersController CreateController(IUserService userService) =>
        new(userService, NullLogger<UsersController>.Instance, TestMapper.Create());

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(4)]
    public void Post_ReturnsOkWithServiceScore(int score)
    {
        var userService = new Mock<IUserService>();
        userService.Setup(s => s.ValidatePassword("any password")).Returns(score);
        var controller = CreateController(userService.Object);

        var result = controller.Post("any password");

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(score, ok.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Post_EmptyPassword_ReturnsZero(string? password)
    {
        var realUserService = new UsersService(new Mock<IUsersRepository>().Object, new ConfigurationBuilder().Build());
        var controller = CreateController(realUserService);

        var result = controller.Post(password!);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(0, ok.Value);
    }
}
