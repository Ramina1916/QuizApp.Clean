using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Moq;
using QuizApp.Infrastructure.DI;

namespace QuizApp.Infrastructure.UnitTests.DI;

public class AuthenticationExtensionsTests
{
    [Fact]
    public void AddJwtAuthentication_MissingSecret_ThrowsAndDoesNotRegisterServices()
    {
        // Arrange
        var configuration = CreateConfiguration(null, "issuer", "audience");
        var services = new ServiceCollection();

        // Act
        var exception = Assert.Throws<InvalidOperationException>(
            () => services.AddJwtAuthentication(configuration.Object));

        // Assert
        Assert.Equal("Configuration error: 'JwtSettings:Secret' is missing or empty.", exception.Message);
        Assert.Empty(services);
    }

    [Theory]
    [InlineData("   ", "issuer", "audience", "Configuration error: 'JwtSettings:Secret' is missing or empty.")]
    [InlineData("secret", null, "audience", "Configuration error: 'JwtSettings:Issuer' is missing.")]
    [InlineData("secret", " ", "audience", "Configuration error: 'JwtSettings:Issuer' is missing.")]
    [InlineData("secret", "issuer", null, "Configuration error: 'JwtSettings:Audience' is missing.")]
    [InlineData("secret", "issuer", "\t", "Configuration error: 'JwtSettings:Audience' is missing.")]
    public void AddJwtAuthentication_InvalidConfiguration_ThrowsAndDoesNotRegisterServices(
        string? secret,
        string? issuer,
        string? audience,
        string expectedMessage)
    {
        // Arrange
        var configuration = CreateConfiguration(secret, issuer, audience);
        var services = new ServiceCollection();

        // Act
        var exception = Assert.Throws<InvalidOperationException>(
            () => services.AddJwtAuthentication(configuration.Object));

        // Assert
        Assert.Equal(expectedMessage, exception.Message);
        Assert.Empty(services);
    }

    [Fact]
    public async Task AddJwtAuthentication_ValidConfiguration_RegistersJwtAuthenticationAndValidationParameters()
    {
        // Arrange
        const string secret = "0123456789abcdef0123456789abcdef";
        const string issuer = "https://issuer.example";
        const string audience = "quiz-client";
        var configuration = CreateConfiguration(secret, issuer, audience);
        var services = new ServiceCollection();

        // Act
        var returnedServices = services.AddJwtAuthentication(configuration.Object);
        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
            .Get(JwtBearerDefaults.AuthenticationScheme);
        var defaultScheme = await provider.GetRequiredService<IAuthenticationSchemeProvider>()
            .GetDefaultAuthenticateSchemeAsync();

        // Assert
        Assert.Same(services, returnedServices);
        Assert.Equal(JwtBearerDefaults.AuthenticationScheme, defaultScheme?.Name);
        Assert.True(options.TokenValidationParameters.ValidateIssuer);
        Assert.True(options.TokenValidationParameters.ValidateAudience);
        Assert.True(options.TokenValidationParameters.ValidateLifetime);
        Assert.True(options.TokenValidationParameters.ValidateIssuerSigningKey);
        Assert.Equal(issuer, options.TokenValidationParameters.ValidIssuer);
        Assert.Equal(audience, options.TokenValidationParameters.ValidAudience);
        var signingKey = Assert.IsType<SymmetricSecurityKey>(options.TokenValidationParameters.IssuerSigningKey);
        Assert.Equal(Encoding.UTF8.GetBytes(secret), signingKey.Key);
    }

    [Fact]
    public async Task AddJwtAuthentication_AuthCookiePresent_SetsMessageReceivedToken()
    {
        // Arrange
        var options = CreateConfiguredOptions();
        var scheme = new AuthenticationScheme(
            JwtBearerDefaults.AuthenticationScheme,
            JwtBearerDefaults.AuthenticationScheme,
            typeof(JwtBearerHandler));
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Cookie = "QuizApp.Auth=header-token";
        var context = new MessageReceivedContext(httpContext, scheme, options);

        // Act
        await options.Events.OnMessageReceived(context);

        // Assert
        Assert.Equal("header-token", context.Token);
    }

    [Fact]
    public async Task AddJwtAuthentication_AuthCookieMissing_ClearsMessageReceivedToken()
    {
        // Arrange
        var options = CreateConfiguredOptions();
        var scheme = new AuthenticationScheme(
            JwtBearerDefaults.AuthenticationScheme,
            JwtBearerDefaults.AuthenticationScheme,
            typeof(JwtBearerHandler));
        var context = new MessageReceivedContext(new DefaultHttpContext(), scheme, options)
        {
            Token = "previous-token"
        };

        // Act
        await options.Events.OnMessageReceived(context);

        // Assert
        Assert.Null(context.Token);
    }

    [Fact]
    public async Task AddJwtAuthentication_HtmlChallenge_RedirectsToLoginWithEscapedReturnUrl()
    {
        // Arrange
        var options = CreateConfiguredOptions();
        var scheme = new AuthenticationScheme(
            JwtBearerDefaults.AuthenticationScheme,
            JwtBearerDefaults.AuthenticationScheme,
            typeof(JwtBearerHandler));
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Accept = "text/html";
        httpContext.Request.Path = "/quizzes";
        httpContext.Request.QueryString = new QueryString("?category=trivia");
        var context = new JwtBearerChallengeContext(
            httpContext, scheme, options, new AuthenticationProperties());

        // Act
        await options.Events.OnChallenge(context);

        // Assert
        Assert.True(context.Handled);
        Assert.Equal(
            "/Account/Login?returnUrl=%2Fquizzes%3Fcategory%3Dtrivia",
            httpContext.Response.Headers.Location.ToString());
    }

    [Fact]
    public async Task AddJwtAuthentication_NonHtmlChallenge_DoesNotRedirectOrHandleResponse()
    {
        // Arrange
        var options = CreateConfiguredOptions();
        var scheme = new AuthenticationScheme(
            JwtBearerDefaults.AuthenticationScheme,
            JwtBearerDefaults.AuthenticationScheme,
            typeof(JwtBearerHandler));
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Accept = "application/json";
        var context = new JwtBearerChallengeContext(
            httpContext, scheme, options, new AuthenticationProperties());

        // Act
        await options.Events.OnChallenge(context);

        // Assert
        Assert.False(context.Handled);
        Assert.Equal(StatusCodes.Status200OK, httpContext.Response.StatusCode);
        Assert.False(httpContext.Response.Headers.ContainsKey("Location"));
    }

    private static Mock<IConfiguration> CreateConfiguration(
        string? secret,
        string? issuer,
        string? audience)
    {
        var configuration = new Mock<IConfiguration>();
        configuration.Setup(config => config["JwtSettings:Secret"]).Returns(secret);
        configuration.Setup(config => config["JwtSettings:Issuer"]).Returns(issuer);
        configuration.Setup(config => config["JwtSettings:Audience"]).Returns(audience);
        return configuration;
    }

    private static JwtBearerOptions CreateConfiguredOptions()
    {
        var configuration = CreateConfiguration(
            "0123456789abcdef0123456789abcdef",
            "https://issuer.example",
            "quiz-client");
        var services = new ServiceCollection();
        services.AddJwtAuthentication(configuration.Object);
        using var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
            .Get(JwtBearerDefaults.AuthenticationScheme);
    }
}
