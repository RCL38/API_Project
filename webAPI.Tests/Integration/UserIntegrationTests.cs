using DTO;
using Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Repositories;
using Services;
using webAPI.Controllers;
using webAPI.Tests.Helpers;

namespace webAPI.Tests.Integration;

[Collection(DatabaseCollection.Name)]
[Trait("Category", "Integration")]
public class UserIntegrationTests : IntegrationTestBase
{
    private const string StrongPassword = "Gx7!pLq9#vR2zT";
    private readonly UsersController _controller;

    public UserIntegrationTests(DatabaseFixture fixture) : base(fixture)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["PasswordStrengthRequired"] = "3" })
            .Build();
        var userService = new UsersService(new UsersRepository(_context), configuration);
        _controller = new UsersController(userService, NullLogger<UsersController>.Instance, TestMapper.Create());
    }

    private async Task<User> SeedUserAsync()
    {
        var user = new User { Email = "dana@test.com", Password = StrongPassword, FirstName = "Dana", LastName = "Levi" };
        await SaveSeedAsync(user);
        return user;
    }

    [Fact]
    public async Task Post_StrongPassword_SavesUserToDatabase()
    {
        var response = await _controller.Post(new UserDtoRegister("Dana", "Levi", "dana@test.com", StrongPassword));

        var created = Assert.IsType<CreatedAtActionResult>(response.Result);
        var id = (int)created.RouteValues!["id"]!;
        _context.ChangeTracker.Clear();
        var saved = await _context.Users.FindAsync(id);
        Assert.NotNull(saved);
        Assert.Equal("dana@test.com", saved.Email);
    }

    [Fact]
    public async Task Post_WeakPassword_DoesNotSaveUser()
    {
        var response = await _controller.Post(new UserDtoRegister("Dana", "Levi", "dana@test.com", "123"));

        Assert.IsType<BadRequestResult>(response.Result);
        Assert.False(await _context.Users.AnyAsync());
    }

    [Fact]
    public async Task Post_EmailLongerThan50Chars_ReturnsBadRequest()
    {
        var longEmail = new string('a', 45) + "@test.com";

        var response = await _controller.Post(new UserDtoRegister("Dana", "Levi", longEmail, StrongPassword));

        Assert.Equal(400, Assert.IsAssignableFrom<IStatusCodeActionResult>(response.Result).StatusCode);
    }

    [Fact]
    public async Task Get_ExistingId_ReturnsUserFromDatabase()
    {
        var user = await SeedUserAsync();

        var response = await _controller.Get(user.Id);

        var ok = Assert.IsType<OkObjectResult>(response);
        Assert.Equal(new UserDto("Dana", "Levi", "dana@test.com", user.Id), ok.Value);
    }

    [Fact]
    public async Task Get_MissingId_ReturnsNoContent()
    {
        var response = await _controller.Get(999999);

        Assert.IsType<NoContentResult>(response);
    }

    [Fact]
    public async Task Login_CorrectCredentials_ReturnsOkWithUser()
    {
        var user = await SeedUserAsync();

        var response = await _controller.Post(new UserDtoLogin("dana@test.com", StrongPassword));

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Equal(user.Id, Assert.IsType<UserDto>(ok.Value).Id);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        await SeedUserAsync();

        var response = await _controller.Post(new UserDtoLogin("dana@test.com", "wrong"));

        Assert.IsType<UnauthorizedResult>(response.Result);
    }

    [Fact]
    public async Task Login_UnknownEmail_ReturnsUnauthorized()
    {
        await SeedUserAsync();

        var response = await _controller.Post(new UserDtoLogin("nobody@test.com", StrongPassword));

        Assert.IsType<UnauthorizedResult>(response.Result);
    }

    [Fact]
    public async Task Login_PasswordInDifferentCase_DoesNotLogIn()
    {
        await SeedUserAsync();

        var response = await _controller.Post(new UserDtoLogin("dana@test.com", StrongPassword.ToLower()));

        Assert.IsNotType<OkObjectResult>(response.Result);
    }

    [Fact]
    public async Task Put_ExistingId_SavesChanges()
    {
        var user = await SeedUserAsync();

        var response = await _controller.Put(user.Id, new UserDto("Rina", "Levi", "dana@test.com", user.Id));

        Assert.IsType<OkObjectResult>(response);
        _context.ChangeTracker.Clear();
        var saved = await _context.Users.FindAsync(user.Id);
        Assert.Equal("Rina", saved!.FirstName);
    }
}
