namespace QuizApp.Application.DTOs.Dashboard
{
    public record DashboardRecentAttemptDto(
        string QuizTitle,
        string QuizPublicCode,
        string TakerUserName,
        int Score,
        int MaxScore,
        DateTime? CompletedAt
    );
}
