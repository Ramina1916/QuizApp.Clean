using System.ComponentModel.DataAnnotations;

namespace QuizApp.Application.DTOs.Auth
{
    public record LoginDto(
        string Email,
        string Password
    );
}
