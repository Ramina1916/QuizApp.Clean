using QuizApp.Domain.Entities;

namespace QuizApp.Application.Interfaces;

public interface IQuizRepository : IRepository<Quiz>
{
    Task<IReadOnlyList<Quiz>> GetActiveQuizzesAsync(
        CancellationToken cancellationToken = default);

    Task<Quiz?> GetQuizDetailsAsync(
        Guid publicId,
        string userId,
        CancellationToken cancellationToken = default);

    Task<Quiz?> GetQuizForOwnerAsync(
        Guid publicId,
        string userId,
        CancellationToken cancellationToken = default);

    void AddQuestion(Question question);

    Task<Quiz?> GetDraftQuizForOwnerAsync(
    Guid quizPublicId,
    string userId,
    CancellationToken cancellationToken = default);

    Task<Question?> GetDraftQuestionForOwnerAsync(
        int questionId,
        Guid quizPublicId,
        string userId,
        CancellationToken cancellationToken = default);

    Task<int> GetQuestionCountAsync(
    Guid quizPublicId,
    CancellationToken cancellationToken = default);

    Task<Question?> GetQuestionForEditAsync(
        int questionId,
        Guid quizPublicId,
        string userId,
        CancellationToken cancellationToken = default);

    Task<Quiz?> GetQuizForEditAsync(
        Guid publicId,
        string userId,
        CancellationToken cancellationToken = default);

    Task<Quiz?> GetActiveQuizForAttemptAsync(
    Guid publicId,
    CancellationToken cancellationToken = default);
}