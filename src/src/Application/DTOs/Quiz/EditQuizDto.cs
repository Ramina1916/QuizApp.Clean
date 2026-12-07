using QuizApp.Domain.Enums;

namespace QuizApp.Application.DTOs.Quiz
{
    public record EditQuizDto(
        Guid PublicId,
        string Title,
        string? Description,
        string Category,
        DifficultyLevel Difficulty,
        int TimeLimitMinutes
        );
}
