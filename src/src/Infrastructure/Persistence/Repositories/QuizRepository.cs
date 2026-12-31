using Microsoft.EntityFrameworkCore;
using QuizApp.Application.Interfaces;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;

namespace QuizApp.Infrastructure.Persistence.Repositories;

public class QuizRepository : Repository<Quiz>, IQuizRepository
{
    private readonly ApplicationDbContext _context;

    public QuizRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Quiz>> GetActiveQuizzesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Quizzes
            .AsNoTracking()
            .Include(q => q.Questions)
            .Where(q => q.Status == QuizStatus.Active)
            .ToListAsync(cancellationToken);
    }

    public async Task<Quiz?> GetQuizDetailsAsync(string publicCode, string userId, CancellationToken cancellationToken = default)
    {
        return await _context.Quizzes
            .AsNoTracking()
            .Include(q => q.Questions).ThenInclude(q => q.Options)
            .Where(q => q.PublicCode == publicCode &&
                       (q.Status == QuizStatus.Active || q.CreatedByUserId == userId))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Quiz?> GetQuizForOwnerAsync(string publicCode, string userId, CancellationToken cancellationToken = default)
    {
        return await _context.Quizzes
            .FirstOrDefaultAsync(q => q.PublicCode == publicCode && q.CreatedByUserId == userId, cancellationToken);
    }

    public async Task<Quiz?> GetDraftQuizForOwnerAsync(string publicCode, string userId, CancellationToken cancellationToken = default)
    {
        return await _context.Quizzes
            .FirstOrDefaultAsync(q => q.PublicCode == publicCode &&
                                     q.CreatedByUserId == userId &&
                                     q.Status == QuizStatus.Draft, cancellationToken);
    }

    public async Task<Quiz?> GetQuizForEditAsync(string publicCode, string userId, CancellationToken cancellationToken = default)
    {
        return await _context.Quizzes
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.PublicCode == publicCode &&
                                     q.CreatedByUserId == userId &&
                                     q.Status == QuizStatus.Draft, cancellationToken);
    }

    public async Task<Quiz?> GetActiveQuizForAttemptAsync(string publicCode, CancellationToken cancellationToken = default)
    {
        return await _context.Quizzes
            .AsNoTracking()
            .Include(q => q.Questions)
            .FirstOrDefaultAsync(q => q.PublicCode == publicCode && q.Status == QuizStatus.Active, cancellationToken);
    }

    public async Task<Quiz?> GetActiveQuizForOwnerAsync(string publicCode, string userId, CancellationToken cancellationToken = default)
    {
        return await _context.Quizzes
            .FirstOrDefaultAsync(q => q.PublicCode == publicCode && q.Status == QuizStatus.Active && q.CreatedByUserId == userId, cancellationToken);
    }

    public async Task<Quiz?> GetArchivedQuizForOwnerAsync(string publicCode, string userId, CancellationToken cancellationToken = default)
    {
        return await _context.Quizzes
            .FirstOrDefaultAsync(q => q.PublicCode == publicCode && q.Status == QuizStatus.Archived && q.CreatedByUserId == userId, cancellationToken);
    }

    public void AddQuestion(Question question)
    {
        _context.Questions.Add(question);
    }

    public async Task<int> GetNextQuestionDisplayOrderAsync(string quizPublicCode, CancellationToken cancellationToken = default)
    {
        var maxDisplayOrder = await _context.Questions
            .Where(q => q.Quiz.PublicCode == quizPublicCode)
            .Select(q => (int?)q.DisplayOrder)
            .MaxAsync(cancellationToken);

        return (maxDisplayOrder ?? -1) + 1;
    }

    public async Task<Question?> GetDraftQuestionForOwnerAsync(int questionId, string quizPublicCode, string userId, CancellationToken cancellationToken = default)
    {
        return await _context.Questions
            .Include(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == questionId &&
                                     q.Quiz.PublicCode == quizPublicCode &&
                                     q.Quiz.CreatedByUserId == userId &&
                                     q.Quiz.Status == QuizStatus.Draft, cancellationToken);
    }

    public async Task<Question?> GetQuestionForEditAsync(int questionId, string quizPublicCode, string userId, CancellationToken cancellationToken = default)
    {
        return await _context.Questions
            .AsNoTracking()
            .Include(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == questionId &&
                                     q.Quiz.PublicCode == quizPublicCode &&
                                     q.Quiz.CreatedByUserId == userId &&
                                     q.Quiz.Status == QuizStatus.Draft, cancellationToken);
    }
}