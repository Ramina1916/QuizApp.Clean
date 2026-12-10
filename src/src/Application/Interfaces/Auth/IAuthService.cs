using QuizApp.Application.DTOs.Auth;

namespace QuizApp.Application.Interfaces.Auth;

public interface IAuthService
{
    Task<AuthResult> LoginAsync(LoginDto dto);

    Task<AuthResult> RegisterAsync(RegisterDto dto);
}