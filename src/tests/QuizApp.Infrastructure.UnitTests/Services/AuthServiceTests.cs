using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;
using QuizApp.Application.DTOs.Auth;
using QuizApp.Application.Interfaces.Auth;
using QuizApp.Infrastructure.Identity;
using QuizApp.Infrastructure.Services;

namespace QuizApp.Infrastructure.UnitTests.Services;

public class AuthServiceTests
{
    [Fact]
    public async Task LoginAsync_UserNotFound_ReturnsFailureWithoutCheckingPasswordOrGeneratingToken()
    {
        // Arrange
        var userManager = CreateUserManager();
        var signInManager = CreateSignInManager(userManager.Object);
        var jwtTokenGenerator = new Mock<IJwtTokenGenerator>();
        var service = new AuthService(userManager.Object, signInManager.Object, jwtTokenGenerator.Object);
        var dto = new LoginDto("missing@example.com", "password");
        userManager.Setup(manager => manager.FindByEmailAsync(dto.Email)).ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await service.LoginAsync(dto);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Equal(new[] { "Invalid email or password." }, result.Errors);
        userManager.Verify(manager => manager.FindByEmailAsync(dto.Email), Times.Once);
        signInManager.Verify(manager => manager.CheckPasswordSignInAsync(
            It.IsAny<ApplicationUser>(), It.IsAny<string>(), It.IsAny<bool>()), Times.Never);
        jwtTokenGenerator.Verify(generator => generator.GenerateToken(It.IsAny<IEnumerable<System.Security.Claims.Claim>>()), Times.Never);
    }

    [Fact]
    public void AuthService_ValidDependencies_CanBeConstructed()
    {
        // Arrange
        var userManager = CreateUserManager();
        var signInManager = CreateSignInManager(userManager.Object);
        var jwtTokenGenerator = new Mock<IJwtTokenGenerator>();

        // Act
        var service = new AuthService(userManager.Object, signInManager.Object, jwtTokenGenerator.Object);

        // Assert
        Assert.NotNull(service);
    }

