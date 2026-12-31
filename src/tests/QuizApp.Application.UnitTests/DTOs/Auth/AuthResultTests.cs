using QuizApp.Application.DTOs.Auth;

namespace QuizApp.Application.UnitTests.DTOs.Auth;

public class AuthResultTests
{
    [Fact]
    public void Success_ValidToken_ReturnsSuccessfulResult()
    {
        // Arrange
        const string token = "access-token";

        // Act
        var result = AuthResult.Success(token);

        // Assert
        Assert.True(result.Succeeded);
        Assert.Equal(token, result.Token);
        Assert.False(result.IsLockedOut);
        Assert.Null(result.Errors);
    }

    [Fact]
    public void LockedOut_NoArguments_ReturnsLockedOutFailure()
    {
        // Arrange

        // Act
        var result = AuthResult.LockedOut();

        // Assert
        Assert.False(result.Succeeded);
        Assert.Null(result.Token);
        Assert.True(result.IsLockedOut);
        Assert.Null(result.Errors);
    }

    [Fact]
    public void Failed_WithErrors_ReturnsFailureContainingErrors()
    {
        // Arrange
        string[] errors = ["Invalid credentials", "Account unavailable"];

        // Act
        var result = AuthResult.Failed(errors);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Null(result.Token);
        Assert.False(result.IsLockedOut);
        Assert.Equal(errors, result.Errors);
    }

    [Fact]
    public void Failed_WithoutErrors_ReturnsFailureWithEmptyErrors()
    {
        // Arrange

        // Act
        var result = AuthResult.Failed();

        // Assert
        Assert.False(result.Succeeded);
        Assert.Null(result.Token);
        Assert.False(result.IsLockedOut);
        Assert.NotNull(result.Errors);
        Assert.Empty(result.Errors);
    }
}
