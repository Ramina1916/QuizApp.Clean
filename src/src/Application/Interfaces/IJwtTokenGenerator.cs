using System.Security.Claims;

namespace QuizApp.Application.Interfaces
{

    public interface IJwtTokenGenerator
    {
        string GenerateToken(IEnumerable<Claim> claims);
    }
}