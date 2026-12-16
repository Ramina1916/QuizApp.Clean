using QuizApp.Application.DTOs.Attempt;
using QuizApp.Application.DTOs.Quiz;
using QuizApp.Application.DTOs.Grading;
using QuizApp.Application.Interfaces;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Exceptions;
using QuizApp.Application.Exceptions;

namespace QuizApp.Application.Services
{
    public class QuizAttemptService : IQuizAttemptService
    {
        private readonly IQuizGradingService _grading;
        private readonly IQuizAttemptRepository _quizAttemptRepository;
        private readonly IQuizRepository _quizRepository;
        private readonly IUnitOfWork _unitOfWork;

        public QuizAttemptService(IQuizGradingService grading, IQuizAttemptRepository quizAttemptRepository, IUnitOfWork unitOfWork, IQuizRepository quizRepository) // Constructor Injection
        {
            _grading = grading;
            _quizAttemptRepository = quizAttemptRepository;
            _quizRepository = quizRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<TakeQuizDto?> GetTakeQuizAsync(string attemptPublicCode, string userId)
        {
            var attempt = await _quizAttemptRepository.GetForTakingAsync(attemptPublicCode, userId);

            if (attempt is null)
                return null;

            var now = DateTime.UtcNow;
            if (now >= attempt.ExpiresAt)
            {
                attempt.Expire(now);
                await _unitOfWork.SaveChangesAsync();
                throw new AttemptExpiredException();
            }

            return new TakeQuizDto(
                AttemptCode: attempt.PublicCode,
                QuizPublicCode: attempt.Quiz.PublicCode,
                Title: attempt.Quiz.Title,
                ExpiresAt: attempt.ExpiresAt,
                TimeLimitMinutes: attempt.Quiz.TimeLimitMinutes,
                Questions: attempt.Quiz.Questions
                    .OrderBy(q => q.DisplayOrder)
                    .Select(q => new TakeQuestionDto(
                        q.Id,
                        q.Text,
                        q.QuestionType,
                        q.Points,
                        Options: q.Options.Select(opt => new AnswerOptionDto(opt.Id, opt.Text)).ToList()
                    )).ToList()
    );
        }

        public async Task<string> StartAttemptAsync(string quizPublicCode, string userId)
        {
            var quiz = await _quizRepository.GetActiveQuizForAttemptAsync(quizPublicCode);

            if (quiz is null) throw new EntityNotFoundException("Quiz", quizPublicCode);

            var startedAt = DateTime.UtcNow;

            var attempt = new QuizAttempt
            (
                quiz.Id,
                userId,
                startedAt,
                startedAt.AddMinutes(quiz.TimeLimitMinutes), // CALCULATE DEADLINE HERE
                quiz.Questions.Sum(q => q.Points)
            );

            _quizAttemptRepository.Add(attempt);
            await _unitOfWork.SaveChangesAsync();
            return attempt.PublicCode;
        }

        public async Task<string> SubmitAsync(string attemptPublicCode, string userId, List<SubmittedAnswerDto> answers)
        {
            answers ??= new List<SubmittedAnswerDto>();

            var attempt = await _quizAttemptRepository.GetForSubmissionAsync(attemptPublicCode, userId);

            if (attempt is null)
                throw new EntityNotFoundException("Attempt", attemptPublicCode);

            if (attempt.CompletedAt is not null)
                return attempt.PublicCode;

            var now = DateTime.UtcNow;
            if (now >= attempt.ExpiresAt)
            {
                attempt.Expire(now);
                await _unitOfWork.SaveChangesAsync();
                throw new AttemptExpiredException();
            }



            var validQuestionIds = attempt.Quiz.Questions
                .Select(q => q.Id)
                .ToHashSet();

            var submittedQuestionIds = answers.Select(a => a.QuestionId).ToList();

            // check if the user submitted an answer for attempt Question ID that doesn't belong to this quiz
            if (submittedQuestionIds.Any(id => !validQuestionIds.Contains(id)))
            {
                throw new SubmissionRejectedException("Submission rejected: Invalid question data detected.");
            }

            // Check for duplicate answers (e.g., attempt manipulated payload sending two answers for Question #1)
            if (submittedQuestionIds.Count != submittedQuestionIds.Distinct().Count())
            {
                throw new SubmissionRejectedException("Submission rejected: Duplicate answers detected.");
            }

            var result = _grading.Grade(attempt.Quiz, answers);

            attempt.Complete(
                result.EarnedScore,
                result.GradedAnswers.Select(g => new AttemptAnswer(
                g.QuestionId,
                g.QuestionTextSnapshot,
                g.SelectedOptionTextSnapshot,
                g.UserAnswer,
                g.IsCorrect,
                g.PointsEarned))
               .ToList()
            );



            await _unitOfWork.SaveChangesAsync();
            return attempt.PublicCode;
        }

        public async Task<QuizResultDto?> GetResultAsync(string attemptPublicCode, string userId)
        {
            var attempt = await _quizAttemptRepository
             .GetCompletedAsync(attemptPublicCode, userId);

            if (attempt is null)
                return null;

            return new QuizResultDto(
                    AttemptCode: attempt.PublicCode,
                    QuizPublicCode: attempt.Quiz.PublicCode,
                    QuizTitle: attempt.Quiz.Title,
                    Score: attempt.Score,
                    MaxScore: attempt.MaxScore,
                    CompletedAt: attempt.CompletedAt,
                    Answers: attempt.Answers
                     .Select(answers => new GradedAnswerDto(
                         QuestionId: answers.QuestionId,
                         QuestionTextSnapshot: answers.QuestionTextSnapshot,
                         SelectedOptionTextSnapshot: answers.SelectedOptionTextSnapshot,
                         UserAnswer: answers.UserAnswer,
                         IsCorrect: answers.IsCorrect,
                         PointsEarned: answers.PointsEarned
                       )).ToList()
                );
        }

        public async Task<List<AttemptSummaryDto>> GetHistoryAsync(string userId)
        {
            var quizAttempt = await _quizAttemptRepository.GetHistoryAsync(userId);
            return quizAttempt
                .Select(a => new AttemptSummaryDto(
                    AttemptCode: a.PublicCode,
                    QuizPublicCode: a.Quiz.PublicCode,
                    QuizTitle: a.Quiz.Title,
                    Score: a.Score,
                    MaxScore: a.MaxScore,
                    CompletedAt: a.CompletedAt
                )).ToList();
        }
    }
}
