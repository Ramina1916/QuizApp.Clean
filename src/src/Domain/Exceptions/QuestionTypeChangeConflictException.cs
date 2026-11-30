namespace QuizApp.Domain.Exceptions
{
    public sealed class QuestionTypeChangeConflictException : DomainException
    {
        public QuestionTypeChangeConflictException() : base("Cannot change type while options exist. Remove them first.")
        {
        }
    }

}
