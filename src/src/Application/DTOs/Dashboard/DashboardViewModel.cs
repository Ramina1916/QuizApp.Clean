namespace QuizApp.Application.DTOs.Dashboard
{
    public record DashboardViewModel (
        DashboardStatsDto Stats,
        IEnumerable<DashboardQuizListItemDto> RecentQuizzes,
        IEnumerable<DashboardRecentAttemptDto> MyRecentAttempts,
        IEnumerable<DashboardRecentAttemptDto> RecentAttemptsOnMyQuizzes
    );
}
