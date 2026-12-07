using Microsoft.EntityFrameworkCore;
using QuizApp.Application.Interfaces;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;

namespace QuizApp.Infrastructure.Persistence.Repositories;

public class QuizRepository : Repository<Quiz>, IQuizRepository
{
    private readonly ApplicationDbContext _context;

    public QuizRepository(ApplicationDbContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Quiz>> GetActiveQuizzesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Quizzes
            .AsNoTracking()
            .Include(q => q.Questions)
            .Where(q => q.Status == QuizStatus.Active)
            .ToListAsync(cancellationToken);
    }

    public async Task<Quiz?> GetQuizDetailsAsync(
        Guid publicId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Quizzes
            .AsNoTracking()
            .Include(q => q.Questions)
                .ThenInclude(q => q.Options)
            .Where(q =>
                q.PublicId == publicId &&
                (q.Status == QuizStatus.Active ||
                 q.CreatedByUserId == userId))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Question?> GetDraftQuestionForOwnerAsync(
    int questionId,
    Guid quizPublicId,
    string userId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Questions
            .Include(q => q.Options)
            .FirstOrDefaultAsync(
                q => q.Id == questionId &&
                     q.Quiz.PublicId == quizPublicId &&
                     q.Quiz.CreatedByUserId == userId &&
                     q.Quiz.Status == QuizStatus.Draft,
                cancellationToken);
    }

    public async Task<Quiz?> GetQuizForEditAsync(
    Guid publicId,
    string userId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Quizzes
            .AsNoTracking()
            .FirstOrDefaultAsync(
                q => q.PublicId == publicId &&
                     q.CreatedByUserId == userId &&
                     q.Status == QuizStatus.Draft,
                cancellationToken);
    }

    public async Task<Question?> GetQuestionForEditAsync(
    int questionId,
    Guid quizPublicId,
    string userId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Questions
            .AsNoTracking()
            .Include(q => q.Options)
            .FirstOrDefaultAsync(
                q => q.Id == questionId &&
                     q.Quiz.PublicId == quizPublicId &&
                     q.Quiz.CreatedByUserId == userId &&
                     q.Quiz.Status == QuizStatus.Draft,
                cancellationToken);
    }

    public Task<int> GetQuestionCountAsync(
    Guid quizPublicId,
    CancellationToken cancellationToken = default)
    {
        return _context.Questions
            .CountAsync(q => q.Quiz.PublicId == quizPublicId, cancellationToken);
    }

    public Task<Quiz?> GetQuizForOwnerAsync(
        Guid PublicId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        return _context.Quizzes
            .FirstOrDefaultAsync(
                q => q.PublicId == PublicId &&
                     q.CreatedByUserId == userId,
                cancellationToken);
    }

    public async Task<Quiz?> GetDraftQuizForOwnerAsync(
    Guid publicId,
    string userId,
    CancellationToken cancellationToken = default)
    {
        return await _context.Quizzes
            .FirstOrDefaultAsync(
                q => q.PublicId == publicId &&
                     q.CreatedByUserId == userId &&
                     q.Status == QuizStatus.Draft,
                cancellationToken);
    }

    public void AddQuestion(Question question)
    {
        _context.Questions.Add(question);
    }

    public Task<Quiz?> GetActiveQuizForAttemptAsync(Guid publicId, CancellationToken cancellationToken = default)
    {
        return _context.Quizzes
            .AsNoTracking()
            .Include(q => q.Questions)
            .FirstOrDefaultAsync(
                q => q.PublicId == publicId &&
                     q.Status == QuizStatus.Active,
                cancellationToken);
    }
}
