using QuizApp.Domain.Entities;

namespace QuizApp.Application.Interfaces;

public interface IQuizAttemptRepository : IRepository<QuizAttempt>
{
    Task<QuizAttempt?> GetForTakingAsync(
        string attemptPublicCode,
        string userId,
        CancellationToken cancellationToken = default);

    Task<QuizAttempt?> GetForSubmissionAsync(
        string attemptPublicCode,
        string userId,
        CancellationToken cancellationToken = default);

    Task<QuizAttempt?> GetCompletedAsync(
        string attemptPublicCode,
        string userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<QuizAttempt>> GetHistoryAsync(
        string userId,
        CancellationToken cancellationToken = default);
}