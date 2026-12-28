namespace QuizApp.Application.DTOs.Dashboard
{
    public record DashboardResponseDto (
        DashboardStatsDto Stats,
        IEnumerable<DashboardQuizListItemDto> RecentQuizzes,
        IEnumerable<DashboardRecentAttemptDto> MyRecentAttempts,
        IEnumerable<DashboardRecentAttemptDto> RecentAttemptsOnMyQuizzes
    );
}
