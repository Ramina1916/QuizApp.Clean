using QuizApp.Application.DTOs.Dashboard;
using QuizApp.Application.DTOs.Shared;

namespace QuizApp.Application.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardResponseDto> GetDashboardAsync(string userId, PaginationRequest request,CancellationToken ct = default);
    }
}
