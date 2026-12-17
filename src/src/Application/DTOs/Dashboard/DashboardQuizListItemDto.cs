using QuizApp.Domain.Enums;

namespace QuizApp.Application.DTOs.Dashboard
{
    public record DashboardQuizListItemDto(
        string PublicCode,
        string Title,
        QuizStatus Status,
        int QuestionCount,
        int AttemptCount,
        DateTime? CreatedAt
    );
}
