using QuizApp.Application.DTOs.Dashboard;

namespace QuizApp.Application.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardResponseDto> GetDashboardAsync(string userId, CancellationToken ct = default);
    }
}
