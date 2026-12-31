using System.Collections.Generic;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using QuizApp.Application.Exceptions;

using QuizApp.Domain.Exceptions;
using QuizApp.Presentation.Handlers;

namespace QuizApp.Presentation.UnitTests.Handlers;

public class GlobalExceptionHandlerTests
{
    [Fact]
    public async Task TryHandleAsync_AttemptExpired_ReturnsTrueAndRedirectsToTimeExpired()
    {
        // Arrange
        var handler = new GlobalExceptionHandler(Mock.Of<ILogger<GlobalExceptionHandler>>());
        var httpContext = new DefaultHttpContext();

        // Act
        var result = await handler.TryHandleAsync(httpContext, new AttemptExpiredException(), CancellationToken.None);

        // Assert
        Assert.True(result);
        Assert.Equal(StatusCodes.Status302Found, httpContext.Response.StatusCode);
        Assert.Equal("/Error/TimeExpired", httpContext.Response.Headers.Location);
    }

    [Theory]
    [MemberData(nameof(ExceptionCases))]
    public async Task TryHandleAsync_ExceptionType_RedirectsToExpectedErrorPage(Exception exception, string expectedLocation)
    {
        // Arrange
        var handler = new GlobalExceptionHandler(Mock.Of<ILogger<GlobalExceptionHandler>>());
        var httpContext = new DefaultHttpContext();

        // Act
        var result = await handler.TryHandleAsync(httpContext, exception, CancellationToken.None);

        // Assert
        Assert.True(result);
        Assert.Equal(StatusCodes.Status302Found, httpContext.Response.StatusCode);
        Assert.Equal(expectedLocation, httpContext.Response.Headers.Location);
    }

    public static IEnumerable<object[]> ExceptionCases =>
    [
        [new ArgumentException("Invalid input."), "/Error/400"],
        [new SubmissionRejectedException("Submission rejected."), "/Error/400"],
        [new EmptySubmissionException(), "/Error/400"],
        [new DuplicateCorrectAnswerException(), "/Error/400"],
        [new InvalidQuestionConfigurationException("Invalid configuration."), "/Error/400"],
        [new InvalidScoringException(), "/Error/400"],
        [new QuizNotEditableException(), "/Error/409"],
        [new QuizCannotBePublishedException(), "/Error/409"],
        [new QuizCannotBeArchivedException(), "/Error/409"],
        [new QuizCannotBeReopenedException(), "/Error/409"],
        [new QuizCannotBeDeletedException(), "/Error/409"],
        [new QuestionTypeChangeConflictException(), "/Error/409"],
        [new AttemptAlreadyCompletedException(), "/Error/409"],
        [new EntityNotFoundException("Quiz", 42), "/Error/404"],
        [new Exception("Unexpected failure."), "/Error/500"]
    ];

}
