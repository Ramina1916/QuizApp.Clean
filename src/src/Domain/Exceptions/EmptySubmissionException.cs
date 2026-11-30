namespace QuizApp.Domain.Exceptions
{
    public sealed class EmptySubmissionException : DomainException
    {
        public EmptySubmissionException() : base("Cannot complete a scored attempt with zero answers.")
        {
        }
    }
}
