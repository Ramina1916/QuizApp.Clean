using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using QuizApp.Application.DTOs.Dashboard;
using QuizApp.Application.DTOs.Shared;
using QuizApp.Application.Interfaces;
using QuizApp.Presentation.Controllers;

namespace QuizApp.Presentation.UnitTests.Controllers;

public class DashboardControllerTests
{
    [Fact]
    public void Constructor_ServiceProvided_CreatesController()
    {
        // Arrange
        var dashboardService = new Mock<IDashboardService>(MockBehavior.Loose);

        // Act
        var controller = new DashboardController(dashboardService.Object);

        // Assert
        Assert.NotNull(controller);
    }

    [Fact]
    public async Task Index_UserHasNoNameIdentifier_ThrowsAndDoesNotCallService()
    {
        // Arrange
        var request = new PaginationRequest();
        var dashboardService = new Mock<IDashboardService>(MockBehavior.Loose);
        var controller = new DashboardController(dashboardService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity()),
                },
            },
        };

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => controller.Index(request, CancellationToken.None));

        // Assert
        Assert.Equal("The signed-in user has no NameIdentifier claim.", exception.Message);
        dashboardService.Verify(
            service => service.GetDashboardAsync(It.IsAny<string>(), It.IsAny<PaginationRequest>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Index_AuthenticatedUser_ReturnsDashboardViewAndPassesRequestToService()
        {
        // Arrange
        const string userId = "user-42";
        var request = new PaginationRequest(3, 7);
        using var cancellationSource = new CancellationTokenSource();
        var cancellationToken = cancellationSource.Token;
        var dashboard = new DashboardResponseDto(
            new DashboardStatsDto(1, 2, 3, 4, 5),
            new PagedResult<DashboardQuizListItemDto>(Array.Empty<DashboardQuizListItemDto>(), 0, 3, 7),
            new List<DashboardRecentAttemptDto>(),
            new List<DashboardRecentAttemptDto>());
        var dashboardService = new Mock<IDashboardService>(MockBehavior.Loose);
        dashboardService
            .Setup(service => service.GetDashboardAsync(userId, request, cancellationToken))
            .ReturnsAsync(dashboard);
        var controller = new DashboardController(dashboardService.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[] { new Claim(ClaimTypes.NameIdentifier, userId) },
                        "test")),
                },
            },
        };

        // Act
        var result = await controller.Index(request, cancellationToken);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(dashboard, viewResult.Model);
        dashboardService.Verify(service => service.GetDashboardAsync(userId, request, cancellationToken), Times.Once);
    }
}
