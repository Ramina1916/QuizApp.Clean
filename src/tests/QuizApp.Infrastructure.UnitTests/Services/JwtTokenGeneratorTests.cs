using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Moq;
using QuizApp.Infrastructure.Services;

namespace QuizApp.Infrastructure.UnitTests.Services;

public class JwtTokenGeneratorTests
{
    [Fact]
    public void GenerateToken_ValidConfiguration_CreatesExpectedJwt()
    {
        // Arrange
        const string issuer = "https://issuer.example";
        const string audience = "quiz-client";
        const int expirationMinutes = 5;
        var configuration = new Mock<IConfiguration>();
        configuration.Setup(config => config["JwtSettings:Secret"])
            .Returns("0123456789abcdef0123456789abcdef");
        configuration.Setup(config => config["JwtSettings:Issuer"]).Returns(issuer);
        configuration.Setup(config => config["JwtSettings:Audience"]).Returns(audience);
        configuration.Setup(config => config["JwtSettings:ExpirationInMinutes"])
            .Returns(expirationMinutes.ToString());
        var generator = new JwtTokenGenerator(configuration.Object);
        Claim[] claims = [new Claim(ClaimTypes.NameIdentifier, "user-17")];
        var beforeGeneration = DateTime.UtcNow;

        // Act
        var encodedToken = generator.GenerateToken(claims);
        var afterGeneration = DateTime.UtcNow;
        var token = new JwtSecurityTokenHandler().ReadJwtToken(encodedToken);

        // Assert
        Assert.Equal(issuer, token.Issuer);
        Assert.Equal(audience, Assert.Single(token.Audiences));
        Assert.Contains(token.Claims, claim =>
            claim.Type == ClaimTypes.NameIdentifier && claim.Value == "user-17");
        Assert.Equal(SecurityAlgorithms.HmacSha256, token.Header.Alg);
        Assert.InRange(token.ValidTo, beforeGeneration.AddMinutes(expirationMinutes).AddSeconds(-1), afterGeneration.AddMinutes(expirationMinutes));
    }

    [Fact]
    public void Constructor_NonNullConfiguration_CreatesGenerator()
    {
        // Arrange
        var configuration = new Mock<IConfiguration>();

        // Act
        var generator = new JwtTokenGenerator(configuration.Object);

        // Assert
        Assert.NotNull(generator);
    }

    [Theory]
    [InlineData(null, "issuer", "audience", "5", "Configuration error: 'JwtSettings:Secret' is missing.")]
    [InlineData("   ", "issuer", "audience", "5", "Configuration error: 'JwtSettings:Secret' is missing.")]
    [InlineData("secret", null, "audience", "5", "Configuration error: 'JwtSettings:Issuer' is missing.")]
    [InlineData("secret", "   ", "audience", "5", "Configuration error: 'JwtSettings:Issuer' is missing.")]
    [InlineData("secret", "issuer", null, "5", "Configuration error: 'JwtSettings:Audience' is missing.")]
    [InlineData("secret", "issuer", "   ", "5", "Configuration error: 'JwtSettings:Audience' is missing.")]
    [InlineData("secret", "issuer", "audience", null, "Configuration error: 'JwtSettings:ExpirationInMinutes' is missing, invalid, or zero.")]
    [InlineData("secret", "issuer", "audience", "   ", "Configuration error: 'JwtSettings:ExpirationInMinutes' is missing, invalid, or zero.")]
    [InlineData("secret", "issuer", "audience", "not-a-number", "Configuration error: 'JwtSettings:ExpirationInMinutes' is missing, invalid, or zero.")]
    [InlineData("secret", "issuer", "audience", "999999999999999999999", "Configuration error: 'JwtSettings:ExpirationInMinutes' is missing, invalid, or zero.")]
    [InlineData("secret", "issuer", "audience", "0", "Configuration error: 'JwtSettings:ExpirationInMinutes' is missing, invalid, or zero.")]
    [InlineData("secret", "issuer", "audience", "-1", "Configuration error: 'JwtSettings:ExpirationInMinutes' is missing, invalid, or zero.")]
    public void GenerateToken_InvalidConfiguration_ThrowsInvalidOperationException(
        string? secret,
        string? issuer,
        string? audience,
        string? expirationMinutes,
        string expectedMessage)
    {
        // Arrange
        var configuration = new Mock<IConfiguration>();
        configuration.Setup(config => config["JwtSettings:Secret"]).Returns(secret);
        configuration.Setup(config => config["JwtSettings:Issuer"]).Returns(issuer);
        configuration.Setup(config => config["JwtSettings:Audience"]).Returns(audience);
        configuration.Setup(config => config["JwtSettings:ExpirationInMinutes"]).Returns(expirationMinutes);
        var generator = new JwtTokenGenerator(configuration.Object);

        // Act
        var exception = Assert.Throws<InvalidOperationException>(() => generator.GenerateToken([]));

        // Assert
        Assert.Equal(expectedMessage, exception.Message);
    }
}
