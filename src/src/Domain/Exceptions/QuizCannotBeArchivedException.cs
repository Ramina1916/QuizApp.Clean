namespace QuizApp.Domain.Exceptions
{
    public sealed class QuizCannotBeArchivedException : DomainException
    {
        public QuizCannotBeArchivedException()
            : base("Only active quizzes can be archived.") { }
    }
}
