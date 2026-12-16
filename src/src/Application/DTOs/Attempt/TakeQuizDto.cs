namespace QuizApp.Application.DTOs.Attempt
{
    // represents the data required to take a quiz, including the quiz ID, title, time limit, and the list of submitted answers
    public record TakeQuizDto(
         string AttemptCode,
         string QuizPublicCode,
         string Title,
         int TimeLimitMinutes,
         DateTime ExpiresAt,
         List<TakeQuestionDto> Questions
        );
}
