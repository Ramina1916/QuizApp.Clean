using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuizApp.Presentation.Controllers;
using QuizApp.Presentation.Models;

namespace QuizApp.Presentation.UnitTests.Controllers;

public class HomeControllerTests
{
    [Fact]
    public void Index_WhenCalled_ReturnsViewResult()
    {
        // Arrange
        var controller = new HomeController();

        // Act
        var result = controller.Index();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Null(viewResult.ViewName);
    }


    [Fact]
    public void Privacy_WhenCalled_ReturnsViewResult()
    {
        // Arrange
        var controller = new HomeController();

        // Act
        var result = controller.Privacy();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Null(viewResult.ViewName);
    }

    [Fact]
    public void Error_WhenActivityIsNotAvailable_UsesHttpContextTraceIdentifier()
    {
        // Arrange
        Activity? previousActivity = Activity.Current;
        Activity.Current = null;
        var httpContext = new DefaultHttpContext();
        httpContext.TraceIdentifier = "request-123";
        var controller = new HomeController
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
        };

        try
        {
            // Act
            var result = controller.Error();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ErrorViewModel>(viewResult.Model);
            Assert.Equal("request-123", model.RequestId);
        }
        finally
        {
            Activity.Current = previousActivity;
        }
    }

    [Fact]
    public void Error_WhenActivityIsAvailable_UsesActivityId()
    {
        // Arrange
        var activity = new Activity("HomeControllerTests").Start();
        var controller = new HomeController
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() },
        };
        string expectedRequestId = activity.Id!;

        try
        {
            // Act
            var result = controller.Error();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ErrorViewModel>(viewResult.Model);
            Assert.Equal(expectedRequestId, model.RequestId);
        }
        finally
        {
            activity.Stop();
        }
    }

}
