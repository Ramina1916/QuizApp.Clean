namespace QuizApp.Domain.Exceptions
{
    public sealed class QuizCannotBePublishedException : DomainException
    {
        public QuizCannotBePublishedException()
            : base("Only draft quizzes can be published.") { }
    }
}

