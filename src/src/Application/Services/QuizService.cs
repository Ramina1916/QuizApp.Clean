using QuizApp.Application.DTOs.Quiz;
using QuizApp.Application.Exceptions;
using QuizApp.Application.Interfaces;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
namespace QuizApp.Application.Services
{
    public class QuizService : IQuizService
    {
        private readonly IQuizRepository _quizRepository;
        private readonly IUnitOfWork _unitOfWork;

        public QuizService(IQuizRepository quizRepository, IUnitOfWork unitOfWork)
        {
            _quizRepository = quizRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> CreateQuizAsync(CreateQuizDto newQuiz, string userId)
        {
            var quiz = new Quiz(
                newQuiz.Title,
                newQuiz.Description,
                newQuiz.Category,
                newQuiz.Difficulty,
                newQuiz.TimeLimitMinutes,
                userId
                );

            _quizRepository.Add(quiz);
            await _unitOfWork.SaveChangesAsync();
            return quiz.PublicId;
        }

        public async Task<List<QuizSummaryDto>> GetActiveQuizzesAsync()
        {
            var quizzes = await _quizRepository.GetActiveQuizzesAsync();

            return quizzes
                .Select(q => new QuizSummaryDto(
                    q.PublicId,
                    q.Title,
                    q.Description,
                    q.Category,
                    q.Difficulty,
                    q.TimeLimitMinutes,
                    q.Questions.Count
                ))
                .ToList();
        }

        public async Task<QuizDetailsDto?> GetQuizDetailsAsync(Guid publicId, string userId)
        {
            var quiz = await _quizRepository.GetQuizDetailsAsync(publicId, userId);

            if (quiz is null)
                return null;

            return new QuizDetailsDto(
                quiz.PublicId,
                quiz.Title,
                quiz.Description,
                quiz.Category,
                quiz.Difficulty,
                quiz.Status,
                quiz.TimeLimitMinutes,
                IsOwner: quiz.CreatedByUserId == userId,
                Questions: quiz.Questions
                    .OrderBy(q => q.DisplayOrder)
                    .Select(q => new QuestionDto(
                        q.Id,
                        q.Text,
                        q.QuestionType,
                        q.Points,
                        Options: q.Options
                            .Select(o => new AnswerOptionDto(o.Id, o.Text))
                            .ToList()
                    ))
                    .ToList()
            );
        }

        public async Task AddQuestionAsync(Guid quizPublicId, string userId, CreateQuestionDto newQuestion)
        {
            ArgumentNullException.ThrowIfNull(newQuestion);

            var quiz = await _quizRepository
            .GetDraftQuizForOwnerAsync(quizPublicId, userId);

            if (quiz is null)
            {
                throw new EntityNotFoundException("Quiz", quizPublicId);
            }

            var validOptions = (newQuestion.Options ?? new List<OptionSlotDto>())
                .Where(o => o != null && !string.IsNullOrWhiteSpace(o.Text))
                .ToList();

            var order = await _quizRepository.GetQuestionCountAsync(quizPublicId);

            var questionEntity = new Question(
                quiz.Id,
                newQuestion.Text.Trim(),
                newQuestion.QuestionType,
                order,
                newQuestion.Points
                );

            foreach (var slot in validOptions)
                questionEntity.AddOption(slot.Text, slot.IsCorrect);

            _quizRepository.AddQuestion(questionEntity);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<Guid> RemoveQuestionAsync(int questionId, Guid quizPublicId, string userId)
        {
            var question = await _quizRepository
                 .GetDraftQuestionForOwnerAsync(questionId, quizPublicId, userId);

            if (question is null)
                throw new EntityNotFoundException("Question", questionId);

            question.Delete();

            await _unitOfWork.SaveChangesAsync();
            return quizPublicId;
        }

        public async Task RemoveQuizAsync(Guid quizPublicId, string userId)
        {
            var quiz = await _quizRepository.GetQuizForOwnerAsync(quizPublicId, userId);
            if (quiz is null) throw new EntityNotFoundException("Quiz", quizPublicId);

            quiz.Delete();
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task PublishAsync(Guid quizPublicId, string userId)
        {
            var quiz = await _quizRepository
                .GetDraftQuizForOwnerAsync(quizPublicId, userId);

            if (quiz is null)
                throw new EntityNotFoundException("Quiz", quizPublicId);

            quiz.Publish();
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<EditQuizDto?> GetQuizForEditAsync(Guid publicId, string userId)
        {
            var quiz = await _quizRepository.GetQuizForEditAsync(publicId, userId);

            if (quiz is null)
                return null;

            return new EditQuizDto(
                PublicId: quiz.PublicId,
                Title: quiz.Title,
                Description: quiz.Description,
                Category: quiz.Category,
                Difficulty: quiz.Difficulty,
                TimeLimitMinutes: quiz.TimeLimitMinutes
            );
        }

        public async Task UpdateQuizAsync(Guid quizPublicId, string userId, EditQuizDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var quiz = await _quizRepository.GetDraftQuizForOwnerAsync(quizPublicId, userId);
            if (quiz is null) throw new EntityNotFoundException("Quiz", quizPublicId);

            quiz.UpdateDetails(dto.Title, dto.Description, dto.Category, dto.Difficulty, dto.TimeLimitMinutes);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<EditQuestionDto> GetQuestionForEditAsync(int questionId, Guid quizPublicId, string userId)
        {
            var question = await _quizRepository.GetQuestionForEditAsync(questionId, quizPublicId, userId);
            if (question is null) throw new EntityNotFoundException("Question", questionId);

            return new EditQuestionDto
            (
                Id: question.Id,
                QuizPublicId: question.Quiz.PublicId,
                Text: question.Text,
                QuestionType: question.QuestionType,
                Points: question.Points,
                Options: question.Options.Select(q => new OptionSlotDto(q.Text, q.IsCorrect)).ToList()
            );
        }

        public async Task UpdateQuestionAsync(int questionId, Guid quizPublicId, string userId, EditQuestionDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var question = await _quizRepository.GetDraftQuestionForOwnerAsync(questionId, quizPublicId, userId);
            if (question is null) throw new EntityNotFoundException("Question", questionId);

            question.ClearOptions();
            question.UpdateDetails(dto.Text, dto.Points, dto.QuestionType);

            foreach (var slot in dto.Options.Where(o => !string.IsNullOrWhiteSpace(o.Text)))
                question.AddOption(slot.Text, slot.IsCorrect);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
