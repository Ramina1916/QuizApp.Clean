using QuizApp.Application.DTOs.Attempt;

namespace QuizApp.Application.Interfaces
{
    public interface IQuizAttemptService
    {
        // the logic for taking, submitting, viewing results, and accessing history of quiz attempts
        Task<TakeQuizDto?> GetTakeQuizAsync(string attemptPublicCode, string userId);                  // build the form
        Task<string> StartAttemptAsync(string quizPublicCode, string userId);
        Task<string> SubmitAsync(string attemptPublicCode, string userId, List<SubmittedAnswerDto> answers);
        Task<QuizResultDto?> GetResultAsync(string attemptPublicCode, string userId);     // results page
        Task<List<AttemptSummaryDto>> GetHistoryAsync(string userId);
    }
}
