using QuizApp.Domain.Entities;

namespace QuizApp.Application.Interfaces;

public interface IQuizRepository : IRepository<Quiz>
{
    Task<IReadOnlyList<Quiz>> GetActiveQuizzesAsync(CancellationToken cancellationToken = default);

    Task<Quiz?> GetQuizDetailsAsync(string publicCode, string userId, CancellationToken cancellationToken = default);
    Task<Quiz?> GetQuizForOwnerAsync(string publicCode, string userId, CancellationToken cancellationToken = default);
    Task<Quiz?> GetDraftQuizForOwnerAsync(string publicCode, string userId, CancellationToken cancellationToken = default);
    Task<Quiz?> GetQuizForEditAsync(string publicCode, string userId, CancellationToken cancellationToken = default);
    Task<Quiz?> GetActiveQuizForAttemptAsync(string publicCode, CancellationToken cancellationToken = default);
    Task<Quiz?> GetActiveQuizForOwnerAsync(string publicCode, string userId, CancellationToken cancellationToken = default);
    Task<Quiz?> GetArchivedQuizForOwnerAsync(string publicCode, string userId, CancellationToken cancellationToken = default);

    void AddQuestion(Question question);
    Task<int> GetNextQuestionDisplayOrderAsync(string quizPublicCode, CancellationToken cancellationToken = default);

    Task<Question?> GetDraftQuestionForOwnerAsync(int questionId, string quizPublicCode, string userId, CancellationToken cancellationToken = default);
    Task<Question?> GetQuestionForEditAsync(int questionId, string quizPublicCode, string userId, CancellationToken cancellationToken = default);
}