    [Fact]
    public async Task LoginAsync_UserLockedOut_ReturnsLockedOutWithoutGeneratingToken()
    {
        // Arrange
        var userManager = CreateUserManager();
        var signInManager = CreateSignInManager(userManager.Object);
        var jwtTokenGenerator = new Mock<IJwtTokenGenerator>();
        var service = new AuthService(userManager.Object, signInManager.Object, jwtTokenGenerator.Object);
        var dto = new LoginDto("person@example.com", "password");
        var user = new ApplicationUser { Email = dto.Email };
        userManager.Setup(manager => manager.FindByEmailAsync(dto.Email)).ReturnsAsync(user);
        signInManager.Setup(manager => manager.CheckPasswordSignInAsync(user, dto.Password, true))
            .ReturnsAsync(SignInResult.LockedOut);

        // Act
        var result = await service.LoginAsync(dto);

        // Assert
        Assert.False(result.Succeeded);
        Assert.True(result.IsLockedOut);
        Assert.Null(result.Errors);
        signInManager.Verify(manager => manager.CheckPasswordSignInAsync(user, dto.Password, true), Times.Once);
        jwtTokenGenerator.Verify(generator => generator.GenerateToken(It.IsAny<IEnumerable<System.Security.Claims.Claim>>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_IncorrectPassword_ReturnsFailureWithoutGeneratingToken()
    {
        // Arrange
        var userManager = CreateUserManager();
        var signInManager = CreateSignInManager(userManager.Object);
        var jwtTokenGenerator = new Mock<IJwtTokenGenerator>();
        var service = new AuthService(userManager.Object, signInManager.Object, jwtTokenGenerator.Object);
        var dto = new LoginDto("person@example.com", "wrong-password");
        var user = new ApplicationUser { Email = dto.Email };
        userManager.Setup(manager => manager.FindByEmailAsync(dto.Email)).ReturnsAsync(user);
        signInManager.Setup(manager => manager.CheckPasswordSignInAsync(user, dto.Password, true))
            .ReturnsAsync(SignInResult.Failed);

        // Act
        var result = await service.LoginAsync(dto);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Equal(new[] { "Invalid email or password." }, result.Errors);
        signInManager.Verify(manager => manager.CheckPasswordSignInAsync(user, dto.Password, true), Times.Once);
        jwtTokenGenerator.Verify(generator => generator.GenerateToken(It.IsAny<IEnumerable<System.Security.Claims.Claim>>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsTokenAndGeneratesExpectedClaims()
    {
        // Arrange
        var userManager = CreateUserManager();
        var signInManager = CreateSignInManager(userManager.Object);
        var jwtTokenGenerator = new Mock<IJwtTokenGenerator>();
        const string expectedToken = "jwt-token";
        var service = new AuthService(userManager.Object, signInManager.Object, jwtTokenGenerator.Object);
        var dto = new LoginDto("person@example.com", "correct-password");
        var user = new ApplicationUser { Id = "user-17", Email = dto.Email, Name = "Taylor" };
        userManager.Setup(manager => manager.FindByEmailAsync(dto.Email)).ReturnsAsync(user);
        signInManager.Setup(manager => manager.CheckPasswordSignInAsync(user, dto.Password, true))
            .ReturnsAsync(SignInResult.Success);
        jwtTokenGenerator.Setup(generator => generator.GenerateToken(It.IsAny<IEnumerable<System.Security.Claims.Claim>>()))
            .Returns(expectedToken);

        // Act
        var result = await service.LoginAsync(dto);

        // Assert
        Assert.True(result.Succeeded);
        Assert.Equal(expectedToken, result.Token);
        Assert.Null(result.Errors);
        jwtTokenGenerator.Verify(generator => generator.GenerateToken(It.Is<IEnumerable<System.Security.Claims.Claim>>(
            claims => claims.Any(claim => claim.Type == System.Security.Claims.ClaimTypes.NameIdentifier && claim.Value == "user-17")
                && claims.Any(claim => claim.Type == System.Security.Claims.ClaimTypes.Email && claim.Value == "person@example.com")
                && claims.Any(claim => claim.Type == System.Security.Claims.ClaimTypes.Name && claim.Value == "Taylor"))), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_IdentityCreationFails_ReturnsErrorsWithoutGeneratingToken()
    {
        // Arrange
        var userManager = CreateUserManager();
        var signInManager = CreateSignInManager(userManager.Object);
        var jwtTokenGenerator = new Mock<IJwtTokenGenerator>();
        var service = new AuthService(userManager.Object, signInManager.Object, jwtTokenGenerator.Object);
        var dto = new RegisterDto("Taylor", "person@example.com", "password", "password");
        userManager.Setup(manager => manager.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password))
            .ReturnsAsync(IdentityResult.Failed(
                new IdentityError { Description = "Password is too short." },
                new IdentityError { Description = "Email is already registered." }));

        // Act
        var result = await service.RegisterAsync(dto);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Equal(new[] { "Password is too short.", "Email is already registered." }, result.Errors);
        userManager.Verify(manager => manager.CreateAsync(It.Is<ApplicationUser>(user =>
            user.UserName == dto.Email && user.Email == dto.Email && user.Name == dto.Name && user.LockoutEnabled), dto.Password), Times.Once);
        jwtTokenGenerator.Verify(generator => generator.GenerateToken(It.IsAny<IEnumerable<System.Security.Claims.Claim>>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_IdentityCreationSucceeds_ReturnsTokenAndGeneratesExpectedClaims()
    {
        // Arrange
        var userManager = CreateUserManager();
        var signInManager = CreateSignInManager(userManager.Object);
        var jwtTokenGenerator = new Mock<IJwtTokenGenerator>();
        const string expectedToken = "registered-token";
        var service = new AuthService(userManager.Object, signInManager.Object, jwtTokenGenerator.Object);
        var dto = new RegisterDto("Taylor", "person@example.com", "password", "password");
        userManager.Setup(manager => manager.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password))
            .Callback<ApplicationUser, string>((user, _) => user.Id = "registered-user-42")
            .ReturnsAsync(IdentityResult.Success);
        jwtTokenGenerator.Setup(generator => generator.GenerateToken(It.IsAny<IEnumerable<System.Security.Claims.Claim>>()))
            .Returns(expectedToken);

        // Act
        var result = await service.RegisterAsync(dto);

        // Assert
        Assert.True(result.Succeeded);
        Assert.Equal(expectedToken, result.Token);
        Assert.Null(result.Errors);
        userManager.Verify(manager => manager.CreateAsync(It.Is<ApplicationUser>(user =>
            user.UserName == dto.Email && user.Email == dto.Email && user.Name == dto.Name && user.LockoutEnabled), dto.Password), Times.Once);
        jwtTokenGenerator.Verify(generator => generator.GenerateToken(It.Is<IEnumerable<System.Security.Claims.Claim>>(
            claims => claims.Any(claim => claim.Type == System.Security.Claims.ClaimTypes.NameIdentifier && claim.Value == "registered-user-42")
                && claims.Any(claim => claim.Type == System.Security.Claims.ClaimTypes.Email && claim.Value == "person@example.com")
                && claims.Any(claim => claim.Type == System.Security.Claims.ClaimTypes.Name && claim.Value == "Taylor"))), Times.Once);
    }


    private static Mock<UserManager<ApplicationUser>> CreateUserManager()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        return new Mock<UserManager<ApplicationUser>>(
            MockBehavior.Loose,
            store.Object,
            Options.Create(new IdentityOptions()),
            null!,
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            null!,
            null!,
            null!,
            null!);
    }

    private static Mock<SignInManager<ApplicationUser>> CreateSignInManager(UserManager<ApplicationUser> userManager)
    {
        return new Mock<SignInManager<ApplicationUser>>(
            MockBehavior.Loose,
            userManager,
            new Microsoft.AspNetCore.Http.HttpContextAccessor(),
            new Mock<IUserClaimsPrincipalFactory<ApplicationUser>>().Object,
            Options.Create(new IdentityOptions()),
            null!,
            null!,
            new Mock<IUserConfirmation<ApplicationUser>>().Object);
    }
}
