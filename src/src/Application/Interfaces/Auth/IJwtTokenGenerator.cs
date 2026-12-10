using System.Security.Claims;

namespace QuizApp.Application.Interfaces.Auth
{

    public interface IJwtTokenGenerator
    {
        string GenerateToken(IEnumerable<Claim> claims);
    }
}