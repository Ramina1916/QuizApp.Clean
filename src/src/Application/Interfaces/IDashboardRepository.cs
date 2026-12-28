using QuizApp.Application.DTOs.Dashboard;
using QuizApp.Domain.Enums;

namespace QuizApp.Application.Interfaces
{
    public interface IDashboardRepository
    {
        Task<int> GetQuizCountAsync(string userId, QuizStatus? status = null, CancellationToken ct = default);
        Task<int> GetTotalAttemptsReceivedAsync(string userId, CancellationToken ct = default);
        Task<List<DashboardQuizListItemDto>> GetQuizzesPagedAsync(string userId, int pageNumber, int pageSize, CancellationToken ct = default);
        Task<List<DashboardAttemptDataDto>> GetRecentAttemptsOnMyQuizzesAsync(string userId, int count, CancellationToken ct = default);
        Task<List<DashboardAttemptDataDto>> GetMyRecentAttemptsAsync(string userId, int count, CancellationToken ct = default);
    }
}
