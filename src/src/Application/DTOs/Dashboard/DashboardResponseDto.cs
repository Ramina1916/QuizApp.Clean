using QuizApp.Application.DTOs.Shared;

namespace QuizApp.Application.DTOs.Dashboard
{
    public record DashboardResponseDto (
        DashboardStatsDto Stats,
        PagedResult<DashboardQuizListItemDto> RecentQuizzes,
        List<DashboardRecentAttemptDto> MyRecentAttempts,
        List<DashboardRecentAttemptDto> RecentAttemptsOnMyQuizzes
    );
}
