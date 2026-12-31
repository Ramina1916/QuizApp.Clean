using Moq;
using QuizApp.Application.DTOs.Dashboard;
using QuizApp.Application.DTOs.Shared;
using QuizApp.Application.Interfaces;
using QuizApp.Application.Services;
using QuizApp.Domain.Enums;

namespace QuizApp.Application.UnitTests.Services;

public class DashboardServiceTests
{
    [Fact]
    public void Constructor_DependenciesProvided_CreatesService()
    {
        // Arrange
        var dashboardRepository = new Mock<IDashboardRepository>();
        var userService = new Mock<IUserService>();

        // Act
        var service = new DashboardService(dashboardRepository.Object, userService.Object);

        // Assert
        Assert.NotNull(service);
    }


    [Fact]
    public async Task GetDashboardAsync_StatisticsAndAttemptsAvailable_ReturnsEnrichedDashboardAndUsesDistinctUserIds()
    {
        // Arrange
        const string userId = "owner-id";
        var dashboardRepository = new Mock<IDashboardRepository>();
        var userService = new Mock<IUserService>();
        var request = new PaginationRequest(PageNumber: 3, PageSize: 7);
        var createdAt = new DateTime(2025, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        var completedAt = new DateTime(2025, 2, 3, 4, 5, 6, DateTimeKind.Utc);
        var quiz = new DashboardQuizListItemDto("quiz-code", "Quiz title", QuizStatus.Active, 4, 9, createdAt);
        var pagedQuizzes = new PagedResult<DashboardQuizListItemDto>([quiz], 1, 3, 7);
        var attemptsOnMyQuizzes = new List<DashboardAttemptDataDto>
        {
            new("Owned quiz", "owned-code", "taker-1", 8, 10, completedAt),
            new("Another owned quiz", "owned-code-2", "shared-taker", 4, 5, completedAt.AddMinutes(-1))
        };
        var myAttempts = new List<DashboardAttemptDataDto>
        {
            new("My quiz", "my-code", "shared-taker", 6, 8, completedAt.AddMinutes(-2)),
            new("Unlisted user quiz", "unknown-code", "missing-taker", 2, 4, completedAt.AddMinutes(-3))
        };
        var expectedUserIds = new[] { "taker-1", "shared-taker", "missing-taker" };
        var expectedNames = new Dictionary<string, string>
        {
            ["taker-1"] = "Alex",
            ["shared-taker"] = "Sam"
        };

        dashboardRepository.Setup(repository => repository.GetQuizCountAsync(userId, null, It.IsAny<CancellationToken>())).ReturnsAsync(31);
        dashboardRepository.Setup(repository => repository.GetQuizCountAsync(userId, QuizStatus.Draft, It.IsAny<CancellationToken>())).ReturnsAsync(11);
        dashboardRepository.Setup(repository => repository.GetQuizCountAsync(userId, QuizStatus.Active, It.IsAny<CancellationToken>())).ReturnsAsync(13);
        dashboardRepository.Setup(repository => repository.GetQuizCountAsync(userId, QuizStatus.Archived, It.IsAny<CancellationToken>())).ReturnsAsync(7);
        dashboardRepository.Setup(repository => repository.GetTotalAttemptsReceivedAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(47);
        dashboardRepository.Setup(repository => repository.GetQuizzesPagedAsync(userId, request, It.IsAny<CancellationToken>())).ReturnsAsync(pagedQuizzes);
        dashboardRepository.Setup(repository => repository.GetRecentAttemptsOnMyQuizzesAsync(userId, 5, It.IsAny<CancellationToken>())).ReturnsAsync(attemptsOnMyQuizzes);
        dashboardRepository.Setup(repository => repository.GetMyRecentAttemptsAsync(userId, 5, It.IsAny<CancellationToken>())).ReturnsAsync(myAttempts);
        userService.Setup(collaborator => collaborator.GetNamesByIdsAsync(It.Is<IEnumerable<string>>(ids => ids.SequenceEqual(expectedUserIds))))
            .ReturnsAsync(expectedNames);
        var service = new DashboardService(dashboardRepository.Object, userService.Object);

        // Act
        var result = await service.GetDashboardAsync(userId, request);

        // Assert
        Assert.Equal(new DashboardStatsDto(31, 11, 13, 7, 47), result.Stats);
        Assert.Same(pagedQuizzes, result.RecentQuizzes);
        Assert.Equal(
            new[]
            {
                new DashboardRecentAttemptDto("Owned quiz", "owned-code", "Alex", 8, 10, completedAt),
                new DashboardRecentAttemptDto("Another owned quiz", "owned-code-2", "Sam", 4, 5, completedAt.AddMinutes(-1))
            },
            result.RecentAttemptsOnMyQuizzes);
        Assert.Equal(
            new[]
            {
                new DashboardRecentAttemptDto("My quiz", "my-code", "Sam", 6, 8, completedAt.AddMinutes(-2)),
                new DashboardRecentAttemptDto("Unlisted user quiz", "unknown-code", "Unknown User", 2, 4, completedAt.AddMinutes(-3))
            },
            result.MyRecentAttempts);
        dashboardRepository.Verify(repository => repository.GetQuizCountAsync(userId, null, It.IsAny<CancellationToken>()), Times.Once);
        dashboardRepository.Verify(repository => repository.GetQuizCountAsync(userId, QuizStatus.Draft, It.IsAny<CancellationToken>()), Times.Once);
        dashboardRepository.Verify(repository => repository.GetQuizCountAsync(userId, QuizStatus.Active, It.IsAny<CancellationToken>()), Times.Once);
        dashboardRepository.Verify(repository => repository.GetQuizCountAsync(userId, QuizStatus.Archived, It.IsAny<CancellationToken>()), Times.Once);
        dashboardRepository.Verify(repository => repository.GetTotalAttemptsReceivedAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
        dashboardRepository.Verify(
            repository => repository.GetQuizzesPagedAsync(userId, It.Is<PaginationRequest>(actual => ReferenceEquals(actual, request)), It.IsAny<CancellationToken>()),
            Times.Once);
        dashboardRepository.Verify(repository => repository.GetRecentAttemptsOnMyQuizzesAsync(userId, 5, It.IsAny<CancellationToken>()), Times.Once);
        dashboardRepository.Verify(repository => repository.GetMyRecentAttemptsAsync(userId, 5, It.IsAny<CancellationToken>()), Times.Once);
        userService.Verify(
            collaborator => collaborator.GetNamesByIdsAsync(It.Is<IEnumerable<string>>(ids => ids.SequenceEqual(expectedUserIds))),
            Times.Once);
    }

}
