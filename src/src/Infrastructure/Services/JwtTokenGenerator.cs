using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using QuizApp.Application.Interfaces.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace QuizApp.Infrastructure.Services;

public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly IConfiguration _configuration;

    public JwtTokenGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(IEnumerable<Claim> claims)
    {
        var secret = _configuration["JwtSettings:Secret"];
        var issuer = _configuration["JwtSettings:Issuer"];
        var audience = _configuration["JwtSettings:Audience"];
        var expirationString = _configuration["JwtSettings:ExpirationInMinutes"];

        // Validate JWT Configuration values
        if (string.IsNullOrWhiteSpace(secret))
            throw new InvalidOperationException("Configuration error: 'JwtSettings:Secret' is missing.");
        if (string.IsNullOrWhiteSpace(issuer))
            throw new InvalidOperationException("Configuration error: 'JwtSettings:Issuer' is missing.");
        if (string.IsNullOrWhiteSpace(audience))
            throw new InvalidOperationException("Configuration error: 'JwtSettings:Audience' is missing.");

        if (!int.TryParse(expirationString, out int expirationMinutes) || expirationMinutes <= 0)
        {
            throw new InvalidOperationException("Configuration error: 'JwtSettings:ExpirationInMinutes' is missing, invalid, or zero.");
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}