using Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using Repositories;
using Services;

namespace webAPI.Tests.Unit.Services;

[Trait("Category", "Unit")]
public class UserServiceTests
{
    // Scores measured with zxcvbn-core 7.0.92
    private const string StrongPassword = "Gx7!pLq9#vR2zT"; // 4
    private const string Score3Password = "blue42Lamp!";    // 3
    private const string Score2Password = "Tr0ub4dour&3";   // 2
    private const string Score1Password = "שלום";           // 1
    private const string WeakPassword = "123";              // 0

    private readonly Mock<IUsersRepository> _userRepository = new();

    private UsersService CreateService(string? passwordStrengthRequired = "3")
    {
        var settings = new Dictionary<string, string?>();
        if (passwordStrengthRequired != null)
            settings["PasswordStrengthRequired"] = passwordStrengthRequired;
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        return new UsersService(_userRepository.Object, configuration);
    }

    private static User CreateUser(string password = StrongPassword, string email = "dana@test.com") =>
        new() { Email = email, Password = password, FirstName = "Dana", LastName = "Levi" };

    private void SetupExistingUser(int id) =>
        _userRepository.Setup(r => r.GetUserById(id)).ReturnsAsync(new User { Id = id, Email = "dana@test.com" });

    [Fact]
    public async Task GetUserById_ExistingId_ReturnsUser()
    {
        var user = new User { Id = 1, Email = "dana@test.com" };
        _userRepository.Setup(r => r.GetUserById(1)).ReturnsAsync(user);

        var result = await CreateService().GetUserById(1);

        Assert.Same(user, result);
    }

