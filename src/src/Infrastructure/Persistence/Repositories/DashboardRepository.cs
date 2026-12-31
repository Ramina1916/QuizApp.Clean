using Microsoft.EntityFrameworkCore;
using QuizApp.Application.DTOs.Dashboard;
using QuizApp.Application.DTOs.Shared;
using QuizApp.Application.Interfaces;
using QuizApp.Domain.Enums;

namespace QuizApp.Infrastructure.Persistence.Repositories
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly ApplicationDbContext _context;
        public DashboardRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<DashboardAttemptDataDto>> GetMyRecentAttemptsAsync(string userId, int count, CancellationToken ct = default)
        {
            return await _context.QuizAttempts
                .AsNoTracking()
                .Where(a => a.UserId == userId && a.Quiz.CreatedByUserId != userId && a.CompletedAt != null)
                .OrderByDescending(a => a.CompletedAt)
                .Take(count)
                .Select(a => new DashboardAttemptDataDto(
                    a.Quiz.Title,
                    a.Quiz.PublicCode,
                    a.UserId,
                    a.Score,
                    a.MaxScore,
                    a.CompletedAt!.Value
                ))
                .ToListAsync(ct);
        }

        public async Task<int> GetQuizCountAsync(string userId, QuizStatus? status = null, CancellationToken ct = default)
        {
            var query = _context.Quizzes.AsNoTracking().Where(q => q.CreatedByUserId == userId);

            if (status.HasValue) query = query.Where(q => q.Status == status.Value);

            return await query.CountAsync(ct);

        }

        public async Task<PagedResult<DashboardQuizListItemDto>> GetQuizzesPagedAsync(string userId, PaginationRequest request, CancellationToken ct = default)
        {
            // base query : a query that retrieves quizzes created by the current user, without tracking changes to the entities in the context.
            var query = _context.Quizzes
                .AsNoTracking()
                .Where(q => q.CreatedByUserId == userId);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(q => q.CreatedAt)
                .ThenByDescending(q => q.Id)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(q => new DashboardQuizListItemDto(
                    q.PublicCode,
                    q.Title,
                    q.Status,
                    q.Questions.Count,
                    q.Attempts.Count,
                    q.CreatedAt
                ))
                .ToListAsync(ct);
            
            return new PagedResult<DashboardQuizListItemDto>(items, totalCount, request.PageNumber, request.PageSize);
        }

        public async Task<List<DashboardAttemptDataDto>> GetRecentAttemptsOnMyQuizzesAsync(string userId, int count, CancellationToken ct = default)
        {
            return await _context.QuizAttempts
                .AsNoTracking()
                .Where(a => a.Quiz.CreatedByUserId == userId && a.CompletedAt != null)
                .OrderByDescending(a => a.CompletedAt)
                .Take(count)
                .Select(a => new DashboardAttemptDataDto(
                    a.Quiz.Title,
                    a.Quiz.PublicCode,
                    a.UserId,
                    a.Score,
                    a.MaxScore,
                    a.CompletedAt!.Value
                ))
                .ToListAsync(ct);
        }

        public async Task<int> GetTotalAttemptsReceivedAsync(string userId, CancellationToken ct = default)
        {
            return await _context.QuizAttempts
                .AsNoTracking()
                .CountAsync(a => a.Quiz.CreatedByUserId == userId, ct);
        }
    }
}
