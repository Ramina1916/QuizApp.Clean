using QuizApp.Application.DTOs.Quiz;
using QuizApp.Application.Exceptions;
using QuizApp.Application.Interfaces;
using QuizApp.Domain.Entities;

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

        public async Task<string> CreateQuizAsync(CreateQuizDto newQuiz, string userId)
        {
            var quiz = new Quiz(
                newQuiz.Title, newQuiz.Description, newQuiz.Category,
                newQuiz.Difficulty, newQuiz.TimeLimitMinutes, userId
            );

            _quizRepository.Add(quiz);
            await _unitOfWork.SaveChangesAsync();
            return quiz.PublicCode;
        }

        public async Task<List<QuizSummaryDto>> GetActiveQuizzesAsync()
        {
            var quizzes = await _quizRepository.GetActiveQuizzesAsync();

            return quizzes.Select(q => new QuizSummaryDto(
                q.PublicCode, q.Title, q.Description, q.Category,
                q.Difficulty, q.TimeLimitMinutes, q.Questions.Count
            )).ToList();
        }

        public async Task<QuizDetailsDto?> GetQuizDetailsAsync(string publicCode, string userId)
        {
            var quiz = await _quizRepository.GetQuizDetailsAsync(publicCode, userId);
            if (quiz is null) return null;

            return new QuizDetailsDto(
                quiz.PublicCode, quiz.Title, quiz.Description, quiz.Category,
                quiz.Difficulty, quiz.Status, quiz.TimeLimitMinutes,
                IsOwner: quiz.CreatedByUserId == userId,
                Questions: quiz.Questions.OrderBy(q => q.DisplayOrder).Select(q => new QuestionDto(
                    q.Id, q.Text, q.QuestionType, q.Points,
                    Options: q.Options.Select(o => new AnswerOptionDto(o.Id, o.Text)).ToList()
                )).ToList()
            );
        }

        public async Task AddQuestionAsync(string quizPublicCode, string userId, CreateQuestionDto newQuestion)
        {
            ArgumentNullException.ThrowIfNull(newQuestion);

            var quiz = await _quizRepository.GetDraftQuizForOwnerAsync(quizPublicCode, userId);
            if (quiz is null) throw new EntityNotFoundException("Quiz", quizPublicCode);

            var validOptions = (newQuestion.Options ?? new List<OptionSlotDto>())
                .Where(o => o != null && !string.IsNullOrWhiteSpace(o.Text)).ToList();

            var order = await _quizRepository.GetNextQuestionDisplayOrderAsync(quizPublicCode);

            var questionEntity = new Question(
                quiz.Id, newQuestion.Text.Trim(), newQuestion.QuestionType, order, newQuestion.Points
            );

            foreach (var slot in validOptions)
                questionEntity.AddOption(slot.Text, slot.IsCorrect);

            _quizRepository.AddQuestion(questionEntity);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<string> RemoveQuestionAsync(int questionId, string quizPublicCode, string userId)
        {
            var question = await _quizRepository.GetDraftQuestionForOwnerAsync(questionId, quizPublicCode, userId);
            if (question is null) throw new EntityNotFoundException("Question", questionId);

            question.Delete();
            await _unitOfWork.SaveChangesAsync();
            return quizPublicCode;
        }

        public async Task RemoveQuizAsync(string quizPublicCode, string userId)
        {
            var quiz = await _quizRepository.GetQuizForOwnerAsync(quizPublicCode, userId);
            if (quiz is null) throw new EntityNotFoundException("Quiz", quizPublicCode);

            quiz.Delete();
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task PublishAsync(string quizPublicCode, string userId)
        {
            var quiz = await _quizRepository.GetDraftQuizForOwnerAsync(quizPublicCode, userId);
            if (quiz is null) throw new EntityNotFoundException("Quiz", quizPublicCode);

            quiz.Publish();
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task ArchiveAsync(string quizPublicCode, string userId)
        {
            var quiz = await _quizRepository.GetActiveQuizForOwnerAsync(quizPublicCode, userId);
            if (quiz is null) throw new EntityNotFoundException("Quiz", quizPublicCode);

            quiz.Archive();
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task ReopenAsync(string quizPublicCode, string userId)
        {
            var quiz = await _quizRepository.GetArchivedQuizForOwnerAsync(quizPublicCode, userId);
            if (quiz is null) throw new EntityNotFoundException("Quiz", quizPublicCode);

            quiz.Reopen();
            await _unitOfWork.SaveChangesAsync();
        }


        public async Task<EditQuizDto?> GetQuizForEditAsync(string publicCode, string userId)
        {
            var quiz = await _quizRepository.GetQuizForEditAsync(publicCode, userId);
            if (quiz is null) return null;

            return new EditQuizDto(
                PublicCode: quiz.PublicCode, Title: quiz.Title, Description: quiz.Description,
                Category: quiz.Category, Difficulty: quiz.Difficulty, TimeLimitMinutes: quiz.TimeLimitMinutes
            );
        }

        public async Task UpdateQuizAsync(string quizPublicCode, string userId, EditQuizDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var quiz = await _quizRepository.GetDraftQuizForOwnerAsync(quizPublicCode, userId);
            if (quiz is null) throw new EntityNotFoundException("Quiz", quizPublicCode);

            quiz.UpdateDetails(dto.Title, dto.Description, dto.Category, dto.Difficulty, dto.TimeLimitMinutes);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<EditQuestionDto> GetQuestionForEditAsync(int questionId, string quizPublicCode, string userId)
        {
            var question = await _quizRepository.GetQuestionForEditAsync(questionId, quizPublicCode, userId);
            if (question is null) throw new EntityNotFoundException("Question", questionId);

            return new EditQuestionDto
            (
                Id: question.Id,
                QuizPublicCode: quizPublicCode,
                Text: question.Text,
                QuestionType: question.QuestionType,
                Points: question.Points,
                Options: question.Options.Select(q => new OptionSlotDto(q.Text, q.IsCorrect)).ToList()
            );
        }

        public async Task UpdateQuestionAsync(int questionId, string quizPublicCode, string userId, EditQuestionDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var question = await _quizRepository.GetDraftQuestionForOwnerAsync(questionId, quizPublicCode, userId);
            if (question is null) throw new EntityNotFoundException("Question", questionId);

            question.ClearOptions();
            question.UpdateDetails(dto.Text, dto.Points, dto.QuestionType);

            foreach (var slot in (dto.Options ?? new List<OptionSlotDto>()).Where(o => o is not null && !string.IsNullOrWhiteSpace(o.Text)))
                question.AddOption(slot.Text, slot.IsCorrect);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}