using QuizApp.Domain.Enums;

namespace QuizApp.Application.DTOs.Quiz
{
    public record QuizDetailsDto(
        // Represents the details of a quiz, including its questions and other relevant information.
        Guid PublicId,
        string Title,
        string? Description,
        string Category,
        DifficultyLevel Difficulty,
        QuizStatus Status,
        int TimeLimitMinutes,
        bool IsOwner,
        List<QuestionDto> Questions
    );
}
