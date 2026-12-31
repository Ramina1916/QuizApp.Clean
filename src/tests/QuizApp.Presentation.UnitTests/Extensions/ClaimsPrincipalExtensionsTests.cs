using System.Security.Claims;
using QuizApp.Presentation.Extensions;

namespace QuizApp.Presentation.UnitTests.Extensions;

public class ClaimsPrincipalExtensionsTests
{
    [Fact]
    public void GetUserId_WhenNameIdentifierClaimExists_ReturnsClaimValue()
    {
        // Arrange
        const string expectedUserId = "user-123";
        var user = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, expectedUserId)
        ]));

        // Act
        var result = user.GetUserId();

        // Assert
        Assert.Equal(expectedUserId, result);
    }


    [Fact]
    public void GetUserId_WhenNameIdentifierClaimIsMissing_ThrowsInvalidOperationException()
    {
        // Arrange
        var user = new ClaimsPrincipal(new ClaimsIdentity());

        // Act
        var exception = Assert.Throws<InvalidOperationException>(() => user.GetUserId());

        // Assert
        Assert.Equal("The signed-in user has no NameIdentifier claim.", exception.Message);
    }
}
