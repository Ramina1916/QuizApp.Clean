using QuizApp.Application.DTOs.Quiz;
namespace QuizApp.Application.Interfaces
{
    public interface IQuizService
    {
        /*
        business logic for the QuizService goes here:
        List / Details / Create quiz
        */

        Task<List<QuizSummaryDto>> GetActiveQuizzesAsync();
        Task<QuizDetailsDto?> GetQuizDetailsAsync(Guid publicId, string userId);
        Task<Guid> CreateQuizAsync(CreateQuizDto newQuiz, string userId);
        Task AddQuestionAsync(Guid quizPublicId, string userId, CreateQuestionDto newQuestion);

        Task<Guid> RemoveQuestionAsync(int questionId, Guid quizPublicId, string userId);

        Task RemoveQuizAsync(Guid quizPublicId, string userId);

        Task PublishAsync(Guid quizPublicId, string userId);

        Task<EditQuizDto?> GetQuizForEditAsync(Guid publicId, string userId);

        Task UpdateQuizAsync(Guid quizPublicId, string userId, EditQuizDto dto);

        Task<EditQuestionDto> GetQuestionForEditAsync(int questionId, Guid quizPublicId, string userId);

        Task UpdateQuestionAsync(int questionId, Guid quizPublicId, string userId, EditQuestionDto dto);
    }
}
