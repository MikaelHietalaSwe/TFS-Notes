using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Moq;
using TFS.Api.DTOs;
using TFS.Api.Models;
using TFS.Api.Services;

namespace TFS.Api.Tests;

public class AuthServiceTests
{
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            Mock.Of<IUserStore<ApplicationUser>>(),
            null!, null!, null!, null!, null!, null!, null!, null!);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "ThisIsADevelopmentKeyThatMustBeAtLeast32BytesLong!",
                ["Jwt:Issuer"] = "TFS.Api",
                ["Jwt:Audience"] = "TFS.Api",
                ["Jwt:ExpirationInHours"] = "24"
            })
            .Build();

        _service = new AuthService(_userManagerMock.Object, configuration);
    }

    // ----- Register -----

    [Fact]
    public async Task RegisterAsync_ReturnsToken_WhenSuccessful()
    {
        var dto = new RegisterDto { Email = "test@example.com", Password = "Pass123" };
        _userManagerMock.Setup(u => u.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password))
            .ReturnsAsync(IdentityResult.Success);

        var result = await _service.RegisterAsync(dto);

        Assert.NotNull(result);
        Assert.False(string.IsNullOrEmpty(result.Token));
        Assert.True(result.Expiration > DateTime.UtcNow);
    }

    [Fact]
    public async Task RegisterAsync_ReturnsNull_WhenPasswordTooWeak()
    {
        var dto = new RegisterDto { Email = "test@example.com", Password = "weak" };
        _userManagerMock.Setup(u => u.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password))
            .ReturnsAsync(IdentityResult.Failed(
                new IdentityError { Code = "PasswordTooShort", Description = "Password too short." }));

        var result = await _service.RegisterAsync(dto);

        Assert.Null(result);
    }

    [Fact]
    public async Task RegisterAsync_ReturnsNull_WhenEmailAlreadyExists()
    {
        var dto = new RegisterDto { Email = "existing@example.com", Password = "Pass123" };
        _userManagerMock.Setup(u => u.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password))
            .ReturnsAsync(IdentityResult.Failed(
                new IdentityError { Code = "DuplicateEmail", Description = "Email already in use." }));

        var result = await _service.RegisterAsync(dto);

        Assert.Null(result);
    }

    [Fact]
    public async Task RegisterAsync_CreatesUserWithCorrectEmail()
    {
        var dto = new RegisterDto { Email = "test@example.com", Password = "Pass123" };
        _userManagerMock.Setup(u => u.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password))
            .Callback<ApplicationUser, string>((user, _) =>
            {
                Assert.Equal(dto.Email, user.Email);
                Assert.Equal(dto.Email, user.UserName);
            })
            .ReturnsAsync(IdentityResult.Success);

        await _service.RegisterAsync(dto);

        _userManagerMock.Verify(u => u.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password), Times.Once);
    }

    // ----- Login -----

    [Fact]
    public async Task LoginAsync_ReturnsToken_WhenCredentialsValid()
    {
        var dto = new LoginDto { Email = "test@example.com", Password = "Pass123" };
        var user = new ApplicationUser { Id = "user-1", Email = dto.Email, UserName = dto.Email };
        _userManagerMock.Setup(u => u.FindByEmailAsync(dto.Email)).ReturnsAsync(user);
        _userManagerMock.Setup(u => u.CheckPasswordAsync(user, dto.Password)).ReturnsAsync(true);

        var result = await _service.LoginAsync(dto);

        Assert.NotNull(result);
        Assert.False(string.IsNullOrEmpty(result.Token));
        Assert.True(result.Expiration > DateTime.UtcNow);
    }

    [Fact]
    public async Task LoginAsync_ReturnsNull_WhenUserNotFound()
    {
        var dto = new LoginDto { Email = "nobody@example.com", Password = "Pass123" };
        _userManagerMock.Setup(u => u.FindByEmailAsync(dto.Email)).ReturnsAsync((ApplicationUser?)null);

        var result = await _service.LoginAsync(dto);

        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_ReturnsNull_WhenPasswordIncorrect()
    {
        var dto = new LoginDto { Email = "test@example.com", Password = "WrongPass" };
        var user = new ApplicationUser { Id = "user-1", Email = dto.Email, UserName = dto.Email };
        _userManagerMock.Setup(u => u.FindByEmailAsync(dto.Email)).ReturnsAsync(user);
        _userManagerMock.Setup(u => u.CheckPasswordAsync(user, dto.Password)).ReturnsAsync(false);

        var result = await _service.LoginAsync(dto);

        Assert.Null(result);
    }

    // ----- Token -----

    [Fact]
    public async Task RegisterAsync_TokenExpiresIn24Hours()
    {
        var dto = new RegisterDto { Email = "test@example.com", Password = "Pass123" };
        _userManagerMock.Setup(u => u.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password))
            .ReturnsAsync(IdentityResult.Success);

        var result = await _service.RegisterAsync(dto);

        Assert.NotNull(result);
        var hoursUntilExpiry = (result.Expiration - DateTime.UtcNow).TotalHours;
        Assert.InRange(hoursUntilExpiry, 23.9, 24.1);
    }
}
