
namespace QuizApp.Domain.Exceptions
{
    public sealed class QuizCannotBeReopenedException : DomainException
    {
        public QuizCannotBeReopenedException()
            : base("Only archived quizzes can be reopened.") { }
    }
}
