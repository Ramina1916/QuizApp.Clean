using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using QuizApp.Application.Exceptions;
using QuizApp.Domain.Exceptions;

namespace QuizApp.Presentation.Handlers;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // Structured Logging
        if (IsExpectedException(exception))
        {
            logger.LogWarning(exception, "Expected exception occurred: {ExceptionType} - {Message}",
                exception.GetType().Name, exception.Message);
        }
        else
        {
            logger.LogError(exception, "Unexpected exception occurred: {ExceptionType} - {Message}",
                exception.GetType().Name, exception.Message);
        }

        // Map Exception to HTTP Status Code
        var statusCode = GetStatusCode(exception);
        httpContext.Response.StatusCode = statusCode;

        // Redirect to User-Friendly MVC View
        var redirectUrl = exception switch
        {
            // Special UI cases
            AttemptExpiredException => "/Error/TimeExpired",
            EntityNotFoundException => "/Error/404",

            // Generic fallback based on the status code we already calculated
            _ => statusCode switch
            {
                400 => "/Error/400",
                409 => "/Error/409",
                _ => "/Error/500"
            }
        };

        httpContext.Response.Redirect(redirectUrl);
        return true;
    }

    private static bool IsExpectedException(Exception exception)
    {
        return exception is ArgumentException
            or BaseApplicationException
            or DomainException;
    }

    private static int GetStatusCode(Exception exception)
    {
        return exception switch
        {
            // Application Layer: Missing Resources -> 404
            EntityNotFoundException => StatusCodes.Status404NotFound,

            // 400 - Invalid client input
            ArgumentException => StatusCodes.Status400BadRequest,
            SubmissionRejectedException => StatusCodes.Status400BadRequest,
            EmptySubmissionException => StatusCodes.Status400BadRequest,
            DuplicateCorrectAnswerException => StatusCodes.Status400BadRequest,
            InvalidQuestionConfigurationException => StatusCodes.Status400BadRequest,

            // 409 - Valid request but invalid current resource state
            QuizNotEditableException => StatusCodes.Status409Conflict,
            QuizCannotBePublishedException => StatusCodes.Status409Conflict,
            QuizCannotBeArchivedException => StatusCodes.Status409Conflict,
            QuizCannotBeReopenedException => StatusCodes.Status409Conflict,
            QuizCannotBeDeletedException => StatusCodes.Status409Conflict,
            QuestionTypeChangeConflictException => StatusCodes.Status409Conflict,
            AttemptAlreadyCompletedException => StatusCodes.Status409Conflict,
            AttemptExpiredException => StatusCodes.Status409Conflict,

            // Domain Layer Fallback -> 400
            DomainException => StatusCodes.Status400BadRequest,

            // Catch-all -> 500
            _ => StatusCodes.Status500InternalServerError
        };
    }
}