using QuizApp.Application.DTOs.Dashboard;
using QuizApp.Application.DTOs.Shared;
using QuizApp.Application.Interfaces;
using QuizApp.Domain.Enums;

namespace QuizApp.Application.Services
{
    public class DashboardService : IDashboardService
    {

        // Creating a service which Return the specific data for the dashboard view model, which will be used to display the dashboard statistics and recent activities for the user.

        private readonly IDashboardRepository _dashboardRepository;
        private readonly IUserService _userService;

        public DashboardService(IDashboardRepository dashboardRepository, IUserService userService)
        {
            _dashboardRepository = dashboardRepository;
            _userService = userService;
        }

        public async Task<DashboardResponseDto> GetDashboardAsync(string userId, PaginationRequest request,CancellationToken ct = default)
        {
            // statistics
            var stats = new DashboardStatsDto(
                TotalQuizzes: await _dashboardRepository.GetQuizCountAsync(userId),
                DraftCount: await _dashboardRepository.GetQuizCountAsync(userId, QuizStatus.Draft),
                ActiveCount: await _dashboardRepository.GetQuizCountAsync(userId, QuizStatus.Active),
                ArchivedCount: await _dashboardRepository.GetQuizCountAsync(userId, QuizStatus.Archived),
                TotalAttemptsReceived: await _dashboardRepository.GetTotalAttemptsReceivedAsync(userId)
                );


            // Quizzes : Display 5 quizzes for the dashboard view, with pagination support for future expansion.
            var ownedQuizzes = await _dashboardRepository.GetQuizzesPagedAsync(userId, request);

            // Fetch => Raw Attempts

            // This retrieves the 5 most recent completed attempts on quizzes created by the current user
            var attemptsOnMyQuizzesData = await _dashboardRepository.GetRecentAttemptsOnMyQuizzesAsync(userId, 5);

            // This retrieves attempts completed by the current user
            var myAttemptsData = await _dashboardRepository.GetMyRecentAttemptsAsync(userId, 5);

            // Enrich => Raw Attempts with Usernames

            // we combine two collections of attempts to retrieve usernames in one batch rather than making separate requests for every attempt.
            var allTakerIds = attemptsOnMyQuizzesData.Select(a => a.TakerUserId)
                .Concat(myAttemptsData.Select(a => a.TakerUserId))
                .Distinct()
                .ToList();

            
            var userNames = await _userService.GetNamesByIdsAsync(allTakerIds);

            // Mapping the enriched data to DTOs that will be used in the dashboard view model.

            var recentAttemptsOnMyQuizzes = MapAttempts(attemptsOnMyQuizzesData, userNames);
            var myRecentAttempts = MapAttempts(myAttemptsData, userNames);

            // return the reponse
            return new DashboardResponseDto(
                Stats: stats,
                RecentQuizzes: ownedQuizzes,
                RecentAttemptsOnMyQuizzes: recentAttemptsOnMyQuizzes,
                MyRecentAttempts: myRecentAttempts
            );
        }

        // Private method for mapping the enriched data to DTOs (DRY principle)
        private static List<DashboardRecentAttemptDto> MapAttempts(List<DashboardAttemptDataDto> attempts, Dictionary<string, string> userNames)
        {
            return attempts.Select(a => new DashboardRecentAttemptDto(
                QuizTitle: a.QuizTitle,
                QuizPublicCode: a.QuizPublicCode,
                TakerUserName: userNames.TryGetValue(a.TakerUserId, out var username) ? username : "Unknown User",
                Score: a.Score,
                MaxScore: a.MaxScore,
                CompletedAt: a.CompletedAt
            )).ToList();
        }
    }
}
