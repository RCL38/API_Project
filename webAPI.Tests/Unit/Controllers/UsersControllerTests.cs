using DTO;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using webAPI.Controllers;
using webAPI.Tests.Helpers;

namespace webAPI.Tests.Unit.Controllers;

// Password strength is checked in UsersService, so those cases are in UserServiceTests.
// Here the service mock returns null to simulate a rejected user.
[Trait("Category", "Unit")]
public class UsersControllerTests
{
    private const string StrongPassword = "Gx7!pLq9#vR2zT";

    private readonly Mock<IUserService> _userService = new();
    private readonly UsersController _controller;

    public UsersControllerTests()
    {
        _controller = new UsersController(_userService.Object, NullLogger<UsersController>.Instance, TestMapper.Create());
    }

    private static User CreateUser(int id = 7) =>
        new() { Id = id, Email = "dana@test.com", Password = StrongPassword, FirstName = "Dana", LastName = "Levi" };

    private static UserDto CreateUserDto(int id = 7) => new("Dana", "Levi", "dana@test.com", id);

    private static UserDtoRegister CreateRequest(string password = StrongPassword) =>
        new("Dana", "Levi", "dana@test.com", password);

    [Fact]
    public async Task Get_ExistingId_ReturnsOkWithUserDto()
    {
        _userService.Setup(s => s.GetUserById(7)).ReturnsAsync(CreateUser());

        var response = await _controller.Get(7);

        var ok = Assert.IsType<OkObjectResult>(response);
        Assert.Equal(CreateUserDto(7), ok.Value);
    }

    [Fact]
    public async Task Get_MissingId_ReturnsNoContent()
    {
        _userService.Setup(s => s.GetUserById(99)).ReturnsAsync((User)null!);

        var response = await _controller.Get(99);

        Assert.IsType<NoContentResult>(response);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Get_ZeroOrNegativeId_ReturnsNoContent(int id)
    {
        _userService.Setup(s => s.GetUserById(id)).ReturnsAsync((User)null!);

        var response = await _controller.Get(id);

        Assert.IsType<NoContentResult>(response);
    }

    [Fact]
    public async Task Post_ServiceReturnsUser_ReturnsCreatedAtGet()
    {
        _userService.Setup(s => s.AddUser(It.IsAny<User>())).ReturnsAsync(CreateUser(7));

        var response = await _controller.Post(CreateRequest());

        var created = Assert.IsType<CreatedAtActionResult>(response.Result);
        Assert.Equal("Get", created.ActionName);
        Assert.Equal(7, created.RouteValues!["id"]);
        Assert.IsType<UserDto>(created.Value);
    }

    [Fact]
    public async Task Post_ServiceReturnsUser_PassesMappedUserToService()
    {
        _userService.Setup(s => s.AddUser(It.IsAny<User>())).ReturnsAsync(CreateUser());

        await _controller.Post(CreateRequest());

        _userService.Verify(s => s.AddUser(It.Is<User>(u =>
            u.Email == "dana@test.com" && u.Password == StrongPassword && u.FirstName == "Dana" && u.LastName == "Levi")), Times.Once);
    }

    [Fact]
    public async Task Post_ServiceReturnsNull_ReturnsBadRequest()
    {
        _userService.Setup(s => s.AddUser(It.IsAny<User>())).ReturnsAsync((User)null!);

        var response = await _controller.Post(CreateRequest("123"));

        Assert.IsType<BadRequestResult>(response.Result);
    }

    [Fact]
    public async Task Login_CorrectCredentials_ReturnsOkWithUserDto()
    {
        _userService.Setup(s => s.Login(It.IsAny<UserLogIn>())).ReturnsAsync(CreateUser(7));

        var response = await _controller.Post(new UserDtoLogin("dana@test.com", StrongPassword));

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(CreateUserDto(7), ok.Value);
    }

    [Fact]
    public async Task Login_CorrectCredentials_PassesEmailAndPasswordToService()
    {
        _userService.Setup(s => s.Login(It.IsAny<UserLogIn>())).ReturnsAsync(CreateUser());

        await _controller.Post(new UserDtoLogin("dana@test.com", StrongPassword));

        _userService.Verify(s => s.Login(It.Is<UserLogIn>(u =>
            u.Email == "dana@test.com" && u.Password == StrongPassword)), Times.Once);
    }

    [Fact]
    public async Task Login_WrongCredentials_ReturnsUnauthorized()
    {
        _userService.Setup(s => s.Login(It.IsAny<UserLogIn>())).ReturnsAsync((User)null!);

        var response = await _controller.Post(new UserDtoLogin("dana@test.com", "wrong"));

        Assert.IsType<UnauthorizedResult>(response.Result);
    }

    [Fact]
    public async Task Put_ServiceReturnsUser_ReturnsOkWithUpdatedUser()
    {
        _userService.Setup(s => s.UpdateUser(5, It.IsAny<User>())).ReturnsAsync(CreateUser(5));

        var response = await _controller.Put(5, CreateUserDto(5));

        var ok = Assert.IsType<OkObjectResult>(response);
        Assert.Equal(5, Assert.IsType<UserDto>(ok.Value).Id);
    }

    [Fact]
    public async Task Put_ServiceReturnsUser_PassesIdToService()
    {
        _userService.Setup(s => s.UpdateUser(5, It.IsAny<User>())).ReturnsAsync(CreateUser(5));

        await _controller.Put(5, CreateUserDto(5));

        _userService.Verify(s => s.UpdateUser(5, It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task Put_ServiceReturnsNull_ReturnsBadRequest()
    {
        _userService.Setup(s => s.UpdateUser(5, It.IsAny<User>())).ReturnsAsync((User)null!);

        var response = await _controller.Put(5, CreateUserDto(5));

        Assert.IsType<BadRequestResult>(response);
    }
}
