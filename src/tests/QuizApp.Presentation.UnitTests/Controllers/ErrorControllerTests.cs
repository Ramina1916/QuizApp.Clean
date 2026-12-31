using Microsoft.AspNetCore.Mvc;
using QuizApp.Presentation.Controllers;

namespace QuizApp.Presentation.UnitTests.Controllers;

public class ErrorControllerTests
{
    [Fact]
    public void NotFoundPage_WhenCalled_ReturnsDefaultView()
    {
        // Arrange
        var controller = new ErrorController();

        // Act
        var result = controller.NotFoundPage();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Null(viewResult.ViewName);
    }

    [Fact]
    public void BadRequestPage_WhenCalled_ReturnsDefaultView()
    {
        // Arrange
        var controller = new ErrorController();

        // Act
        var result = controller.BadRequestPage();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Null(viewResult.ViewName);
    }

    [Fact]
    public void ConflictPage_WhenCalled_ReturnsDefaultView()
    {
        // Arrange
        var controller = new ErrorController();

        // Act
        var result = controller.ConflictPage();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Null(viewResult.ViewName);
    }

    [Fact]
    public void InternalErrorPage_WhenCalled_ReturnsDefaultView()
    {
        // Arrange
        var controller = new ErrorController();

        // Act
        var result = controller.InternalErrorPage();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Null(viewResult.ViewName);
    }

    [Fact]
    public void TimeExpiredPage_WhenCalled_ReturnsDefaultView()
    {
        // Arrange
        var controller = new ErrorController();

        // Act
        var result = controller.TimeExpiredPage();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Null(viewResult.ViewName);
    }
}
