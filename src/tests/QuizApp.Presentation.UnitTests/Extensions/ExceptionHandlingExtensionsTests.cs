using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using QuizApp.Presentation.Extensions;
using QuizApp.Presentation.Handlers;

namespace QuizApp.Presentation.UnitTests.Extensions;

public class ExceptionHandlingExtensionsTests
{
    [Fact]
    public void AddGlobalExceptionHandling_WhenCalled_RegistersProblemDetailsAndExceptionHandler()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        var result = services.AddGlobalExceptionHandling();

        // Assert
        Assert.Same(services, result);
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IProblemDetailsService));
        Assert.Contains(
            services,
            descriptor => descriptor.ServiceType == typeof(IExceptionHandler)
                && descriptor.ImplementationType == typeof(GlobalExceptionHandler));
    }
}