    [Fact]
    public async Task GetUserById_MissingId_ReturnsNull()
    {
        _userRepository.Setup(r => r.GetUserById(99)).ReturnsAsync((User)null!);

        var result = await CreateService().GetUserById(99);

        Assert.Null(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetUserById_ZeroOrNegativeId_ReturnsNull(int id)
    {
        _userRepository.Setup(r => r.GetUserById(id)).ReturnsAsync((User)null!);

        var result = await CreateService().GetUserById(id);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddUser_ValidUser_ReturnsSavedUser()
    {
        var newUser = CreateUser();
        var savedUser = new User { Id = 5, Email = "dana@test.com" };
        _userRepository.Setup(r => r.AddUser(newUser)).ReturnsAsync(savedUser);

        var result = await CreateService().AddUser(newUser);

        Assert.Equal(5, result.Id);
    }

    [Fact]
    public async Task AddUser_WeakPassword_ReturnsNullAndDoesNotSave()
    {
        var result = await CreateService().AddUser(CreateUser(WeakPassword));

        Assert.Null(result);
        _userRepository.Verify(r => r.AddUser(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task AddUser_ScoreEqualToConfiguredMinimum_IsSaved()
    {
        var newUser = CreateUser(Score3Password);
        _userRepository.Setup(r => r.AddUser(newUser)).ReturnsAsync(newUser);

        var result = await CreateService(passwordStrengthRequired: "3").AddUser(newUser);

        Assert.Same(newUser, result);
    }

    [Fact]
    public async Task AddUser_ScoreBelowConfiguredMinimum_ReturnsNull()
    {
        var result = await CreateService(passwordStrengthRequired: "4").AddUser(CreateUser(Score3Password));

        Assert.Null(result);
    }

    [Theory]
    [InlineData(Score2Password, true)]
    [InlineData(Score1Password, false)]
    public async Task AddUser_NoPasswordSetting_UsesMinimumOf2(string password, bool expectedSaved)
    {
        var newUser = CreateUser(password);
        _userRepository.Setup(r => r.AddUser(newUser)).ReturnsAsync(newUser);

        var result = await CreateService(passwordStrengthRequired: null).AddUser(newUser);

        Assert.Equal(expectedSaved, result != null);
    }

    [Fact]
    public async Task AddUser_EmailLongerThan50Chars_ReturnsNullAndDoesNotSave()
    {
        var newUser = CreateUser(email: new string('a', 45) + "@test.com");

        var result = await CreateService().AddUser(newUser);

        Assert.Null(result);
        _userRepository.Verify(r => r.AddUser(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task AddUser_EmailExactly50Chars_IsSaved()
    {
        var newUser = CreateUser(email: new string('a', 41) + "@test.com");
        _userRepository.Setup(r => r.AddUser(newUser)).ReturnsAsync(newUser);

        var result = await CreateService().AddUser(newUser);

        Assert.Same(newUser, result);
    }

    [Fact]
    public async Task AddUser_RepositoryThrows_ExceptionIsNotSwallowed()
    {
        var newUser = CreateUser();
        _userRepository.Setup(r => r.AddUser(newUser)).ThrowsAsync(new DbUpdateException("Save failed"));

        await Assert.ThrowsAsync<DbUpdateException>(() => CreateService().AddUser(newUser));
    }

    [Fact]
    public async Task Login_CorrectCredentials_ReturnsUser()
    {
        var credentials = new UserLogIn { Email = "dana@test.com", Password = StrongPassword };
        var user = new User { Id = 1, Email = "dana@test.com" };
        _userRepository.Setup(r => r.GetUserByEmailAndPassword(credentials)).ReturnsAsync(user);

        var result = await CreateService().Login(credentials);

        Assert.Same(user, result);
    }

    [Fact]
    public async Task Login_WrongCredentials_ReturnsNull()
    {
        var credentials = new UserLogIn { Email = "dana@test.com", Password = "wrong" };
        _userRepository.Setup(r => r.GetUserByEmailAndPassword(credentials)).ReturnsAsync((User)null!);

        var result = await CreateService().Login(credentials);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateUser_ValidUser_ReturnsUpdatedUser()
    {
        var user = CreateUser();
        var updatedUser = new User { Id = 3, FirstName = "Dana" };
        SetupExistingUser(3);
        _userRepository.Setup(r => r.UpdateUser(3, user)).ReturnsAsync(updatedUser);

        var result = await CreateService().UpdateUser(3, user);

        Assert.Same(updatedUser, result);
    }

    [Fact]
    public async Task UpdateUser_MissingId_ReturnsNullAndDoesNotUpdate()
    {
        _userRepository.Setup(r => r.GetUserById(99)).ReturnsAsync((User)null!);

        var result = await CreateService().UpdateUser(99, CreateUser());

        Assert.Null(result);
        _userRepository.Verify(r => r.UpdateUser(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task UpdateUser_WeakPassword_ReturnsNullAndDoesNotUpdate()
    {
        SetupExistingUser(3);

        var result = await CreateService().UpdateUser(3, CreateUser(WeakPassword));

        Assert.Null(result);
        _userRepository.Verify(r => r.UpdateUser(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task UpdateUser_ScoreBelowConfiguredMinimum_ReturnsNull()
    {
        var user = CreateUser(Score3Password);
        SetupExistingUser(3);
        _userRepository.Setup(r => r.UpdateUser(3, user)).ReturnsAsync(user);

        var result = await CreateService(passwordStrengthRequired: "4").UpdateUser(3, user);

        Assert.Null(result);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("password")]
    [InlineData("qwerty")]
    [InlineData("aaaaaa")]
    public void ValidatePassword_WeakPassword_ReturnsLowScore(string password)
    {
        var score = CreateService().ValidatePassword(password);

        Assert.True(score < 3);
    }

    [Theory]
    [InlineData("Gx7!pLq9#vR2zT")]
    [InlineData("T9#mq!Lz2@Wv8x")]
    public void ValidatePassword_StrongPassword_ReturnsHighScore(string password)
    {
        var score = CreateService().ValidatePassword(password);

        Assert.True(score >= 3);
    }

    [Fact]
    public void ValidatePassword_EmptyPassword_ReturnsZero()
    {
        var score = CreateService().ValidatePassword("");

        Assert.Equal(0, score);
    }

    [Fact]
    public void ValidatePassword_NullPassword_ReturnsZero()
    {
        var score = CreateService().ValidatePassword(null!);

        Assert.Equal(0, score);
    }

    [Fact]
    public void ValidatePassword_OnlySpaces_ReturnsLowScore()
    {
        var score = CreateService().ValidatePassword("        ");

        Assert.True(score < 3);
    }

    [Theory]
    [InlineData("שלוםעולם")]
    [InlineData("סיסמה123")]
    public void ValidatePassword_HebrewPassword_ReturnsScoreBetween0And4(string password)
    {
        var score = CreateService().ValidatePassword(password);

        Assert.InRange(score, 0, 4);
    }

    [Fact]
    public void ValidatePassword_VeryLongPassword_ReturnsScoreBetween0And4()
    {
        var password = string.Concat(Enumerable.Repeat("Gx7!pLq9#v", 20));

        var score = CreateService().ValidatePassword(password);

        Assert.InRange(score, 0, 4);
    }
}
