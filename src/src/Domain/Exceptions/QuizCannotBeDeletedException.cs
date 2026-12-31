

namespace QuizApp.Domain.Exceptions
{
    public sealed class QuizCannotBeDeletedException : DomainException
    {
        public QuizCannotBeDeletedException()
            : base("Only draft quizzes can be deleted.") { }
    }
}

