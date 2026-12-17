namespace QuizApp.Application.DTOs.Dashboard
{
    public record DashboardStatsDto
    (
        int TotalQuizzes,
        int DraftCount,
        int ActiveCount,
        int ArchivedCount,
        int TotalAttemptsReceived,
        double AverageScorePercentage
    );
}
