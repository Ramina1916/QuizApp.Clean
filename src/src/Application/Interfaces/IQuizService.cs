using QuizApp.Application.DTOs.Quiz;

namespace QuizApp.Application.Interfaces
{
    public interface IQuizService
    {
        Task<List<QuizSummaryDto>> GetActiveQuizzesAsync();
        Task<QuizDetailsDto?> GetQuizDetailsAsync(string publicCode, string userId);

        Task<string> CreateQuizAsync(CreateQuizDto newQuiz, string userId);
        Task AddQuestionAsync(string quizPublicCode, string userId, CreateQuestionDto newQuestion);
        Task<string> RemoveQuestionAsync(int questionId, string quizPublicCode, string userId);
        Task RemoveQuizAsync(string quizPublicCode, string userId);

        Task PublishAsync(string quizPublicCode, string userId);
        Task ArchiveAsync(string quizPublicCode, string userId);
        Task ReopenAsync(string quizPublicCode, string userId);

        Task<EditQuizDto?> GetQuizForEditAsync(string publicCode, string userId);

        Task UpdateQuizAsync(string quizPublicCode, string userId, EditQuizDto dto);
        Task<EditQuestionDto> GetQuestionForEditAsync(int questionId, string quizPublicCode, string userId);
        Task UpdateQuestionAsync(int questionId, string quizPublicCode, string userId, EditQuestionDto dto);
    }
}