using Microsoft.AspNetCore.Http;
using Moq;
using QuizApp.Presentation.Extensions;

namespace QuizApp.Presentation.UnitTests.Extensions;

public class AuthCookieExtensionsTests
{
    [Fact]
    public void WriteAuthCookie_WhenCalled_AppendsCookieWithExpectedOptions()
    {
        // Arrange
        const string token = "signed-token";
        const int minutes = 15;
        var cookies = new Mock<IResponseCookies>(MockBehavior.Loose);
        var response = new Mock<HttpResponse>(MockBehavior.Loose);
        response.SetupGet(httpResponse => httpResponse.Cookies).Returns(cookies.Object);
        CookieOptions? appendedOptions = null;
        cookies
            .Setup(responseCookies => responseCookies.Append("QuizApp.Auth", token, It.IsAny<CookieOptions>()))
            .Callback<string, string, CookieOptions>((_, _, options) => appendedOptions = options);
        var beforeCall = DateTimeOffset.UtcNow;

        // Act
        response.Object.WriteAuthCookie(token, minutes);

        // Assert
        var afterCall = DateTimeOffset.UtcNow;
        cookies.Verify(
            responseCookies => responseCookies.Append("QuizApp.Auth", token, It.IsAny<CookieOptions>()),
            Times.Once);
        Assert.NotNull(appendedOptions);
        Assert.True(appendedOptions.HttpOnly);
        Assert.True(appendedOptions.Secure);
        Assert.Equal(SameSiteMode.Lax, appendedOptions.SameSite);
        Assert.Equal("/", appendedOptions.Path);
        Assert.True(appendedOptions.IsEssential);
        Assert.InRange(appendedOptions.Expires!.Value, beforeCall.AddMinutes(minutes), afterCall.AddMinutes(minutes));
    }

    [Fact]
    public void ClearAuthCookie_WhenCalled_DeletesCookieWithExpectedOptions()
    {
        // Arrange
        var cookies = new Mock<IResponseCookies>(MockBehavior.Loose);
        var response = new Mock<HttpResponse>(MockBehavior.Loose);
        response.SetupGet(httpResponse => httpResponse.Cookies).Returns(cookies.Object);
        CookieOptions? deletedOptions = null;
        cookies
            .Setup(responseCookies => responseCookies.Delete("QuizApp.Auth", It.IsAny<CookieOptions>()))
            .Callback<string, CookieOptions>((_, options) => deletedOptions = options);

        // Act
        response.Object.ClearAuthCookie();

        // Assert
        cookies.Verify(
            responseCookies => responseCookies.Delete("QuizApp.Auth", It.IsAny<CookieOptions>()),
            Times.Once);
        Assert.NotNull(deletedOptions);
        Assert.Equal("/", deletedOptions.Path);
        Assert.True(deletedOptions.Secure);
        Assert.Equal(SameSiteMode.Lax, deletedOptions.SameSite);
    }
}
