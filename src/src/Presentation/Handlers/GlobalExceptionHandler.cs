using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using QuizApp.Application.Exceptions;
using QuizApp.Domain.Exceptions;

namespace QuizApp.Presentation.Handlers
{
    public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IProblemDetailsService problemDetailsService) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
        {
            logger.LogError(exception, "Exception occurred: {ExceptionType} - {Message}",
            exception.GetType().Name, exception.Message);

            var (statusCode, title) = GetStatusCodeAndMessage(exception);

            httpContext.Response.StatusCode = statusCode;

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = statusCode >= 500 ? "An unexpected error occurred. Please try again later." : exception.Message
            };
            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails
            });

        }

        private static (int statusCode, string title) GetStatusCodeAndMessage(Exception exception)
        {
            return exception switch
            {
                // Application Layer: Missing Resources -> 404
                EntityNotFoundException => (StatusCodes.Status404NotFound, "Resource Not Found"),

                // 400 - Invalid client input
                ArgumentException => (StatusCodes.Status400BadRequest,"Invalid Request"),
                SubmissionRejectedException => (StatusCodes.Status400BadRequest, "Invalid Submission"),
                EmptySubmissionException => (StatusCodes.Status400BadRequest, "Empty Submission"),
                DuplicateCorrectAnswerException => (StatusCodes.Status400BadRequest, "Invalid Answer Configuration"),
                InvalidQuestionConfigurationException => (StatusCodes.Status400BadRequest, "Invalid Question Configuration"),


                 // 409 - Valid request but invalid current resource state
                QuizNotEditableException => (StatusCodes.Status409Conflict, "Quiz Not Editable"),
                QuizCannotBePublishedException => (StatusCodes.Status409Conflict, "Quiz Cannot Be Published"),
                QuestionTypeChangeConflictException => (StatusCodes.Status409Conflict, "Question Type Conflict"),
                AttemptAlreadyCompletedException => (StatusCodes.Status409Conflict, "Attempt Already Completed"),
                AttemptExpiredException => (StatusCodes.Status409Conflict, "Attempt Expired"),

                // Domain Layer: Business Rule Violations -> 400 Bad Request
                DomainException domainException => (StatusCodes.Status400BadRequest, "Business Rule Violation"),


                // Catch-all: Everything else is a 500
                _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
            };
        }


    }
}
